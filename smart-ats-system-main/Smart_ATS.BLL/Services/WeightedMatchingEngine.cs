//using SATS.Services;
//using Smart_ATS.DAL.Models;
//using Smart_ATS.DAL.Repositories.Interfaces;
//using System.Text;
//using Smart_ATS.BLL.Services.Interfaces;

//namespace Smart_ATS.BLL.Services
//{
//    // Rule-based weighted scoring:
//    //   Skills     = 70%  (weighted by per-skill importance set by the recruiter)
//    //   Experience = 20%  (candidate years vs job minimum)
//    //   Keywords   = 10%  (job title/company presence in CV text)
//    public class WeightedMatchingEngine : IMatchingEngine
//    {
//        private const double SkillsWeight = 0.70;
//        private const double ExperienceWeight = 0.20;
//        private const double KeywordsWeight = 0.10;

//        public MatchResult ComputeMatch(Job job, CandidateProfile candidate, string cvText, List<string> extractedSkills)
//        {
//            var requiredSkills = job.JobSkills?.ToList() ?? new List<JobSkill>();

//            var matched = new List<string>();
//            var missing = new List<string>();

//            double skillScore;
//            if (requiredSkills.Count == 0)
//            {
//                skillScore = 100; // no specific skills required -> full marks for this component
//            }
//            else
//            {
//                double totalWeight = requiredSkills.Sum(js => js.Weight);
//                double earnedWeight = 0;

//                foreach (var js in requiredSkills)
//                {
//                    var skillName = js.Skill?.Name ?? string.Empty;
//                    if (extractedSkills.Contains(skillName, StringComparer.OrdinalIgnoreCase))
//                    {
//                        matched.Add(skillName);
//                        earnedWeight += js.Weight;
//                    }
//                    else
//                    {
//                        missing.Add(skillName);
//                    }
//                }

//                skillScore = totalWeight > 0 ? (earnedWeight / totalWeight) * 100.0 : 100;
//            }

//            double experienceScore = ComputeExperienceScore(candidate.YearsOfExperience, job.MinYearsExperience);
//            double keywordScore = ComputeKeywordScore(job, cvText);

//            double total = (skillScore * SkillsWeight) + (experienceScore * ExperienceWeight) + (keywordScore * KeywordsWeight);
//            total = Math.Round(Math.Clamp(total, 0, 100), 1);

//            return new MatchResult
//            {
//                Score = total,
//                MatchedSkills = string.Join(", ", matched),
//                MissingSkills = string.Join(", ", missing),
//                Explanation = BuildExplanation(total, skillScore, experienceScore, keywordScore, matched.Count, missing.Count, candidate.YearsOfExperience, job.MinYearsExperience),
//                Suggestions = BuildSuggestions(missing, candidate.YearsOfExperience, job.MinYearsExperience),
//                ComputedDate = DateTime.UtcNow
//            };
//        }

//        private static double ComputeExperienceScore(int candidateYears, int requiredYears)
//        {
//            if (requiredYears <= 0)
//                return 100;
//            if (candidateYears >= requiredYears)
//                return 100;

//            // Partial credit proportional to how close the candidate is to the requirement
//            return Math.Round((double)candidateYears / requiredYears * 100.0, 1);
//        }

//        private static double ComputeKeywordScore(Job job, string cvText)
//        {
//            if (string.IsNullOrWhiteSpace(cvText))
//                return 0;

//            int checks = 0;
//            int hits = 0;

//            if (!string.IsNullOrWhiteSpace(job.Title))
//            {
//                checks++;
//                if (cvText.Contains(job.Title, StringComparison.OrdinalIgnoreCase))
//                    hits++;
//            }
//            if (!string.IsNullOrWhiteSpace(job.Company))
//            {
//                checks++;
//                if (cvText.Contains(job.Company, StringComparison.OrdinalIgnoreCase))
//                    hits++;
//            }

//            return checks == 0 ? 100 : Math.Round((double)hits / checks * 100.0, 1);
//        }

//        private static string BuildExplanation(double total, double skillScore, double experienceScore, double keywordScore,
//            int matchedCount, int missingCount, int candidateYears, int requiredYears)
//        {
//            var sb = new StringBuilder();
//            sb.AppendLine($"Overall match score: {total}/100.");
//            sb.AppendLine($"Skills ({SkillsWeight:P0} of total): {skillScore:0.#}/100 — {matchedCount} required skill(s) matched, {missingCount} not found in the CV.");
//            sb.AppendLine($"Experience ({ExperienceWeight:P0} of total): {experienceScore:0.#}/100 — candidate has {candidateYears} year(s); job requires {requiredYears}+.");
//            sb.AppendLine($"Keywords ({KeywordsWeight:P0} of total): {keywordScore:0.#}/100 — based on job title/company presence in the CV.");
//            sb.Append("Note: this score is an advisory indicator only; the final hiring decision rests with the employer.");
//            return sb.ToString();
//        }

//        private static string BuildSuggestions(List<string> missingSkills, int candidateYears, int requiredYears)
//        {
//            var suggestions = new List<string>();

//            if (missingSkills.Count > 0)
//            {
//                suggestions.Add($"If you have experience with: {string.Join(", ", missingSkills)} — make sure these are clearly listed in your CV, as the system could not find them.");
//            }

//            if (candidateYears < requiredYears)
//            {
//                suggestions.Add($"The job asks for {requiredYears}+ years of experience. Highlight projects, internships, or freelance work that demonstrate equivalent practical experience.");
//            }

//            if (suggestions.Count == 0)
//            {
//                suggestions.Add("Your CV aligns well with the job requirements. Ensure your most relevant achievements are easy to find near the top.");
//            }

//            return string.Join("\n", suggestions);
//        }
//    }
//}
