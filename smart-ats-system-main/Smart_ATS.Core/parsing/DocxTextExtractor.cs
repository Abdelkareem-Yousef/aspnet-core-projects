using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Smart_ATS.Core.Parsing;

namespace Smart_ATS.Parsing
{

    internal  class DocxCvTextExtractor
    {
        public static string ExtractText(Stream fileStream)
        {
            try
            {
                using var document = WordprocessingDocument.Open(fileStream, false);
                var body = document.MainDocumentPart?.Document?.Body;

                if (body is null)
                    throw new CvParsingException("This DOCX file has no readable content.");

                var text = string.Join("\n", body.Descendants<Paragraph>().Select(p => p.InnerText));

                if (string.IsNullOrWhiteSpace(text))
                    throw new CvParsingException("No extractable text found in this DOCX file.");

                return text;
            }
            catch (CvParsingException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new CvParsingException("Could not read this DOCX file — it may be corrupted.", ex);
            }
        }
    }
}