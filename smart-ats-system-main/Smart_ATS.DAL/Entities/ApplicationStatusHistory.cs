using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    public class ApplicationStatusHistory
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }
        public Application Application { get; set; } = null!;

        public ApplicationStage FromStatus { get; set; }
        public ApplicationStage ToStatus { get; set; }

        public string? ChangedById { get; set; }
        public ApplicationUser? ChangedBy { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        public string? Note { get; set; }

        /// <summary>Required only when ToStatus == Rejected (FR-PIPE-03).</summary>
        public string? RejectionReason { get; set; }
    }
}

