namespace Smart_ATS.BLL.DTOs
{
    /// <summary>
    /// The explanatory match report (FR-MATCH-06). This exact shape is also what is stored as JSON in
    /// Application.MatchReport, so a saved report can be shown again without recalculating.
    /// </summary>
    public class MatchReportDto
    {
        /// <summary>0–100, or null when no criterion applied ("undetermined", SRS §6.5).</summary>
        public int? Score { get; set; }
        public string MatchLevel { get; set; } = string.Empty;
        public bool IsUndetermined => Score is null;

        public List<CriterionDto> Breakdown { get; set; } = new();

        public List<string> MatchedRequiredSkills { get; set; } = new();
        public List<string> MissingRequiredSkills { get; set; } = new();
        public List<string> MatchedPreferredSkills { get; set; } = new();
        public List<string> MissingPreferredSkills { get; set; } = new();

        public double ExperienceGapYears { get; set; }
        public bool EducationRequirementMet { get; set; }

        /// <summary>The job's WeightsVersion this report was calculated with.</summary>
        public int WeightsVersion { get; set; }
        public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>BR-05: the score is advisory only.</summary>
        public string Disclaimer { get; set; } =
            "This score is an advisory indicator only. It is never used to filter or reject candidates automatically; every decision is made by a person.";
    }

    public class CriterionDto
    {
        public string Name { get; set; } = string.Empty;
        public bool IsApplicable { get; set; }
        /// <summary>0..1</summary>
        public double PartialScore { get; set; }
        /// <summary>Weight set on the job.</summary>
        public int Weight { get; set; }
        /// <summary>Weight after reallocation among applicable criteria.</summary>
        public double EffectiveWeight { get; set; }
        public double PointContribution { get; set; }
    }
}
