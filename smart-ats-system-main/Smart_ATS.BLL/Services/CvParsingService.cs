//using DocumentFormat.OpenXml.Packaging;
//using System.Text;
////using UglyToad.PdfPig;

//namespace SATS.Services
//{
//    public class CvParsingService : ICvParsingService
//    {
//        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".docx" };
//        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

//        public async Task<(string RelativePath, string ExtractedText)> SaveAndExtractAsync(IFormFile file, string webRootPath)
//        {
//            if (file == null || file.Length == 0)
//                throw new InvalidOperationException("No file was uploaded.");

//            if (file.Length > MaxFileSizeBytes)
//                throw new InvalidOperationException("File size exceeds the 5 MB limit.");

//            var extension = Path.GetExtension(file.FileName);
//            if (!AllowedExtensions.Contains(extension))
//                throw new InvalidOperationException("Only PDF and DOCX files are allowed.");

//            var uploadsFolder = Path.Combine(webRootPath, "uploads", "cvs");
//            Directory.CreateDirectory(uploadsFolder);

//            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
//            var fullPath = Path.Combine(uploadsFolder, uniqueFileName);

//            using (var stream = new FileStream(fullPath, FileMode.Create))
//            {
//                await file.CopyToAsync(stream);
//            }

//            var text = ExtractText(fullPath);
//            var relativePath = Path.Combine("uploads", "cvs", uniqueFileName).Replace("\\", "/");
//            return (relativePath, text);
//        }

//        public string ExtractText(string filePath)
//        {
//            var extension = Path.GetExtension(filePath);
//            return extension.ToLowerInvariant() switch
//            {
//                ".pdf" => ExtractFromPdf(filePath),
//                ".docx" => ExtractFromDocx(filePath),
//                _ => string.Empty
//            };
//        }

//        private static string ExtractFromPdf(string filePath)
//        {
//            var sb = new StringBuilder();
//            using (var document = PdfDocument.Open(filePath))
//            {
//                foreach (var page in document.GetPages())
//                {
//                    sb.AppendLine(page.Text);
//                }
//            }
//            return Normalize(sb.ToString());
//        }

//        private static string ExtractFromDocx(string filePath)
//        {
//            var sb = new StringBuilder();
//            using (var doc = WordprocessingDocument.Open(filePath, false))
//            {
//                var body = doc.MainDocumentPart?.Document?.Body;
//                if (body != null)
//                {
//                    sb.Append(body.InnerText);
//                }
//            }
//            return Normalize(sb.ToString());
//        }

//        // Collapse whitespace so skill matching is more reliable
//        private static string Normalize(string text)
//        {
//            if (string.IsNullOrWhiteSpace(text))
//                return string.Empty;

//            var normalized = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ");
//            return normalized.Trim();
//        }
//    }
//}
