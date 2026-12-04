using Smart_ATS.BLL.Common;
using Smart_ATS.BLL.DTOs;
using Smart_ATS.DAL.Enums;

namespace Smart_ATS.BLL.Services.Interfaces
{
    public interface IApplicationService
    {
        /// <summary>
        /// Candidate applies to an open job (once per job, BR-02). Freezes a copy of the CV and its
        /// extracted data, and stores the score + full report at submission time (BR-06).
        /// </summary>
        /// <returns>The new application's id.</returns>
        Task<ServiceResult<int>> ApplyAsync(string candidateId, ApplyRequestDto request);

        /// <summary>"My applications" (FR-CAND-07).</summary>
        Task<IReadOnlyList<ApplicationListItemDto>> GetMyApplicationsAsync(string candidateId);

        /// <summary>Recruiter's ranking for one of their jobs, highest score first (FR-DASH-01).</summary>
        Task<ServiceResult<IReadOnlyList<ApplicationListItemDto>>> GetRankedForJobAsync(int jobId, string recruiterId);

        /// <summary>Visible to the candidate who applied, the recruiter who owns the job, and admins. Notes are hidden from the candidate.</summary>
        Task<ServiceResult<ApplicationDetailsDto>> GetDetailsAsync(int applicationId, string userId, bool isAdmin = false);

        /// <summary>Recruiter moves an application along the pipeline (BR-04). Rejection needs a reason (FR-PIPE-03).</summary>
        Task<ServiceResult> ChangeStageAsync(string recruiterId, ChangeStageDto dto);

        Task<ServiceResult> WithdrawAsync(int applicationId, string candidateId);

        /// <summary>Schedules (or reschedules) the interview; a Shortlisted application moves to InterviewInvited (FR-PIPE-05).</summary>
        Task<ServiceResult> ScheduleInterviewAsync(string recruiterId, ScheduleInterviewDto dto);

        Task<ServiceResult> AddNoteAsync(int applicationId, string recruiterId, string text);

        /// <summary>BR-06: recalculates the score from the frozen CV snapshot with the job's CURRENT weights. Call only after the recruiter confirms.</summary>
        Task<ServiceResult<MatchReportDto>> RecomputeScoreAsync(int applicationId, string recruiterId);

        /// <summary>The frozen CV copy submitted with the application.</summary>
        Task<ServiceResult<CvFileDto>> OpenCvSnapshotAsync(int applicationId, string userId, bool isAdmin = false);

        /// <summary>Allowed next stages for a recruiter (BR-04). Terminal stages return an empty list.</summary>
        IReadOnlyList<ApplicationStage> GetAllowedNextStages(ApplicationStage current);
    }
}
