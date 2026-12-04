using Smart_ATS.Core.Models;
using Smart_ATS.Core.Normalization;
using Smart_ATS.Parsing;


namespace Smart_ATS.Core.Parsing
{

    public class CvParser  : ICvParser
    {
        public ParsedCvDate Parse(Stream fileStream, string fileName, IReadOnlyCollection<SkillDictionaryEntry> dictionary)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            var text = extension switch
            {
                ".pdf" => PdfTextExtractor.ExtractText(fileStream),
                ".docx" => DocxCvTextExtractor.ExtractText(fileStream),
                _ => throw new CvParsingException($"Unsupported file type '{extension}'. Only PDF and DOCX are accepted (FR-CV-01).")
            };

            var skills = SkillNormalizer.ExtractSkills(text, dictionary);
            var years = ExperienceDateParser.CalculateTotalYears(text);
            var education = EducationExtractor.ExtractHighestLevel(text);
            var email = ContactInfoExtractor.ExtractEmail(text);
            var phone = ContactInfoExtractor.ExtractPhone(text);

            // FR-PARSE-11: warn the candidate when extraction looks weak.
            var isWeak = skills.Count == 0 || years == 0;

            return new ParsedCvDate
            {
                FullText = text,
                DetectedEmail = email,
                DetectedPhone = phone,
                DetectedSkills = skills,
                DetectedYearsOfExperience = years,
                DetectedEducationLevel = education,
                IsWeakExtraction = isWeak
            };
        }
    }


}