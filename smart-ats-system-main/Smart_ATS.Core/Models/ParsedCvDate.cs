

namespace Smart_ATS.Core.Models
{
    public class ParsedCvDate
    {
        public string FullText { get; init; } = string.Empty;
        public string? DetectedEmail { get; init; }
        public string? DetectedPhone { get; init; }

        public IReadOnlyCollection<string> DetectedSkills { get; init; } = Array.Empty<string>();
        public double DetectedYearsOfExperience { get; init; }
        public EducationLevel DetectedEducationLevel { get; init; }

        /// <summary>FR-PARSE-11: true when no skills were found, or no experience could be measured.</summary>
        public bool IsWeakExtraction { get; init; }
    }
}
