

namespace Smart_ATS.Core.Models
{
    public class CvProfile
    {
        /// <summary>
        /// Normalized, de-duplicated skill names (after alias resolution) found in the CV text
        /// (FR-PARSE-03/04/§6.6). Candidate-declared-only skills (FR-PARSE-08) must NOT be included here.
        /// </summary>
        public IReadOnlyCollection<string> Skills { get; init; } = Array.Empty<string>();

        public double YearsOfExperience { get; init; }
        public EducationLevel EducationLevel { get; init; }

    }
}
