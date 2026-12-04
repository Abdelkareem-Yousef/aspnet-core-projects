using Smart_ATS.DAL.Enums;

namespace Smart_ATS.BLL.DTOs
{
    public class CandidateCvDto
    {
        public int Id { get; set; }
        public string OriginalFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public double ParsedYears { get; set; }
        public EducationLevel ParsedEducationLevel { get; set; }
        public bool IsDefault { get; set; }
        public DateTime UploadedAt { get; set; }

        /// <summary>Found by the parser — these count toward the match score.</summary>
        public List<string> DetectedSkills { get; set; } = new();

        /// <summary>Added by the candidate by hand — shown, but never scored (BR-07).</summary>
        public List<string> DeclaredSkills { get; set; } = new();
    }

    public class CvUploadResultDto
    {
        public CandidateCvDto Cv { get; set; } = new();
        public string? DetectedEmail { get; set; }
        public string? DetectedPhone { get; set; }

        /// <summary>FR-PARSE-11: true when no skills or no experience could be found.</summary>
        public bool IsWeakExtraction { get; set; }
        public List<string> Warnings { get; set; } = new();
    }

    /// <summary>
    /// What gets frozen into Application.CvSnapshotData at submission time. Only DETECTED skills are
    /// included, because declared skills never count toward the score (BR-07).
    /// </summary>
    public class CvSnapshotDto
    {
        public string OriginalFileName { get; set; } = string.Empty;
        public List<string> Skills { get; set; } = new();
        public double YearsOfExperience { get; set; }
        public EducationLevel EducationLevel { get; set; }
    }

    /// <summary>A file to stream back to the browser. The caller must dispose Content.</summary>
    public class CvFileDto
    {
        public Stream Content { get; set; } = Stream.Null;
        public string ContentType { get; set; } = "application/octet-stream";
        public string FileName { get; set; } = string.Empty;
    }
}
