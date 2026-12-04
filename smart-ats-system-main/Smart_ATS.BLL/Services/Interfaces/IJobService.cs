using Smart_ATS.BLL.Common;
using Smart_ATS.BLL.DTOs;

namespace Smart_ATS.BLL.Services.Interfaces
{
    public interface IJobService
    {
        /// <summary>Open jobs for candidates/home page, optionally filtered by a search term (title, location, description).</summary>
        Task<IReadOnlyList<JobListItemDto>> GetOpenJobsAsync(string? search = null);

        /// <summary>All of a recruiter's jobs (any status), with application counts.</summary>
        Task<IReadOnlyList<JobListItemDto>> GetRecruiterJobsAsync(string recruiterId);

        /// <summary>
        /// Job details. With includeNonPublic = false (candidates) only Open jobs are returned (FR-JOB-04);
        /// recruiters/admins pass true.
        /// </summary>
        Task<ServiceResult<JobDetailsDto>> GetDetailsAsync(int jobId, bool includeNonPublic = false);

        /// <summary>Loads a job into the edit form. Only its owner may edit it (FR-JOB-05).</summary>
        Task<ServiceResult<JobEditDto>> GetForEditAsync(int jobId, string recruiterId);

        /// <returns>The new job's id.</returns>
        Task<ServiceResult<int>> CreateAsync(string recruiterId, JobEditDto dto);

        /// <summary>Bumps WeightsVersion when weights or skills change on a job that already has applications (FR-JOB-06).</summary>
        Task<ServiceResult> UpdateAsync(string recruiterId, JobEditDto dto);

        /// <summary>Draft/Closed -> Open.</summary>
        Task<ServiceResult> PublishAsync(int jobId, string recruiterId);

        /// <summary>Open -> Closed. Stops new applications.</summary>
        Task<ServiceResult> CloseAsync(int jobId, string recruiterId);

        /// <summary>Draft/Closed -> Archived.</summary>
        Task<ServiceResult> ArchiveAsync(int jobId, string recruiterId);

        /// <summary>Active skills for the job form's skill pickers.</summary>
        Task<IReadOnlyList<SkillDto>> GetSkillOptionsAsync();
    }
}
