//using SATS.Models;
//using System.Text.RegularExpressions;

//namespace SATS.Services
//{
//    public class SkillExtractionService : ISkillExtractionService
//    {
//        public List<string> ExtractSkills(string text, IEnumerable<Skill> knownSkills)
//        {
//            var found = new List<string>();
//            if (string.IsNullOrWhiteSpace(text))
//                return found;

//            foreach (var skill in knownSkills)
//            {
//                if (Matches(text, skill.Name) || MatchesAnyAlias(text, skill.Aliases))
//                {
//                    found.Add(skill.Name);
//                }
//            }

//            return found.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
//        }

//        private static bool MatchesAnyAlias(string text, string? aliases)
//        {
//            if (string.IsNullOrWhiteSpace(aliases))
//                return false;

//            foreach (var alias in aliases.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
//            {
//                if (Matches(text, alias))
//                    return true;
//            }
//            return false;
//        }

//        // Word-boundary, case-insensitive match so "Java" doesn't match "JavaScript"
//        private static bool Matches(string text, string term)
//        {
//            if (string.IsNullOrWhiteSpace(term))
//                return false;

//            var pattern = $@"(?<![A-Za-z0-9+#]){Regex.Escape(term)}(?![A-Za-z0-9+#])";
//            return Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase);
//        }
//    }
//}
