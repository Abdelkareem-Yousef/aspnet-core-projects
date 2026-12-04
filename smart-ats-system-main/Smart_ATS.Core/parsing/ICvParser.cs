using Smart_ATS.Core.Models;

namespace Smart_ATS.Core.Parsing
{


    public interface ICvParser
    {
        /// <summary>
        /// Extracts raw text from a PDF or DOCX file, then runs skill/experience/education extraction
        /// against the given skills dictionary. Throws CvParsingException on failure — a corrupted
        /// file, a password-protected PDF, or a scanned image with no text layer (FR-CV-05).
        /// </summary>
        ParsedCvDate Parse(Stream fileStream, string fileName, IReadOnlyCollection<SkillDictionaryEntry> dictionary);
    }
}