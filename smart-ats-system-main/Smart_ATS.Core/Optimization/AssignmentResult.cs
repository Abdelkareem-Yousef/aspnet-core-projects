namespace SmartATS.Core.Optimization
{

    public class AssignmentPair
    {
        public int CandidateId { get; init; }
        public int JobId { get; init; }
        public double Score { get; init; }
    }

    public class AssignmentResult
    {
        public IReadOnlyList<AssignmentPair> Assignments { get; init; } = Array.Empty<AssignmentPair>();
        public double TotalScore { get; init; }

        /// <summary>Candidates left over when there are more candidates than open jobs.</summary>
        public IReadOnlyList<int> UnassignedCandidateIds { get; init; } = Array.Empty<int>();

        /// <summary>Jobs left over when there are more open jobs than candidates.</summary>
        public IReadOnlyList<int> UnassignedJobIds { get; init; } = Array.Empty<int>();
    }
}