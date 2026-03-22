using NashGame.Shared.Dtos;

namespace NashGame.Business.Constants.Nash
{
    public static class MixedStrategySolver
    {
        private const double Tolerance = 1e-10;

        public static MixedStrategyResultDto Solve(
            double[,] payoffsA,
            double[,] payoffsB,
            string[] strategyNames)
        {
            var result = new MixedStrategyResultDto
            {
                PlayerAStrategy1Name = strategyNames[0],
                PlayerAStrategy2Name = strategyNames[1],
                PlayerBStrategy1Name = strategyNames[2],
                PlayerBStrategy2Name = strategyNames[3]
            };

            double a = payoffsA[0, 0]; // A:s1, B:s1
            double b = payoffsA[0, 1]; // A:s1, B:s2
            double c = payoffsA[1, 0]; // A:s2, B:s1
            double d = payoffsA[1, 1]; // A:s2, B:s2

            double e = payoffsB[0, 0]; // A:s1, B:s1
            double f = payoffsB[0, 1]; // A:s1, B:s2
            double g = payoffsB[1, 0]; // A:s2, B:s1
            double h = payoffsB[1, 1]; // A:s2, B:s2

            bool s1s1Nash = IsBestResponseA(a, c) && IsBestResponseB(e, f);
            bool s1s2Nash = IsBestResponseA(b, d) && IsBestResponseB(f, h);
            bool s2s1Nash = IsBestResponseA(c, a) && IsBestResponseB(g, h); // A s2, B s1
            bool s2s2Nash = IsBestResponseA(d, b) && IsBestResponseB(h, g); // A s2, B s2

            int pureNashCount = (s1s1Nash ? 1 : 0) + (s1s2Nash ? 1 : 0)
                               + (s2s1Nash ? 1 : 0) + (s2s2Nash ? 1 : 0);

            if (pureNashCount == 2)
            {
                // If there are two-player Nash equilibria, there is also a mixed equilibrium (Nash’s existence theorem)
                // We continue with the calculation
            }
            else if (pureNashCount == 1)
            {
                result.WarningMessage =
                    "This game has a single pure Nash equilibrium. " +
                    "Mixed strategy equilibrium can be calculated theoretically, but " +
                    "in market analysis, the pure equilibrium is far more dominant and meaningful.";
            }

            // q calculation (probability of B playing s1)
            // A indifference condition: e·q + f·(1-q) = g·q + h·(1-q)
            double denomQ = (e - f - g + h);
            if (Math.Abs(denomQ) < Tolerance)
            {
                result.EquilibriumFound = false;
                result.WarningMessage =
                   "Mixed strategy equilibrium could not be calculated: " +
                    "Player A's payoff columns are proportional — " +
                    "A always prefers the same strategy, indifference condition cannot be satisfied.";
                result.ReportText = BuildNoEquilibriumReport(result.WarningMessage, strategyNames);
                return result;
            }

            double q = (h - f) / denomQ;

            // p calculation (probability of A playing s1)
            // B indifference condition: a·p + c·(1-p) = b·p + d·(1-p)
            double denomP = (a - b - c + d);
            if (Math.Abs(denomP) < Tolerance)
            {
                result.PlayerBProbability = q;
                result.EquilibriumFound = false;
                result.WarningMessage =
                    "Mixed strategy equilibrium could not be calculated: " +
                    "Player B's payoff rows are proportional — " +
                    "B always prefers the same strategy, indifference condition cannot be satisfied.";
                result.ReportText = BuildNoEquilibriumReport(result.WarningMessage, strategyNames);
                return result;
            }

            double p = (d - c) / denomP;

            // Are the probabilities within the [0,1] range?
            if (p < -Tolerance || p > 1 + Tolerance || q < -Tolerance || q > 1 + Tolerance)
            {
                result.PlayerAProbability = p;
                result.PlayerBProbability = q;
                result.EquilibriumFound = false;
                result.WarningMessage =
                    $"Mixed strategy equilibrium is outside the [0,1] range for this game " +
                    $"(p={p:F4}, q={q:F4}). No mixed strategy equilibrium exists for this game.";
                result.ReportText = BuildNoEquilibriumReport(result.WarningMessage, strategyNames);
                return result;
            }

            // Clamp probabilities to [0,1] (numerical error tolerance)
            p = Math.Max(0, Math.Min(1, p));
            q = Math.Max(0, Math.Min(1, q));

            // Expected payoffs
            double expA = a * p * q + b * p * (1 - q) + c * (1 - p) * q + d * (1 - p) * (1 - q);
            double expB = e * p * q + f * p * (1 - q) + g * (1 - p) * q + h * (1 - p) * (1 - q);

            result.EquilibriumFound = true;
            result.PlayerAProbability = p;
            result.PlayerBProbability = q;
            result.ExpectedPayoffA = Math.Round(expA, 4);
            result.ExpectedPayoffB = Math.Round(expB, 4);
            result.ReportText = BuildReport(result, strategyNames, p, q, expA, expB);

            return result;
        }

        private static bool IsBestResponseA(double own, double other) => own >= other;
        private static bool IsBestResponseB(double own, double other) => own >= other;

        private static string BuildReport(MixedStrategyResultDto r, string[] names, double p, double q, double expA, double expB)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("      Mixed Strategy Equilibrium Analysis          ");
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine();

            if (!string.IsNullOrEmpty(r.WarningMessage))
            {
                sb.AppendLine($"⚠ Warning: {r.WarningMessage}");
                sb.AppendLine();
            }

            sb.AppendLine("[ EQUILIBRIUM PROBABILITIES ]");
            sb.AppendLine($"  Player A:");
            sb.AppendLine($"    → '{names[0]}' probability of playing : %{p * 100:F1}");
            sb.AppendLine($"    → '{names[1]}' probability of playing : %{(1 - p) * 100:F1}");
            sb.AppendLine();
            sb.AppendLine($"  Player B:");
            sb.AppendLine($"    → '{names[2]}' probability of playing : %{q * 100:F1}");
            sb.AppendLine($"    → '{names[3]}' probability of playing : %{(1 - q) * 100:F1}");
            sb.AppendLine();

            sb.AppendLine("[ EXPECTED LEARNING OUTCOMES ]");
            sb.AppendLine($"  Player A's expected gain : {expA:F4}");
            sb.AppendLine($"  Player B's expected gain : {expB:F4}");
            sb.AppendLine();

            sb.AppendLine("[ MARKET ANALYSIS ]");
            sb.AppendLine(InterpretMixed(p, q, names));

            return sb.ToString();
        }

        private static string BuildNoEquilibriumReport(string warning, string[] names)
        {
            return "═══════════════════════════════════════════════════\n" +
                   "       MIXED STRATEGY EQUILIBRIUM ANALYSIS          \n" +
                   "═══════════════════════════════════════════════════\n\n" +
                   $"RESULT: No mixed-strategy equilibrium was found.\n\n" +
                   $"DESCRIPTION: {warning}\n\n" +
                   "Suggestion: Pure Nash Equilibrium or Dominant Strategy " +
                   "run the analyses.";
        }

        private static string InterpretMixed(double p, double q, string[] names)
        {
            var sb = new System.Text.StringBuilder();

            if (Math.Abs(p - 0.5) < 0.05 && Math.Abs(q - 0.5) < 0.05)
            {
                sb.AppendLine("  Both companies are likely to adopt their strategies with roughly equal probability");
                sb.AppendLine("  is choosing. There is significant uncertainty in the market.");
                sb.AppendLine("  Every company finds it difficult to predict its competitors' behavior.");
            }
            else
            {
                if (p > 0.5)
                    sb.AppendLine($"  Player A is predominantly inclined towards the '{names[0]}' strategy ({p * 100:F0}%).");
                else
                    sb.AppendLine($"  Player A is predominantly inclined towards the '{names[1]}' strategy ({(1 - p) * 100:F0}%).");

                if (q > 0.5)
                    sb.AppendLine($"  Player B is predominantly inclined towards the '{names[2]}' strategy ({q * 100:F0}%).");
                else
                    sb.AppendLine($"  Player B is predominantly inclined towards the '{names[3]}' strategy ({(1 - q) * 100:F0}%).");
            }

            sb.AppendLine();
            sb.AppendLine("  At this equilibrium point, neither firm can increase");
            sb.AppendLine("  its payoff by unilaterally changing its strategy.");
            sb.AppendLine("  Unpredictable (randomized) pricing or");
            sb.AppendLine("  product positioning in the market acts as the equilibrium mechanism.");

            return sb.ToString();
        }
    }
}
