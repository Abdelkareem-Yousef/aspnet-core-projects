using Smart_ATS.Core.Models;

namespace Smart_ATS.Core.Matcing
{

    /// <summary>
    /// Implements the weighted, rule-based formula from SRS §6 exactly, including the weight
    /// reallocation in §6.5. Verified by hand against every scenario in SRS §9.2 (TC-MATCH-01..09)
    /// before shipping — see SmartATS.Core's README for the worked numbers.
    /// </summary>
    public class MatchingEngine : IMatchingEngine
    {
        public MatchResult Calculate(JobCriteria job, CvProfile cv)
        {
            var cvSkills = new HashSet<string>(cv.Skills, StringComparer.OrdinalIgnoreCase);

            var matchedRequired = job.RequiredSkills.Where(s => cvSkills.Contains(s)).ToList();
            var missingRequired = job.RequiredSkills.Except(matchedRequired, StringComparer.OrdinalIgnoreCase).ToList();
            var matchedPreferred = job.PreferredSkills.Where(s => cvSkills.Contains(s)).ToList();
            var missingPreferred = job.PreferredSkills.Except(matchedPreferred, StringComparer.OrdinalIgnoreCase).ToList();

            // ---- §6.3: each criterion's partial score (0..1), or null = "not applicable" ----
            double? sRequired = job.RequiredSkills.Count == 0
                ? null
                : (double)matchedRequired.Count / job.RequiredSkills.Count;

            double? sPreferred = job.PreferredSkills.Count == 0
                ? null
                : (double)matchedPreferred.Count / job.PreferredSkills.Count;

            double? sExperience = job.MinYearsExperience <= 0
                ? null
                : Math.Min(cv.YearsOfExperience / job.MinYearsExperience, 1.0);

            double? sEducation = job.MinEducationLevel == EducationLevel.None
                ? null
                : ComputeEducationScore(job.MinEducationLevel, cv.EducationLevel);

            // ---- §6.5: keep only the applicable criteria, reallocate their weights proportionally ----
            var criteria = new List<(string Name, double? Partial, int Weight)>
        {
            ("Required skills", sRequired, job.Weights.Required),
            ("Preferred skills", sPreferred, job.Weights.Preferred),
            ("Experience", sExperience, job.Weights.Experience),
            ("Education", sEducation, job.Weights.Education),
        };

            var applicable = criteria.Where(c => c.Partial.HasValue).ToList();
            var totalApplicableWeight = applicable.Sum(c => c.Weight);

            var breakdown = new List<CriterionBreakdown>();
            int? finalScore = null;

            if (totalApplicableWeight > 0)
            {
                var weightedSum = applicable.Sum(c => c.Weight * c.Partial!.Value);
                finalScore = (int)Math.Round(100.0 * weightedSum / totalApplicableWeight, MidpointRounding.AwayFromZero);

                foreach (var c in criteria)
                {
                    var isApplicable = c.Partial.HasValue;
                    var effectiveWeight = isApplicable ? (100.0 * c.Weight / totalApplicableWeight) : 0;
                    var contribution = isApplicable ? (effectiveWeight * c.Partial!.Value) : 0;

                    breakdown.Add(new CriterionBreakdown
                    {
                        CriterionName = c.Name,
                        IsApplicable = isApplicable,
                        PartialScore = c.Partial ?? 0,
                        Weight = c.Weight,
                        EffectiveWeight = Math.Round(effectiveWeight, 2),
                        PointContribution = Math.Round(contribution, 2),
                    });
                }
            }
            // else: nothing was applicable at all -> finalScore stays null ("undetermined", §6.5 / TC-MATCH-05)

            return new MatchResult
            {
                Score = finalScore,
                MatchLevel = DescribeLevel(finalScore),
                Breakdown = breakdown,
                MatchedRequiredSkills = matchedRequired,
                MissingRequiredSkills = missingRequired,
                MatchedPreferredSkills = matchedPreferred,
                MissingPreferredSkills = missingPreferred,
                ExperienceGapYears = Math.Max(0, job.MinYearsExperience - cv.YearsOfExperience),
                EducationRequirementMet = sEducation is null || sEducation.Value >= 1.0,
            };
        }

        /// <summary>§6.3: 1 if the CV meets or exceeds the requirement; otherwise 1 - (0.5 × level gap), floored at 0.</summary>
        private static double ComputeEducationScore(EducationLevel required, EducationLevel actual)
        {
            if (actual >= required) return 1.0;
            var gap = (int)required - (int)actual;
            return Math.Max(0, 1.0 - 0.5 * gap);
        }

        /// <summary>§6.8 — for display only, never used for filtering or automated decisions (BR-05).</summary>
        private static string DescribeLevel(int? score) => score switch
        {
            null => "Undetermined",
            >= 80 => "High match",
            >= 60 => "Medium match",
            _ => "Low match",
        };
    }
}
