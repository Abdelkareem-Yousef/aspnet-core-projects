using Smart_ATS.BLL.DTOs;

namespace Smart_ATS.PL.Models
{
    // Thin page-composition models only: each page just groups DTOs that come from the BLL.

    public class CandidateDashboardViewModel
    {
        public IReadOnlyList<CandidateCvDto> Cvs { get; set; } = Array.Empty<CandidateCvDto>();
        public IReadOnlyList<ApplicationListItemDto> Applications { get; set; } = Array.Empty<ApplicationListItemDto>();
        public IReadOnlyList<JobListItemDto> OpenJobs { get; set; } = Array.Empty<JobListItemDto>();
        /// <summary>For the "add a skill the parser missed" picker.</summary>
        public IReadOnlyList<SkillDto> SkillOptions { get; set; } = Array.Empty<SkillDto>();
        public long MaxCvSizeBytes { get; set; }
    }

    public class RecruiterDashboardViewModel
    {
        public IReadOnlyList<JobListItemDto> Jobs { get; set; } = Array.Empty<JobListItemDto>();
        public int? SelectedJobId { get; set; }
        public JobDetailsDto? SelectedJob { get; set; }
        /// <summary>Applications for the selected job, ranked by score (FR-DASH-01).</summary>
        public IReadOnlyList<ApplicationListItemDto> Applications { get; set; } = Array.Empty<ApplicationListItemDto>();
    }

    public class AdminDashboardViewModel
    {
        public AdminDashboardDto Stats { get; set; } = new();
        public IReadOnlyList<RecruiterRequestDto> PendingRecruiters { get; set; } = Array.Empty<RecruiterRequestDto>();
        public IReadOnlyList<UserSummaryDto> Users { get; set; } = Array.Empty<UserSummaryDto>();
        public IReadOnlyList<SkillDto> Skills { get; set; } = Array.Empty<SkillDto>();
        public IReadOnlyList<AuditLogEntryDto> RecentAudit { get; set; } = Array.Empty<AuditLogEntryDto>();
    }

    public class JobDetailsViewModel
    {
        public JobDetailsDto Job { get; set; } = new();
        /// <summary>The signed-in candidate's CVs, to choose one when applying. Empty for everyone else.</summary>
        public IReadOnlyList<CandidateCvDto> MyCvs { get; set; } = Array.Empty<CandidateCvDto>();
        public bool AlreadyApplied { get; set; }
        public int? MyApplicationId { get; set; }
    }

    public class MatchPreviewViewModel
    {
        public JobDetailsDto Job { get; set; } = new();
        public MatchReportDto Report { get; set; } = new();
        public int? CvId { get; set; }
    }
}
