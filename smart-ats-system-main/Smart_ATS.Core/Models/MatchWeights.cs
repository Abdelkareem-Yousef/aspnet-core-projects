namespace Smart_ATS.Core.Models
{

    /// <summary>The four criterion weights from SRS §6.4. Must total 100 — validated by the BLL (BR-01), not here.</summary>
    public class MatchWeights
    {
        public int Required { get; init; } = 50;
        public int Preferred { get; init; } = 15;
        public int Experience { get; init; } = 25;
        public int Education { get; init; } = 10;

        public static MatchWeights Default => new();
    }
}