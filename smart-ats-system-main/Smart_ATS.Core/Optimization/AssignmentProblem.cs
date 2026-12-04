namespace SmartATS.Core.Optimization
{

    /// <summary>
    /// Input to the optimizer: a pool of candidates, a pool of open jobs, and the match score of
    /// every (candidate, job) pair — typically scores already computed by IMatchingEngine for each
    /// pair. This is a SEPARATE, OPTIONAL feature: it never changes how an individual match score
    /// is calculated, it only suggests how to best SPREAD already-shortlisted candidates across
    /// several similar openings. The recruiter still makes every final decision (BR-05 still applies).
    /// </summary>
    public class AssignmentProblem
    {
        public IReadOnlyList<int> CandidateIds { get; init; } = Array.Empty<int>();
        public IReadOnlyList<int> JobIds { get; init; } = Array.Empty<int>();

        /// <summary>UtilityMatrix[i][j] = match score of CandidateIds[i] against JobIds[j]. Must be CandidateIds.Count x JobIds.Count, values >= 0.</summary>
        public IReadOnlyList<IReadOnlyList<double>> UtilityMatrix { get; init; } = Array.Empty<IReadOnlyList<double>>();
    }
}