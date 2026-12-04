using System.Text.RegularExpressions;

namespace Smart_ATS.Core.Parsing
{

    /// <summary>
    /// Best-effort extraction of email/phone from free text (FR-PARSE-02). Name extraction is left
    /// out on purpose — reliably picking "the candidate's name" out of free text needs more than a
    /// regex, so FR-PARSE-07 has the candidate confirm/type it during review instead.
    /// </summary>
    public static class ContactInfoExtractor
    {
        private static readonly Regex EmailPattern = new(@"[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+", RegexOptions.Compiled);
        private static readonly Regex PhonePattern = new(@"(\+?\d[\d\s\-\(\)]{7,}\d)", RegexOptions.Compiled);

        public static string? ExtractEmail(string text) => EmailPattern.Match(text) is { Success: true } m ? m.Value : null;

        public static string? ExtractPhone(string text) => PhonePattern.Match(text) is { Success: true } m ? m.Value.Trim() : null;
    }
}