using Smart_ATS.Core.Models;

namespace Smart_ATS.Core.Parsing
{
    /// <summary>Finds the highest education level mentioned in the CV text via keyword matching (FR-PARSE-06).</summary>
    public static class EducationExtractor
    {
        // Checked from highest to lowest; the first match found is the highest level mentioned.
        private static readonly (EducationLevel Level, string[] Keywords)[] LevelKeywords =
        {
            (EducationLevel.Doctorate, new[] { "phd", "ph.d", "doctorate", "doctoral" }),
            (EducationLevel.Master, new[] { "master's", "masters", "m.sc", "msc", "mba", "m.eng" }),
            (EducationLevel.Bachelor, new[] { "bachelor", "b.sc", "bsc", "b.eng", "beng", "licence", "undergraduate degree" }),
            (EducationLevel.Diploma, new[] { "diploma", "associate degree" }),
            (EducationLevel.HighSchool, new[] { "high school", "secondary school", "thanaweya" }),
        };

        public static EducationLevel ExtractHighestLevel(string text)
        {
            var lower = text.ToLowerInvariant();
            foreach (var (level, keywords) in LevelKeywords)
            {
                if (keywords.Any(lower.Contains))
                    return level;
            }
            return EducationLevel.None;
        }
    }
}
