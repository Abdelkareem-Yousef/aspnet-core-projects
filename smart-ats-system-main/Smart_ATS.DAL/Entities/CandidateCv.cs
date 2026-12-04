using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    public class CandidateCv
    {
        public int Id { get; set; }

        public string CandidateId { get; set; } = string.Empty;
        public ApplicationUser Candidate { get; set; } = null!;

        public string OriginalFileName { get; set; } = string.Empty;

        /// <summary>Random (GUID) name used on disk, stored outside wwwroot (FR-CV-04).</summary>
        public string StoredFileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;
        public long SizeBytes { get; set; }

        public double ParsedYears { get; set; }
        public EducationLevel ParsedEducationLevel { get; set; }

        public bool IsDefault { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public ICollection<CvSkill> CvSkills { get; set; } = new List<CvSkill>();
    }
}
