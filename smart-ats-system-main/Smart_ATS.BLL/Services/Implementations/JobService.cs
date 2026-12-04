using Microsoft.AspNetCore.Identity;
using Smart_ATS.BLL.Common;
using Smart_ATS.BLL.DTOs;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.BLL.Validation;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL.Services.Implementations
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepo;
        private readonly IApplicationRepository _applicationRepo;
        private readonly ISkillRepository _skillRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuditService _audit;

        public JobService(IJobRepository jobRepo, IApplicationRepository applicationRepo, ISkillRepository skillRepo,
            UserManager<ApplicationUser> userManager, IAuditService audit)
        {
            _jobRepo = jobRepo;
            _applicationRepo = applicationRepo;
            _skillRepo = skillRepo;
            _userManager = userManager;
            _audit = audit;
        }

        // ================= Reads =================

        public async Task<IReadOnlyList<JobListItemDto>> GetOpenJobsAsync(string? search = null)
        {
            var jobs = (await _jobRepo.GetOpenJobsAsync()).Where(IsAcceptingApplications);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                jobs = jobs.Where(j =>
                    j.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    j.Location.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    j.Description.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            return jobs.Select(j => ToListItem(j, 0)).ToList();
        }

        public async Task<IReadOnlyList<JobListItemDto>> GetRecruiterJobsAsync(string recruiterId)
        {
            var jobs = await _jobRepo.GetByRecruiterAsync(recruiterId);
            var result = new List<JobListItemDto>();
            foreach (var job in jobs)
            {
                var count = (await _applicationRepo.GetForJobAsync(job.Id)).Count();
                result.Add(ToListItem(job, count));
            }
            return result;
        }

        public async Task<ServiceResult<JobDetailsDto>> GetDetailsAsync(int jobId, bool includeNonPublic = false)
        {
            var job = await _jobRepo.GetWithSkillsAsync(jobId);
            if (job is null || (!includeNonPublic && job.Status != JobStatus.Open))
                return ServiceResult<JobDetailsDto>.Failure("Job not found.");

            return ServiceResult<JobDetailsDto>.Success(new JobDetailsDto
            {
                Id = job.Id,
                RecruiterId = job.RecruiterId,
                Title = job.Title,
                Description = job.Description,
                Location = job.Location,
                EmploymentType = job.EmploymentType,
                MinYearsExperience = job.MinYearsExperience,
                MinEducationLevel = job.MinEducationLevel,
                Status = job.Status,
                ClosingDate = job.ClosingDate,
                WeightRequired = job.WeightRequired,
                WeightPreferred = job.WeightPreferred,
                WeightExperience = job.WeightExperience,
                WeightEducation = job.WeightEducation,
                WeightsVersion = job.WeightsVersion,
                RequiredSkills = SkillNames(job, SkillType.Required),
                PreferredSkills = SkillNames(job, SkillType.Preferred),
                CreatedAt = job.CreatedAt,
                UpdatedAt = job.UpdatedAt,
                IsAcceptingApplications = IsAcceptingApplications(job)
            });
        }

        public async Task<ServiceResult<JobEditDto>> GetForEditAsync(int jobId, string recruiterId)
        {
            var job = await _jobRepo.GetWithSkillsAsync(jobId);
            if (job is null || job.RecruiterId != recruiterId)
                return ServiceResult<JobEditDto>.Failure("Job not found.");

            return ServiceResult<JobEditDto>.Success(new JobEditDto
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                Location = job.Location,
                EmploymentType = job.EmploymentType,
                MinYearsExperience = job.MinYearsExperience,
                MinEducationLevel = job.MinEducationLevel,
                ClosingDate = job.ClosingDate,
                WeightRequired = job.WeightRequired,
                WeightPreferred = job.WeightPreferred,
                WeightExperience = job.WeightExperience,
                WeightEducation = job.WeightEducation,
                RequiredSkillIds = job.JobSkills.Where(js => js.Type == SkillType.Required).Select(js => js.SkillId).ToList(),
                PreferredSkillIds = job.JobSkills.Where(js => js.Type == SkillType.Preferred).Select(js => js.SkillId).ToList(),
                PublishNow = job.Status == JobStatus.Open,
                HasApplications = (await _applicationRepo.GetForJobAsync(job.Id)).Any()
            });
        }

        public async Task<IReadOnlyList<SkillDto>> GetSkillOptionsAsync()
        {
            var skills = await _skillRepo.GetActiveAsync();
            return skills.Select(s => new SkillDto
            {
                Id = s.Id,
                Name = s.Name,
                Category = s.Category,
                IsActive = s.IsActive,
                Aliases = s.Aliases.Select(a => a.Alias).ToList()
            }).ToList();
        }

        // ================= Writes =================

        public async Task<ServiceResult<int>> CreateAsync(string recruiterId, JobEditDto dto)
        {
            var recruiterError = await CheckRecruiterCanPostAsync(recruiterId);
            if (recruiterError is not null)
                return ServiceResult<int>.Failure(recruiterError);

            var errors = await ValidateAsync(dto, publishing: dto.PublishNow);
            if (errors.Count > 0)
                return ServiceResult<int>.Failure(errors);

            var job = new Job
            {
                RecruiterId = recruiterId,
                Status = dto.PublishNow ? JobStatus.Open : JobStatus.Draft,
                WeightsVersion = 1,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                JobSkills = BuildJobSkills(dto)
            };
            CopyFields(dto, job);

            await _jobRepo.Addasync(job);
            await _audit.LogAsync(recruiterId, AuditActions.JobCreated, nameof(Job), job.Id.ToString(), $"{job.Title} ({job.Status})");

            return ServiceResult<int>.Success(job.Id);
        }

        public async Task<ServiceResult> UpdateAsync(string recruiterId, JobEditDto dto)
        {
            var job = await _jobRepo.GetWithSkillsAsync(dto.Id);
            if (job is null || job.RecruiterId != recruiterId)
                return ServiceResult.Failure("Job not found.");
            if (job.Status == JobStatus.Archived)
                return ServiceResult.Failure("Archived jobs can't be edited.");

            var errors = await ValidateAsync(dto, publishing: job.Status == JobStatus.Open);
            if (errors.Count > 0)
                return ServiceResult.Failure(errors);

            var newSkills = BuildJobSkills(dto);

            // FR-JOB-06: did anything that affects scoring change?
            var oldSkillSet = job.JobSkills.Select(js => (js.SkillId, js.Type)).ToHashSet();
            var newSkillSet = newSkills.Select(js => (js.SkillId, js.Type)).ToHashSet();
            var scoringChanged =
                job.WeightRequired != dto.WeightRequired ||
                job.WeightPreferred != dto.WeightPreferred ||
                job.WeightExperience != dto.WeightExperience ||
                job.WeightEducation != dto.WeightEducation ||
                job.MinYearsExperience != dto.MinYearsExperience ||
                job.MinEducationLevel != dto.MinEducationLevel ||
                !oldSkillSet.SetEquals(newSkillSet);

            var hasApplications = (await _applicationRepo.GetForJobAsync(job.Id)).Any();

            CopyFields(dto, job);
            job.UpdatedAt = DateTime.UtcNow;
            if (scoringChanged && hasApplications)
                job.WeightsVersion++;

            await _jobRepo.Updateasync(job);
            await _jobRepo.ReplaceSkillsAsync(job.Id, newSkills);

            await _audit.LogAsync(recruiterId, AuditActions.JobUpdated, nameof(Job), job.Id.ToString(), job.Title);
            if (scoringChanged && hasApplications)
            {
                await _audit.LogAsync(recruiterId, AuditActions.JobWeightsChanged, nameof(Job), job.Id.ToString(),
                    $"Weights/skills changed; now version {job.WeightsVersion}. Existing scores are kept until a recruiter recomputes them.");
            }

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> PublishAsync(int jobId, string recruiterId)
        {
            var recruiterError = await CheckRecruiterCanPostAsync(recruiterId);
            if (recruiterError is not null)
                return ServiceResult.Failure(recruiterError);

            var job = await _jobRepo.GetWithSkillsAsync(jobId);
            if (job is null || job.RecruiterId != recruiterId)
                return ServiceResult.Failure("Job not found.");
            if (job.Status == JobStatus.Open)
                return ServiceResult.Success();
            if (job.Status == JobStatus.Archived)
                return ServiceResult.Failure("Archived jobs can't be reopened.");
            if (job.ClosingDate != default && job.ClosingDate.Date < DateTime.UtcNow.Date)
                return ServiceResult.Failure("Set a closing date in the future before publishing.");
            if (!JobWeightsValidator.IsValid(job.WeightRequired, job.WeightPreferred, job.WeightExperience, job.WeightEducation))
                return ServiceResult.Failure("Fix the matching weights (they must add up to 100) before publishing.");

            return await SetStatusAsync(job, JobStatus.Open, recruiterId, AuditActions.JobPublished);
        }

        public async Task<ServiceResult> CloseAsync(int jobId, string recruiterId)
        {
            var job = await _jobRepo.GetByIdAsync(jobId);
            if (job is null || job.RecruiterId != recruiterId)
                return ServiceResult.Failure("Job not found.");
            if (job.Status != JobStatus.Open)
                return ServiceResult.Failure("Only open jobs can be closed.");

            return await SetStatusAsync(job, JobStatus.Closed, recruiterId, AuditActions.JobClosed);
        }

        public async Task<ServiceResult> ArchiveAsync(int jobId, string recruiterId)
        {
            var job = await _jobRepo.GetByIdAsync(jobId);
            if (job is null || job.RecruiterId != recruiterId)
                return ServiceResult.Failure("Job not found.");
            if (job.Status == JobStatus.Open)
                return ServiceResult.Failure("Close the job before archiving it.");
            if (job.Status == JobStatus.Archived)
                return ServiceResult.Success();

            return await SetStatusAsync(job, JobStatus.Archived, recruiterId, AuditActions.JobArchived);
        }

        // ================= Helpers =================

        private async Task<ServiceResult> SetStatusAsync(Job job, JobStatus status, string recruiterId, string auditAction)
        {
            var from = job.Status;
            job.Status = status;
            job.UpdatedAt = DateTime.UtcNow;
            await _jobRepo.Updateasync(job);
            await _audit.LogAsync(recruiterId, auditAction, nameof(Job), job.Id.ToString(), $"{from} -> {status}");
            return ServiceResult.Success();
        }

        /// <summary>Only approved, active recruiters can create or publish jobs (FR-AUTH-02).</summary>
        private async Task<string?> CheckRecruiterCanPostAsync(string recruiterId)
        {
            var user = await _userManager.FindByIdAsync(recruiterId);
            if (user is null || user.Role != UserRole.Recruiter)
                return "Only recruiters can post jobs.";
            if (!user.IsActive)
                return "Your account is deactivated.";
            if (user.ApprovalStatus != ApprovalStatus.Approved)
                return "Your recruiter account is waiting for admin approval. You can post jobs once it is approved.";
            return null;
        }

        private async Task<List<string>> ValidateAsync(JobEditDto dto, bool publishing)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.Title)) errors.Add("Title is required.");
            if (string.IsNullOrWhiteSpace(dto.Description)) errors.Add("Description is required.");
            if (string.IsNullOrWhiteSpace(dto.Location)) errors.Add("Location is required.");
            if (dto.MinYearsExperience < 0 || dto.MinYearsExperience > 50) errors.Add("Minimum experience must be between 0 and 50 years.");
            if (publishing && dto.ClosingDate.Date < DateTime.UtcNow.Date) errors.Add("The closing date can't be in the past.");

            errors.AddRange(JobWeightsValidator.Validate(dto.WeightRequired, dto.WeightPreferred, dto.WeightExperience, dto.WeightEducation));

            var required = dto.RequiredSkillIds.Distinct().ToList();
            var preferred = dto.PreferredSkillIds.Distinct().ToList();

            if (required.Intersect(preferred).Any())
                errors.Add("A skill can't be both required and preferred.");

            var activeIds = (await _skillRepo.GetActiveAsync()).Select(s => s.Id).ToHashSet();
            if (required.Concat(preferred).Any(id => !activeIds.Contains(id)))
                errors.Add("One or more selected skills are not in the skills dictionary.");

            return errors;
        }

        private static List<JobSkill> BuildJobSkills(JobEditDto dto) =>
            dto.RequiredSkillIds.Distinct().Select(id => new JobSkill { SkillId = id, Type = SkillType.Required })
                .Concat(dto.PreferredSkillIds.Distinct()
                    .Where(id => !dto.RequiredSkillIds.Contains(id))
                    .Select(id => new JobSkill { SkillId = id, Type = SkillType.Preferred }))
                .ToList();

        private static void CopyFields(JobEditDto dto, Job job)
        {
            job.Title = dto.Title.Trim();
            job.Description = dto.Description.Trim();
            job.Location = dto.Location.Trim();
            job.EmploymentType = dto.EmploymentType;
            job.MinYearsExperience = dto.MinYearsExperience;
            job.MinEducationLevel = dto.MinEducationLevel;
            job.ClosingDate = dto.ClosingDate;
            job.WeightRequired = dto.WeightRequired;
            job.WeightPreferred = dto.WeightPreferred;
            job.WeightExperience = dto.WeightExperience;
            job.WeightEducation = dto.WeightEducation;
        }

        /// <summary>Open, and the closing date (if set) hasn't passed.</summary>
        internal static bool IsAcceptingApplications(Job job) =>
            job.Status == JobStatus.Open &&
            (job.ClosingDate == default || job.ClosingDate.Date >= DateTime.UtcNow.Date);

        private static List<string> SkillNames(Job job, SkillType type) =>
            job.JobSkills.Where(js => js.Type == type && js.Skill is not null)
                .Select(js => js.Skill.Name).OrderBy(n => n).ToList();

        private static JobListItemDto ToListItem(Job job, int applicationsCount) => new()
        {
            Id = job.Id,
            Title = job.Title,
            Location = job.Location,
            EmploymentType = job.EmploymentType,
            Status = job.Status,
            ClosingDate = job.ClosingDate,
            CreatedAt = job.CreatedAt,
            ApplicationsCount = applicationsCount
        };
    }
}
