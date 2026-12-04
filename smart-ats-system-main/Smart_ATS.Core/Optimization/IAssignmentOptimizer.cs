namespace SmartATS.Core.Optimization
{

    public interface IAssignmentOptimizer
    {
        /// <summary>
        /// Finds the one-to-one candidate-to-job assignment that MAXIMIZES total match score across
        /// the whole batch (not just the best pick for each candidate individually — see the worked
        /// example in the README for why that distinction matters). Deterministic and pure, same as
        /// IMatchingEngine: no I/O, no database access.
        /// </summary>
        AssignmentResult Optimize(AssignmentProblem problem);
    }
}