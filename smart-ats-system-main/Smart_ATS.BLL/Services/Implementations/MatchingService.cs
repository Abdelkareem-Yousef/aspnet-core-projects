using Smart_ATS.BLL.Common;
using Smart_ATS.BLL.DTOs;
using Smart_ATS.BLL.Mapping;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.Core.Matcing;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL.Services.Implementations
{
    public class MatchingService : IMatchingService
    {
        private readonly IMatchingEngine _engine;
        private readonly IJobRepository _jobRepo;
        private readonly ICandidateCvRepository _cvRepo;

        public MatchingService(IMatchingEngine engine, IJobRepository jobRepo, ICandidateCvRepository cvRepo)
        {
            _engine = engine;
            _jobRepo = jobRepo;
            _cvRepo = cvRepo;
        }

        public async Task<ServiceResult<MatchReportDto>> PreviewAsync(int jobId, string candidateId, int? cvId = null)
        {
            var job = await _jobRepo.GetWithSkillsAsync(jobId);
            if (job is null || job.Status != JobStatus.Open)
                return ServiceResult<MatchReportDto>.Failure("This job was not found or is no longer open.");

            CandidateCv? cv;
            if (cvId.HasValue)
            {
                cv = await _cvRepo.GetWithSkillsAsync(cvId.Value);
            }
            else
            {
                var defaultCv = await _cvRepo.GetDefaultAsync(candidateId);
                cv = defaultCv is null ? null : await _cvRepo.GetWithSkillsAsync(defaultCv.Id);
            }

            if (cv is null || cv.CandidateId != candidateId)
                return ServiceResult<MatchReportDto>.Failure("Upload a CV first to see how well you match this job.");

            return ServiceResult<MatchReportDto>.Success(Calculate(job, BuildSnapshot(cv)));
        }

        public MatchReportDto Calculate(Job jobWithSkills, CvSnapshotDto snapshot)
        {
            var criteria = new JobCriteria
            {
                RequiredSkills = SkillNames(jobWithSkills, SkillType.Required),
                PreferredSkills = SkillNames(jobWithSkills, SkillType.Preferred),
                MinYearsExperience = jobWithSkills.MinYearsExperience,
                MinEducationLevel = jobWithSkills.MinEducationLevel.ToCore(),
                Weights = new MatchWeights
                {
                    Required = jobWithSkills.WeightRequired,
                    Preferred = jobWithSkills.WeightPreferred,
                    Experience = jobWithSkills.WeightExperience,
                    Education = jobWithSkills.WeightEducation
                }
            };

            var profile = new CvProfile
            {
                Skills = snapshot.Skills,
                YearsOfExperience = snapshot.YearsOfExperience,
                EducationLevel = snapshot.EducationLevel.ToCore()
            };

            var result = _engine.Calculate(criteria, profile);
            return ToDto(result, jobWithSkills.WeightsVersion);
        }

        public CvSnapshotDto BuildSnapshot(CandidateCv cvWithSkills) => new()
        {
            OriginalFileName = cvWithSkills.OriginalFileName,
            // BR-07: declared skills are never scored, so only detected ones go into the snapshot.
            Skills = cvWithSkills.CvSkills
                .Where(cs => cs.Source == CvSkillSource.Detected && cs.Skill is not null)
                .Select(cs => cs.Skill.Name)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n)
                .ToList(),
            YearsOfExperience = cvWithSkills.ParsedYears,
            EducationLevel = cvWithSkills.ParsedEducationLevel
        };

        private static List<string> SkillNames(Job job, SkillType type) =>
            job.JobSkills
                .Where(js => js.Type == type && js.Skill is not null)
                .Select(js => js.Skill.Name)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

        private static MatchReportDto ToDto(MatchResult r, int weightsVersion) => new()
        {
            Score = r.Score,
            MatchLevel = r.MatchLevel,
            Breakdown = r.Breakdown.Select(b => new CriterionDto
            {
                Name = b.CriterionName,
                IsApplicable = b.IsApplicable,
                PartialScore = b.PartialScore,
                Weight = b.Weight,
                EffectiveWeight = b.EffectiveWeight,
                PointContribution = b.PointContribution
            }).ToList(),
            MatchedRequiredSkills = r.MatchedRequiredSkills.ToList(),
            MissingRequiredSkills = r.MissingRequiredSkills.ToList(),
            MatchedPreferredSkills = r.MatchedPreferredSkills.ToList(),
            MissingPreferredSkills = r.MissingPreferredSkills.ToList(),
            ExperienceGapYears = r.ExperienceGapYears,
            EducationRequirementMet = r.EducationRequirementMet,
            WeightsVersion = weightsVersion,
            CalculatedAt = DateTime.UtcNow
        };
    }
}
