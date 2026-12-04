

namespace Smart_ATS.Core.Models
{
    /// <summary>
    /// Everything the matching engine needs to know about a job. Built and passed in by the BLL —
    /// Core never queries the database itself.
    /// </summary>
    public class JobCriteria
    {
        public IReadOnlyCollection<string> RequiredSkills { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<string> PreferredSkills { get; init; } = Array.Empty<string>();

        /// <summary>Minimum years of experience required. 0 means "not applicable" (SRS §6.3).</summary>
        public int MinYearsExperience { get; init; }

        /// <summary>Minimum education level required. None means "not applicable" (SRS §6.3).</summary>
        public EducationLevel MinEducationLevel { get; init; }

        public MatchWeights Weights { get; init; } = MatchWeights.Default;
    }
}
