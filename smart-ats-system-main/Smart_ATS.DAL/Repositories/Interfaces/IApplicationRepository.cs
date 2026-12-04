using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Repositories.Interfaces
{
    public interface IApplicationRepository : IGenericRepository<Application>
    {
        Task<Application?> GetDetailsAsync(int applicationId);

        /// <summary>All applications for one job, used by the recruiter ranking dashboard (FR-DASH-01).</summary>
        Task<IEnumerable<Application>> GetForJobAsync(int jobId);

        /// <summary>All applications submitted by one candidate — "My applications" (FR-CAND-07).</summary>
        Task<IEnumerable<Application>> GetForCandidateAsync(string candidateId);

        /// <summary>BR-02 check before accepting a new application for this job/candidate pair.</summary>
        Task<bool> ExistsAsync(int jobId, string candidateId);

        Task AddStatusHistoryAsync(ApplicationStatusHistory history);
        Task AddNoteAsync(RecruiterNote note);
        Task SetInterviewAsync(Interview interview);
    }
}
