using NashGame.Shared.Dtos;

namespace NashGame.Business.Constants.Nash
{
    public static class ParetoAnalyzer
    {
        public static void Analyze(double[,] payoffsA, double[,] payoffsB, string[] strategyNamesA, string[] strategyNamesB, AnalysisResultDto result,
            List<(int rowA, int colB)> nashEquilibria)
        {
            int rows = payoffsA.GetLength(0);
            int cols = payoffsA.GetLength(1);

            // All Results: (payA, payB, rowIndex, colIndex)
            var outcomes = new List<(double pA, double pB, int r, int c)>();
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    outcomes.Add((payoffsA[r, c], payoffsB[r, c], r, c));

            // ─── Pareto optimal set ───────────────────────────────────
            var paretoSet = new List<(double pA, double pB, int r, int c)>();

            foreach (var candidate in outcomes)
            {
                bool dominated = outcomes.Any(other =>
                    other.pA >= candidate.pA &&
                    other.pB >= candidate.pB &&
                    (other.pA > candidate.pA || other.pB > candidate.pB) &&
                    !(other.r == candidate.r && other.c == candidate.c));

                if (!dominated)
                    paretoSet.Add(candidate);
            }

            result.ParetoOptimalOutcomes = paretoSet
                .Select(o => (strategyNamesA[o.r], strategyNamesB[o.c]))
                .ToList();

            // ─── Maximum social welfare ───────────────────────────────
            var maxW = outcomes.OrderByDescending(o => o.pA + o.pB).First();
            result.MaxWelfareOutcome = (strategyNamesA[maxW.r], strategyNamesB[maxW.c]);
            result.MaxWelfareValue = maxW.pA + maxW.pB;

            // ─── Nash-Pareto comparison ──────────────────────────
            if (nashEquilibria.Count == 0)
            {
                result.IsNashPareto = false;
            }
            else
            {
                result.IsNashPareto = nashEquilibria.All(nash =>
                    paretoSet.Any(p => p.r == nash.rowA && p.c == nash.colB));
            }

            // Also update the current IsParetoOptimal field (for compatibility with NashSolver)
            result.IsParetoOptimal = result.IsNashPareto;

            // ─── Create Report ───────────────────────────────────────────
            result.ParetoReportText = BuildReport(
                result, strategyNamesA, strategyNamesB,
                paretoSet, maxW, nashEquilibria);
        }

        // ─── Report Creating ────────────────────────────────────────────
        private static string BuildReport(AnalysisResultDto r, string[] namesA, string[] namesB, List<(double pA, double pB, int row, int col)> paretoSet, (double pA, double pB, int row, int col) maxW, List<(int rowA, int colB)> nash)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("          PARETO & SOCIAL WELFARE ANALYSIS         ");
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine();

            sb.AppendLine("[ PARETO OPTIMAL OUTCOMES ]");
            if (paretoSet.Count == 0)
            {
                sb.AppendLine("  (No Pareto optimal outcome found)");
            }
            else
            {
                foreach (var p in paretoSet)
                    sb.AppendLine($"  • ({namesA[p.row]}, {namesB[p.col]})  →  A: {p.pA:F2}, B: {p.pB:F2}");
            }
            sb.AppendLine();

            sb.AppendLine("[ SOCIAL WELFARE MAXIMUM ]");
            sb.AppendLine($"  Highest total payoff : ({namesA[maxW.row]}, {namesB[maxW.col]})");
            sb.AppendLine($"  Total welfare value  : {r.MaxWelfareValue:F2}" +
                          $"  (A: {maxW.pA:F2} + B: {maxW.pB:F2})");
            sb.AppendLine();

            sb.AppendLine("[ NASH AND PARETO RELATIONSHIP ]");
            if (nash.Count == 0)
            {
                sb.AppendLine("  Comparison cannot be made as no pure Nash equilibrium was found.");
            }
            else if (r.IsNashPareto)
            {
                sb.AppendLine("  ✓ Nash equilibrium/equilibria is Pareto optimal.");
                sb.AppendLine("  The competitive outcome is also socially efficient.");
            }
            else
            {
                sb.AppendLine("  ✗ Nash equilibrium/equilibria is NOT Pareto optimal.");
                sb.AppendLine("  This is a classic 'Prisoner's Dilemma' situation:");
                sb.AppendLine("  Individual rationality leads to social inefficiency.");
                sb.AppendLine("  Both firms could achieve a better outcome by cooperating");
                sb.AppendLine("  — however, individual incentives do not allow for this.");
            }
            sb.AppendLine();

            sb.AppendLine("[ MARKET INTERPRETATION ]");
            sb.AppendLine($"  The combination that creates the highest total value in the market:");
            sb.AppendLine($"  ({namesA[maxW.row]}, {namesB[maxW.col]})");

            if (!r.IsNashPareto && nash.Count > 0)
            {
                sb.AppendLine("  However, a competitive market cannot reach this outcome on its own.");
                sb.AppendLine("  Regulatory intervention, contractual mechanisms, or");
                sb.AppendLine("  long-term relationships (see Repeated Game analysis)");
                sb.AppendLine("  may achieve this efficiency.");
            }
            else if (nash.Count > 0)
            {
                sb.AppendLine("  The competitive environment already naturally produces");
                sb.AppendLine("  the most efficient outcome — no external intervention is needed.");
            }
            return sb.ToString();
        }
    }
}
