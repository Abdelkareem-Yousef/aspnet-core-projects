using Smart_ATS.BLL.Common;
using Smart_ATS.BLL.DTOs;
using Smart_ATS.BLL.Mapping;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.BLL.Storage;
using Smart_ATS.Core.Models;
using Smart_ATS.Core.Parsing;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL.Services.Implementations
{
    public class CvService : ICvService
    {
        private const long MaxBytes = 5 * 1024 * 1024; // 5 MB (FR-CV-02)

        private static readonly Dictionary<string, string> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"] = "application/pdf",
            [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
        };

        private readonly ICandidateCvRepository _cvRepo;
        private readonly ISkillRepository _skillRepo;
        private readonly ICvParser _parser;
        private readonly ICvFileStorage _storage;
        private readonly IAuditService _audit;

        public CvService(ICandidateCvRepository cvRepo, ISkillRepository skillRepo, ICvParser parser, ICvFileStorage storage, IAuditService audit)
        {
            _cvRepo = cvRepo;
            _skillRepo = skillRepo;
            _parser = parser;
            _storage = storage;
            _audit = audit;
        }

        public long MaxFileSizeBytes => MaxBytes;

        public async Task<ServiceResult<CvUploadResultDto>> UploadAsync(string candidateId, Stream content, string fileName, string contentType, long sizeBytes)
        {
            // ---- FR-CV-01/02: type and size ----
            var extension = Path.GetExtension(fileName ?? string.Empty);
            if (!AllowedTypes.ContainsKey(extension))
                return ServiceResult<CvUploadResultDto>.Failure("Only PDF and DOCX files are accepted.");
            if (sizeBytes <= 0)
                return ServiceResult<CvUploadResultDto>.Failure("The file is empty.");
            if (sizeBytes > MaxBytes)
                return ServiceResult<CvUploadResultDto>.Failure("The file is larger than the 5 MB limit.");

            // Buffer once: the parser reads it, then the same bytes are saved to disk.
            byte[] bytes;
            using (var buffer = new MemoryStream())
            {
                await content.CopyToAsync(buffer);
                bytes = buffer.ToArray();
            }
            if (bytes.Length == 0)
                return ServiceResult<CvUploadResultDto>.Failure("The file is empty.");
            if (bytes.Length > MaxBytes)
                return ServiceResult<CvUploadResultDto>.Failure("The file is larger than the 5 MB limit.");

            // ---- Skills dictionary for the parser (Skill + SkillAlias -> Core's SkillDictionaryEntry) ----
            var activeSkills = (await _skillRepo.GetActiveAsync()).ToList();
            var dictionary = activeSkills
                .Select(s => new SkillDictionaryEntry
                {
                    CanonicalName = s.Name,
                    Aliases = s.Aliases.Select(a => a.Alias).ToList()
                })
                .ToList();

            // ---- Parse (FR-CV-05: corrupted / password-protected / scanned files fail cleanly) ----
            ParsedCvDate parsed;
            try
            {
                using var parseStream = new MemoryStream(bytes, writable: false);
                parsed = _parser.Parse(parseStream, fileName!, dictionary);
            }
            catch (CvParsingException ex)
            {
                return ServiceResult<CvUploadResultDto>.Failure(ex.Message);
            }
            catch (Exception)
            {
                return ServiceResult<CvUploadResultDto>.Failure(
                    "This file could not be read. It may be corrupted or password-protected. Please upload another copy.");
            }

            if (string.IsNullOrWhiteSpace(parsed.FullText))
                return ServiceResult<CvUploadResultDto>.Failure(
                    "No text could be read from this file. If it is a scanned image, please upload a text-based PDF or a DOCX.");

            // ---- Save the file and the CV row ----
            var storedName = await _storage.SaveAsync(bytes, extension);

            var skillsByName = activeSkills
                .GroupBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            var detectedSkills = parsed.DetectedSkills
                .Where(skillsByName.ContainsKey)
                .Select(name => skillsByName[name])
                .DistinctBy(s => s.Id)
                .ToList();

            var isFirstCv = !(await _cvRepo.GetForCandidateAsync(candidateId)).Any();

            var cv = new CandidateCv
            {
                CandidateId = candidateId,
                OriginalFileName = Path.GetFileName(fileName!),
                StoredFileName = storedName,
                ContentType = AllowedTypes[extension],
                SizeBytes = bytes.Length,
                ParsedYears = parsed.DetectedYearsOfExperience,
                ParsedEducationLevel = parsed.DetectedEducationLevel.ToDal(),
                IsDefault = isFirstCv,
                UploadedAt = DateTime.UtcNow,
                CvSkills = detectedSkills
                    .Select(s => new CvSkill { SkillId = s.Id, Source = CvSkillSource.Detected })
                    .ToList()
            };

            try
            {
                await _cvRepo.Addasync(cv);
            }
            catch
            {
                _storage.Delete(storedName); // don't leave an orphan file behind
                throw;
            }

            await _audit.LogAsync(candidateId, AuditActions.CvUploaded, nameof(CandidateCv), cv.Id.ToString(),
                $"{cv.OriginalFileName}; {detectedSkills.Count} skill(s), {cv.ParsedYears} year(s), education {cv.ParsedEducationLevel}");

            var warnings = new List<string>();
            if (detectedSkills.Count == 0)
                warnings.Add("We could not find any skills from our dictionary in your CV. Make sure your skills are written out as text, or add them by hand.");
            if (parsed.DetectedYearsOfExperience <= 0)
                warnings.Add("We could not work out your years of experience. Use date ranges such as \"Jan 2021 - Present\" in your work history.");
            if (parsed.DetectedEducationLevel == Smart_ATS.Core.Models.EducationLevel.None)
                warnings.Add("We could not detect your education level.");

            var dto = ToDto(cv);
            dto.DetectedSkills = detectedSkills.Select(s => s.Name).OrderBy(n => n).ToList();

            return ServiceResult<CvUploadResultDto>.Success(new CvUploadResultDto
            {
                Cv = dto,
                DetectedEmail = parsed.DetectedEmail,
                DetectedPhone = parsed.DetectedPhone,
                IsWeakExtraction = parsed.IsWeakExtraction,
                Warnings = warnings
            });
        }

        public async Task<IReadOnlyList<CandidateCvDto>> GetMyCvsAsync(string candidateId)
        {
            var cvs = await _cvRepo.GetForCandidateAsync(candidateId);
            var result = new List<CandidateCvDto>();
            foreach (var cv in cvs)
            {
                var withSkills = await _cvRepo.GetWithSkillsAsync(cv.Id);
                result.Add(ToDto(withSkills ?? cv));
            }
            return result;
        }

        public async Task<ServiceResult<CandidateCvDto>> GetAsync(int cvId, string candidateId)
        {
            var cv = await GetOwnedWithSkillsAsync(cvId, candidateId);
            return cv is null
                ? ServiceResult<CandidateCvDto>.Failure("CV not found.")
                : ServiceResult<CandidateCvDto>.Success(ToDto(cv));
        }

        public async Task<ServiceResult> SetDefaultAsync(int cvId, string candidateId)
        {
            var cv = await _cvRepo.GetByIdAsync(cvId);
            if (cv is null || cv.CandidateId != candidateId)
                return ServiceResult.Failure("CV not found.");
            if (cv.IsDefault)
                return ServiceResult.Success();

            await _cvRepo.ClearDefaultAsync(candidateId); // FR-CV-07: only one default CV
            cv.IsDefault = true;
            await _cvRepo.Updateasync(cv);
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> AddDeclaredSkillAsync(int cvId, string candidateId, int skillId)
        {
            var cv = await GetOwnedWithSkillsAsync(cvId, candidateId);
            if (cv is null)
                return ServiceResult.Failure("CV not found.");

            var skill = await _skillRepo.GetByIdAsync(skillId);
            if (skill is null || !skill.IsActive)
                return ServiceResult.Failure("That skill is not in the skills dictionary.");

            if (cv.CvSkills.Any(cs => cs.SkillId == skillId))
                return ServiceResult.Failure($"\"{skill.Name}\" is already listed on this CV.");

            await _cvRepo.AddSkillAsync(new CvSkill { CvId = cv.Id, SkillId = skillId, Source = CvSkillSource.Declared });
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> RemoveDeclaredSkillAsync(int cvId, string candidateId, int skillId)
        {
            var cv = await GetOwnedWithSkillsAsync(cvId, candidateId);
            if (cv is null)
                return ServiceResult.Failure("CV not found.");

            var entry = cv.CvSkills.FirstOrDefault(cs => cs.SkillId == skillId);
            if (entry is null)
                return ServiceResult.Failure("That skill is not on this CV.");
            if (entry.Source != CvSkillSource.Declared)
                return ServiceResult.Failure("Only skills you added yourself can be removed. Detected skills come from the CV text.");

            await _cvRepo.RemoveSkillAsync(cv.Id, skillId);
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> DeleteAsync(int cvId, string candidateId)
        {
            var cv = await _cvRepo.GetByIdAsync(cvId);
            if (cv is null || cv.CandidateId != candidateId)
                return ServiceResult.Failure("CV not found.");

            var wasDefault = cv.IsDefault;
            var storedName = cv.StoredFileName;

            await _cvRepo.Deleteasync(cv);
            _storage.Delete(storedName);

            // Keep one default CV if any are left: the newest one.
            if (wasDefault)
            {
                var newest = (await _cvRepo.GetForCandidateAsync(candidateId)).FirstOrDefault();
                if (newest is not null)
                {
                    newest.IsDefault = true;
                    await _cvRepo.Updateasync(newest);
                }
            }

            await _audit.LogAsync(candidateId, AuditActions.CvDeleted, nameof(CandidateCv), cvId.ToString(), cv.OriginalFileName);
            return ServiceResult.Success();
        }

        public async Task<ServiceResult<CvFileDto>> OpenFileAsync(int cvId, string candidateId)
        {
            var cv = await _cvRepo.GetByIdAsync(cvId);
            if (cv is null || cv.CandidateId != candidateId)
                return ServiceResult<CvFileDto>.Failure("CV not found.");

            var stream = _storage.Open(cv.StoredFileName);
            if (stream is null)
                return ServiceResult<CvFileDto>.Failure("The CV file is missing on the server.");

            return ServiceResult<CvFileDto>.Success(new CvFileDto
            {
                Content = stream,
                ContentType = string.IsNullOrWhiteSpace(cv.ContentType) ? "application/octet-stream" : cv.ContentType,
                FileName = cv.OriginalFileName
            });
        }

        // ---------------- helpers ----------------

        private async Task<CandidateCv?> GetOwnedWithSkillsAsync(int cvId, string candidateId)
        {
            var cv = await _cvRepo.GetWithSkillsAsync(cvId);
            return cv is not null && cv.CandidateId == candidateId ? cv : null;
        }

        private static CandidateCvDto ToDto(CandidateCv cv) => new()
        {
            Id = cv.Id,
            OriginalFileName = cv.OriginalFileName,
            ContentType = cv.ContentType,
            SizeBytes = cv.SizeBytes,
            ParsedYears = cv.ParsedYears,
            ParsedEducationLevel = cv.ParsedEducationLevel,
            IsDefault = cv.IsDefault,
            UploadedAt = cv.UploadedAt,
            DetectedSkills = cv.CvSkills
                .Where(cs => cs.Source == CvSkillSource.Detected && cs.Skill is not null)
                .Select(cs => cs.Skill.Name).OrderBy(n => n).ToList(),
            DeclaredSkills = cv.CvSkills
                .Where(cs => cs.Source == CvSkillSource.Declared && cs.Skill is not null)
                .Select(cs => cs.Skill.Name).OrderBy(n => n).ToList()
        };
    }
}
