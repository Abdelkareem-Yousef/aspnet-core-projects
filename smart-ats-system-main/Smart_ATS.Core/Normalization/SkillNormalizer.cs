using Smart_ATS.Core.Parsing;
using System.Text.RegularExpressions;

namespace Smart_ATS.Core.Normalization
{

    /// <summary>
    /// Matches dictionary skills (and their aliases) against free text using word boundaries, so "C"
    /// is never matched inside "Cloud" (FR-PARSE-03 / TC-PARSE-01), with special handling for
    /// symbol-heavy names like "C#", "C++" and ".NET" that a plain \b boundary doesn't bound cleanly.
    /// </summary>
    public static class SkillNormalizer
    {
        private static readonly HashSet<string> SymbolHeavyNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "C#", "C++", ".NET", "F#", "Node.js", "Vue.js", "Next.js", "Nuxt.js", "Express.js"
        };

        /// <summary>Returns the distinct set of canonical skill names found in the given text (FR-PARSE-04, §6.6).</summary>
        public static HashSet<string> ExtractSkills(string text, IReadOnlyCollection<SkillDictionaryEntry> dictionary)
        {
            var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var entry in dictionary)
            {
                var namesToCheck = new List<string> { entry.CanonicalName };
                namesToCheck.AddRange(entry.Aliases);

                if (namesToCheck.Any(name => Matches(text, name)))
                    found.Add(entry.CanonicalName); // always store the canonical name, never the alias
            }

            return found;
        }

        private static bool Matches(string text, string skillName)
        {
            var pattern = SymbolHeavyNames.Contains(skillName)
                ? $@"(?<![A-Za-z0-9]){Regex.Escape(skillName)}(?![A-Za-z0-9])"
                : $@"\b{Regex.Escape(skillName)}\b";

            return Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase);
        }
    }
}
