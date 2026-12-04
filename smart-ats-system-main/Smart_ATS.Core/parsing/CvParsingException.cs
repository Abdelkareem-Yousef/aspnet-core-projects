namespace Smart_ATS.Core.Parsing
{

    /// <summary>Thrown for a corrupted file, a password-protected PDF, or a scanned image with no extractable text (FR-CV-05).</summary>
    public class CvParsingException : Exception
    {
        public CvParsingException(string message) : base(message) { }
        public CvParsingException(string message, Exception inner) : base(message, inner) { }
    }
}