using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    
    public class Application
    {
        public int Id { get; set; }

        public int JobId { get; set; }
        public Job Job { get; set; } = null!;

        public string CandidateId { get; set; } = string.Empty;
        public ApplicationUser Candidate { get; set; } = null!;

        /// <summary>Stored (GUID) file name of the frozen CV copy.</summary>
        public string CvSnapshotFile { get; set; } = string.Empty;

        /// <summary>Frozen extracted data (skills/experience/education) as JSON, taken at submission time.</summary>
        public string CvSnapshotData { get; set; } = string.Empty;

        public ApplicationStage Status { get; set; } = ApplicationStage.Submitted;

        /// <summary>0–100 snapshot score, frozen at submission and changed only by a confirmed recompute (BR-06).</summary>
        public int MatchScore { get; set; }

        /// <summary>Full explanatory report (MatchResult from SmartATS.Core), stored as JSON (FR-MATCH-06).</summary>
        public string MatchReport { get; set; } = string.Empty;

        public int WeightsVersionUsed { get; set; }

        /// <summary>True if the candidate manually corrected the parsed experience (FR-PARSE-09).</summary>
        public bool YearsEdited { get; set; }

        /// <summary>True if the candidate manually corrected the parsed education (FR-PARSE-09).</summary>
        public bool EducationEdited { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ApplicationStatusHistory> StatusHistory { get; set; } = new List<ApplicationStatusHistory>();
        public ICollection<RecruiterNote> Notes { get; set; } = new List<RecruiterNote>();
        public Interview? Interview { get; set; }
    }
}
