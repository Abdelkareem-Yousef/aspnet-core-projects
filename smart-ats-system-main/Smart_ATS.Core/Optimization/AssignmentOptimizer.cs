namespace SmartATS.Core.Optimization
{

    /// <summary>
    /// Classic Kuhn-Munkres (Hungarian) algorithm, O(n^3), adapted to MAXIMIZE total utility and to
    /// accept rectangular inputs (padded internally with zero-utility dummy rows/columns — these never
    /// win over a real pairing since utility/scores are always >= 0).
    ///
    /// This exact loop structure was prototyped in Python and checked against SciPy's
    /// linear_sum_assignment on 50 random trials (square and rectangular, sizes 2x2 to 7x7) before
    /// being ported here, since an assignment algorithm that's merely "probably right" isn't good
    /// enough. See SmartATS.Core's README for the verification summary and a worked example.
    /// </summary>
    public class AssignmentOptimizer : IAssignmentOptimizer
    {
        public AssignmentResult Optimize(AssignmentProblem problem)
        {
            var candidateIds = problem.CandidateIds;
            var jobIds = problem.JobIds;
            var utility = problem.UtilityMatrix;

            int rows = candidateIds.Count;
            int cols = jobIds.Count;
            int n = Math.Max(rows, cols);

            if (n == 0)
            {
                return new AssignmentResult { Assignments = Array.Empty<AssignmentPair>(), TotalScore = 0 };
            }

            // Pad to a square matrix with 0s — a dummy row/column never outscores a real pairing.
            var padded = new double[n, n];
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    padded[r, c] = utility[r][c];

            // Convert "maximize utility" into "minimize cost" by subtracting from the matrix max.
            double maxVal = 0;
            for (int r = 0; r < n; r++)
                for (int c = 0; c < n; c++)
                    maxVal = Math.Max(maxVal, padded[r, c]);

            var cost = new double[n, n];
            for (int r = 0; r < n; r++)
                for (int c = 0; c < n; c++)
                    cost[r, c] = maxVal - padded[r, c];

            var rowToCol = SolveMinimization(cost, n);

            var assignments = new List<AssignmentPair>();
            var assignedCandidateIdx = new HashSet<int>();
            var assignedJobIdx = new HashSet<int>();
            double total = 0;

            for (int r = 0; r < n; r++)
            {
                int c = rowToCol[r];
                if (r < rows && c < cols)
                {
                    assignments.Add(new AssignmentPair
                    {
                        CandidateId = candidateIds[r],
                        JobId = jobIds[c],
                        Score = utility[r][c]
                    });
                    total += utility[r][c];
                    assignedCandidateIdx.Add(r);
                    assignedJobIdx.Add(c);
                }
            }

            return new AssignmentResult
            {
                Assignments = assignments,
                TotalScore = total,
                UnassignedCandidateIds = candidateIds.Where((_, i) => !assignedCandidateIdx.Contains(i)).ToList(),
                UnassignedJobIds = jobIds.Where((_, i) => !assignedJobIdx.Contains(i)).ToList(),
            };
        }

        /// <summary>Returns, for each row (0..n-1), the column it ends up matched to.</summary>
        private static int[] SolveMinimization(double[,] originalCost, int n)
        {
            var c = (double[,])originalCost.Clone();

            // Step 1: subtract each row's minimum.
            for (int r = 0; r < n; r++)
            {
                var min = double.MaxValue;
                for (int col = 0; col < n; col++) min = Math.Min(min, c[r, col]);
                for (int col = 0; col < n; col++) c[r, col] -= min;
            }

            // Step 2: subtract each column's minimum.
            for (int col = 0; col < n; col++)
            {
                var min = double.MaxValue;
                for (int r = 0; r < n; r++) min = Math.Min(min, c[r, col]);
                for (int r = 0; r < n; r++) c[r, col] -= min;
            }

            int[] matchRowToCol;
            int[] matchColToRow;

            while (true)
            {
                (var matchedCount, matchRowToCol, matchColToRow) = MaximumZeroMatching(c, n);
                if (matchedCount == n) break; // every row matched to a zero -> optimal assignment found

                // König's theorem: an alternating-path walk from unmatched rows over zero-cost edges
                // tells us the minimum vertex cover, i.e. which rows/columns to treat as "covered".
                var zero = new bool[n, n];
                for (int r = 0; r < n; r++)
                    for (int col = 0; col < n; col++)
                        zero[r, col] = Math.Abs(c[r, col]) < 1e-9;

                var rowVisited = new bool[n];
                var colVisited = new bool[n];

                void Visit(int row)
                {
                    rowVisited[row] = true;
                    for (int col = 0; col < n; col++)
                    {
                        if (zero[row, col] && !colVisited[col])
                        {
                            colVisited[col] = true;
                            var next = matchColToRow[col];
                            if (next != -1 && !rowVisited[next])
                                Visit(next);
                        }
                    }
                }

                for (int r = 0; r < n; r++)
                    if (matchRowToCol[r] == -1)
                        Visit(r);

                // Covered rows = the UNvisited rows; covered columns = the visited columns (König's theorem).
                var coveredRow = new bool[n];
                var coveredCol = new bool[n];
                for (int r = 0; r < n; r++) coveredRow[r] = !rowVisited[r];
                for (int col = 0; col < n; col++) coveredCol[col] = colVisited[col];

                var minUncovered = double.MaxValue;
                for (int r = 0; r < n; r++)
                    for (int col = 0; col < n; col++)
                        if (!coveredRow[r] && !coveredCol[col])
                            minUncovered = Math.Min(minUncovered, c[r, col]);

                for (int r = 0; r < n; r++)
                    for (int col = 0; col < n; col++)
                    {
                        if (!coveredRow[r] && !coveredCol[col]) c[r, col] -= minUncovered;
                        else if (coveredRow[r] && coveredCol[col]) c[r, col] += minUncovered;
                    }
            }

            return matchRowToCol;
        }

        /// <summary>Maximum bipartite matching restricted to zero-cost edges, via Kuhn's augmenting-path algorithm.</summary>
        private static (int MatchedCount, int[] RowToCol, int[] ColToRow) MaximumZeroMatching(double[,] c, int n)
        {
            var zero = new bool[n, n];
            for (int r = 0; r < n; r++)
                for (int col = 0; col < n; col++)
                    zero[r, col] = Math.Abs(c[r, col]) < 1e-9;

            var matchColToRow = new int[n];
            Array.Fill(matchColToRow, -1);

            bool TryAssign(int row, bool[] visitedCols)
            {
                for (int col = 0; col < n; col++)
                {
                    if (zero[row, col] && !visitedCols[col])
                    {
                        visitedCols[col] = true;
                        if (matchColToRow[col] == -1 || TryAssign(matchColToRow[col], visitedCols))
                        {
                            matchColToRow[col] = row;
                            return true;
                        }
                    }
                }
                return false;
            }

            var matchedCount = 0;
            for (var row = 0; row < n; row++)
            {
                var visitedCols = new bool[n];
                if (TryAssign(row, visitedCols)) matchedCount++;
            }

            var matchRowToCol = new int[n];
            Array.Fill(matchRowToCol, -1);
            for (var col = 0; col < n; col++)
                if (matchColToRow[col] != -1)
                    matchRowToCol[matchColToRow[col]] = col;

            return (matchedCount, matchRowToCol, matchColToRow);
        }
    }
}