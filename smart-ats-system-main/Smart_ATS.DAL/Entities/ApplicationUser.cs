using Microsoft.AspNetCore.Identity;
using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; }

        // Recruiter-only fields
        public string? CompanyName { get; set; }
        public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Approved;

        public bool IsActive { get; set; } = true;

        /// <summary>When the user accepted the data-processing consent (FR-PRIV-01). Null = not given yet.</summary>
        public DateTime? ConsentAcceptedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<CandidateCv> Cvs { get; set; } = new List<CandidateCv>();
        public ICollection<Job> PostedJobs { get; set; } = new List<Job>();
        public ICollection<Application> Applications { get; set; } = new List<Application>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
