using UglyToad.PdfPig;


namespace Smart_ATS.Core.Parsing
{


    internal static class PdfTextExtractor
    {
        public static string ExtractText(Stream fileStream)
        {
            try
            {
                using var document = PdfDocument.Open(fileStream);
                var text = string.Join("\n", document.GetPages().Select(p => p.Text));

                if (string.IsNullOrWhiteSpace(text))
                    throw new CvParsingException("No extractable text found — this looks like a scanned image with no text layer.");

                return text;
            }
            catch (CvParsingException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new CvParsingException("Could not read this PDF — it may be corrupted or password-protected.", ex);
            }
        }
    }

}