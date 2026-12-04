

namespace Smart_ATS.Core.Models
{
    public class MatchResult
    {
        /// <summary>0–100, or null when no criterion was applicable at all (SRS §6.5, "undetermined").</summary>
        public int? Score { get; init; }

        /// <summary>"High match" / "Medium match" / "Low match" / "Undetermined" (SRS §6.8) — display only, never used for filtering or decisions (BR-05).</summary>
        public string MatchLevel { get; init; } = string.Empty;

        public IReadOnlyList<CriterionBreakdown> Breakdown { get; init; } = Array.Empty<CriterionBreakdown>();

        public IReadOnlyCollection<string> MatchedRequiredSkills { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<string> MissingRequiredSkills { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<string> MatchedPreferredSkills { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<string> MissingPreferredSkills { get; init; } = Array.Empty<string>();

        public double ExperienceGapYears { get; init; }
        public bool EducationRequirementMet { get; init; }

        public bool IsUndetermined => Score is null;
    }
}
