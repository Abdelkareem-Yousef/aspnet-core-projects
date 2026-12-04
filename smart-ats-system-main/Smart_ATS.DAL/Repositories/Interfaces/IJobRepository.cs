using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Repositories.Interfaces
{
    public interface IJobRepository : IGenericRepository<Job>
    {
        Task<IEnumerable<Job>> GetOpenJobsAsync();

        /// <summary>All jobs (any status) owned by one recruiter (FR-DASH-07 / FR-JOB-05).</summary>
        Task<IEnumerable<Job>> GetByRecruiterAsync(string recruiterId);

        /// <summary>A job with its JobSkills (and each Skill) eagerly loaded.</summary>
        Task<Job?> GetWithSkillsAsync(int jobId);

        /// <summary>True if this recruiter owns this job — check before any edit/close (FR-JOB-05).</summary>
        Task<bool> IsOwnedByRecruiterAsync(int jobId, string recruiterId);

        /// <summary>
        /// Makes the job's JobSkills exactly match the given list (SkillId + Type): removes the ones
        /// no longer wanted, updates the Type of kept ones, and adds new ones.
        /// </summary>
        Task ReplaceSkillsAsync(int jobId, IReadOnlyCollection<JobSkill> skills);
    }
}
