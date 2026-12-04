using Smart_ATS.DAL.Enums;

namespace Smart_ATS.BLL.DTOs
{
    /// <summary>A recruiter account waiting for admin approval (FR-AUTH-02).</summary>
    public class RecruiterRequestDto
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? CompanyName { get; set; }
        public ApprovalStatus ApprovalStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class UserSummaryDto
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string? CompanyName { get; set; }
        public ApprovalStatus ApprovalStatus { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SkillDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public List<string> Aliases { get; set; } = new();
    }

    public class AuditLogEntryDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string? IpAddress { get; set; }
        public DateTime Timestamp { get; set; }
        public string? Details { get; set; }
    }

    public class AdminDashboardDto
    {
        public int TotalCandidates { get; set; }
        public int TotalRecruiters { get; set; }
        public int PendingRecruiters { get; set; }
        public int OpenJobs { get; set; }
        public int TotalApplications { get; set; }
        public int ActiveSkills { get; set; }
    }
}
