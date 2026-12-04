namespace Smart_ATS.Core.Models
{

    public class CriterionBreakdown
    {
        public string CriterionName { get; init; } = string.Empty; // "Required skills", "Preferred skills", "Experience", "Education"
        public bool IsApplicable { get; init; }

        /// <summary>0..1 — meaningless when IsApplicable is false.</summary>
        public double PartialScore { get; init; }

        /// <summary>The ORIGINAL weight from the job, before any reallocation (SRS §6.4).</summary>
        public int Weight { get; init; }

        /// <summary>The weight AFTER reallocation among the applicable criteria only (SRS §6.5).</summary>
        public double EffectiveWeight { get; init; }

        /// <summary>Points this criterion contributes to the final 0–100 score.</summary>
        public double PointContribution { get; init; }
    }
}