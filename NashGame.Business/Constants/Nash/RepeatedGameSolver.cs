using NashGame.Shared.Dtos;

namespace NashGame.Business.Constants.Nash
{
    public static class RepeatedGameSolver
    {
        private const double Tolerance = 1e-10;
        public static RepeatedGameResultDto Solve(double[,] payoffsA, double[,] payoffsB, double discountFactor, int cooperationRowA = 0, int cooperationColB = 0)
        {
            var result = new RepeatedGameResultDto
            {
                DiscountFactor = discountFactor
            };

            // % correction
            if (discountFactor <= 0 || discountFactor >= 1)
            {
                result.AnalysisSuccessful = false;
                result.WarningMessage =
                    "Discount factor (%) must be between 0 and 1 (exclusive). " +
                    "Example: For an annual discount rate of 10%, δ = 0.909";
                result.ReportText = BuildErrorReport(result.WarningMessage);
                return result;
            }

            int rowsA = payoffsA.GetLength(0);
            int colsB = payoffsA.GetLength(1);

            if (rowsA < 2 || colsB < 2)
            {
                result.AnalysisSuccessful = false;
                result.WarningMessage = "A matrix of at least 2x2 is required for iterative game analysis.";
                result.ReportText = BuildErrorReport(result.WarningMessage);
                return result;
            }

            // ─── Benefits of collaboration ────────────────────────────────
            double coopA = payoffsA[cooperationRowA, cooperationColB];
            double coopB = payoffsB[cooperationRowA, cooperationColB];

            // ─── Nash equilibrium solutions (penalty phase) ─────────────────
            // Independent of the current NashSolver: finds Nash equilibrium across the entire matrix
            var (nashPayA, nashPayB) = FindOneNashPayoff(payoffsA, payoffsB);

            // ─── One-time deviation gains ───────────────────────
            // A deviates: B remains constant in the cooperation column; A takes the maximum across all rows
            double deviationA = double.NegativeInfinity;
            for (int r = 0; r < rowsA; r++)
                deviationA = Math.Max(deviationA, payoffsA[r, cooperationColB]);

            // B deviates: A remains constant in the row, B takes the maximum across all columns
            double deviationB = double.NegativeInfinity;
            for (int c = 0; c < colsB; c++)
                deviationB = Math.Max(deviationB, payoffsB[cooperationRowA, c]);

            result.CooperationPayoffA = coopA;
            result.CooperationPayoffB = coopB;
            result.NashPayoffA = nashPayA;
            result.NashPayoffB = nashPayB;
            result.OneTimeDeviationPayoffA = deviationA;
            result.OneTimeDeviationPayoffB = deviationB;

            // ─── Grim Trigger % thresholds ─────────────────────────────
            // %* = (π_d - π_c) / (π_d - π_n)
            double thresholdA = ComputeThreshold(deviationA, coopA, nashPayA);
            double thresholdB = ComputeThreshold(deviationB, coopB, nashPayB);

            result.CooperationThresholdA = thresholdA;
            result.CooperationThresholdB = thresholdB;

            // ─── Is the Grim Trigger partnership sustainable? ───────────
            bool grimA = discountFactor >= thresholdA - Tolerance;
            bool grimB = discountFactor >= thresholdB - Tolerance;
            result.CooperationSustainable = grimA && grimB;

            // ─── Tit-for-Tat % threshold (2-period approach) ──────────
            // % ≥ (π_d - π_c) / (π_d - π_n + π_c - π_n)
            double tftThreshA = ComputeTitForTatThreshold(deviationA, coopA, nashPayA);
            double tftThreshB = ComputeTitForTatThreshold(deviationB, coopB, nashPayB);
            bool tftA = discountFactor >= tftThreshA - Tolerance;
            bool tftB = discountFactor >= tftThreshB - Tolerance;
            result.TitForTatStable = tftA && tftB;

            result.AnalysisSuccessful = true;
            result.ReportText = BuildReport(result, discountFactor,
                thresholdA, thresholdB, tftThreshA, tftThreshB,
                grimA, grimB, tftA, tftB);

            return result;
        }

        // ─── Calculation of the % threshold ──────────────────────────────────────────
        private static double ComputeThreshold(double deviation, double coop, double nash)
        {
            double denom = deviation - nash;
            if (Math.Abs(denom) < Tolerance) return 0.0; // No punishment—cooperation is always possible
            double num = deviation - coop;
            if (num <= 0) return 0.0; // It's not as good as working together; we work together anyway
            return Math.Min(1.0, num / denom);
        }

        // ─── Tit-for-Tat threshold ───────────────────────────────────────
        private static double ComputeTitForTatThreshold(double deviation, double coop, double nash)
        {
            double denom = (deviation - nash) + (coop - nash);
            if (Math.Abs(denom) < Tolerance) return 0.0;
            double num = deviation - coop;
            if (num <= 0) return 0.0;
            return Math.Min(1.0, num / denom);
        }

        // ─── Find the simple Nash equilibrium (from the matrix) ─────────────────────
        private static (double, double) FindOneNashPayoff(double[,] payA, double[,] payB)
        {
            int rows = payA.GetLength(0);
            int cols = payA.GetLength(1);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    // Control of A best response: Is this the maximum value for A in this column?
                    bool aBr = true;
                    for (int r2 = 0; r2 < rows; r2++)
                        if (payA[r2, c] > payA[r, c] + 1e-9) { aBr = false; break; }

                    // Control of B best response: Is the maximum value of B in this row?
                    bool bBr = true;
                    for (int c2 = 0; c2 < cols; c2++)
                        if (payB[r, c2] > payB[r, c] + 1e-9) { bBr = false; break; }

                    if (aBr && bBr)
                        return (payA[r, c], payB[r, c]);
                }
            }

            // If there is no Safe Nash, use the minimum payoffs (worst-case penalty)
            double minA = double.MaxValue, minB = double.MaxValue;
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    minA = Math.Min(minA, payA[r, c]);
                    minB = Math.Min(minB, payB[r, c]);
                }
            return (minA, minB);
        }

        private static string BuildReport(RepeatedGameResultDto r, double delta, double thA, double thB, double tftA, double tftB, bool grimOkA, bool grimOkB, bool tftOkA, bool tftOkB)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("         REPEATED GAME ANALYSIS (Folk Theorem)     ");
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine();

            sb.AppendLine("[ INPUTS ]");
            sb.AppendLine($"  Discount Factor (δ)               : {delta:F4}");
            sb.AppendLine($"  Equivalent annual discount rate   : %{(1 - delta) * 100:F1}");
            sb.AppendLine();
            sb.AppendLine("[ PAYOFF REFERENCE POINTS ]");
            sb.AppendLine($"  Cooperation payoff (A / B)        : {r.CooperationPayoffA:F2} / {r.CooperationPayoffB:F2}");
            sb.AppendLine($"  Deviation payoff   (A / B)        : {r.OneTimeDeviationPayoffA:F2} / {r.OneTimeDeviationPayoffB:F2}");
            sb.AppendLine($"  Nash (punishment) payoff (A / B)  : {r.NashPayoffA:F2} / {r.NashPayoffB:F2}");
            sb.AppendLine();
            sb.AppendLine("[ GRIM TRIGGER STRATEGY ]");
            sb.AppendLine($"  Minimum & threshold for A         : {thA:F4}  →  {(grimOkA ? "✓ Satisfied" : "✗ Not Satisfied")}");
            sb.AppendLine($"  Minimum & threshold for B         : {thB:F4}  →  {(grimOkB ? "✓ Satisfied" : "✗ Not Satisfied")}");
            sb.AppendLine($"  Is cooperation sustainable?       : {(r.CooperationSustainable ? "YES ✓" : "NO ✗")}");
            sb.AppendLine();
            sb.AppendLine("[ TIT-FOR-TAT STRATEGY ]");
            sb.AppendLine($"  TfT δ threshold for A             : {tftA:F4}  →  {(tftOkA ? "✓ Satisfied" : "✗ Not Satisfied")}");
            sb.AppendLine($"  TfT δ threshold for B             : {tftB:F4}  →  {(tftOkB ? "✓ Satisfied" : "✗ Not Satisfied")}");
            sb.AppendLine($"  Cooperation stable under TfT      : {(r.TitForTatStable ? "YES ✓" : "NO ✗")}");
            sb.AppendLine();
            sb.AppendLine("[ MARKET INTERPRETATION ]");
            sb.AppendLine(InterpretRepeated(r, delta, thA, thB));

            return sb.ToString();
        }

        private static string InterpretRepeated(RepeatedGameResultDto r, double delta, double thA, double thB)
        {
            var sb = new System.Text.StringBuilder();

            if (r.CooperationSustainable)
            {
                sb.AppendLine("  ✓ Both firms can cooperate in the long run.");
                sb.AppendLine($"  The current δ={delta:F3} value is above both thresholds.");
                sb.AppendLine("  Tacit cooperation such as price coordination,");
                sb.AppendLine("  capacity agreements, or market sharing forms");
                sb.AppendLine("  a self-sustaining equilibrium in this market.");
                if (r.TitForTatStable)
                    sb.AppendLine("  Tit-for-Tat is also stable — a forgiving strategy also works.");
            }
            else if (r.TitForTatStable)
            {
                sb.AppendLine("  ⚠ Grim Trigger is too harsh — cooperation is fragile.");
                sb.AppendLine("  However, cooperation is sustainable under Tit-for-Tat.");
                sb.AppendLine("  Firms can maintain a long-term relationship");
                sb.AppendLine("  with a 'limit punishment and forgive' approach.");
            }
            else
            {
                sb.AppendLine("  ✗ Long-term cooperation cannot be sustained in this market.");
                sb.AppendLine($"  Required minimum δ: {thA:F3} for A, {thB:F3} for B.");
                sb.AppendLine($"  The current δ={delta:F3} is below these thresholds.");
                sb.AppendLine("  Since firms do not value the future enough,");
                sb.AppendLine("  short-term deviation continues to be more attractive.");
                sb.AppendLine("  Price wars or aggressive competition are expected in the market.");
            }
            return sb.ToString();
        }

        private static string BuildErrorReport(string warning)
        {
            return "═══════════════════════════════════════════════════\n" +
                   "         REPEATED GAME ANALYSIS                    \n" +
                   "═══════════════════════════════════════════════════\n\n" +
                    $"ERROR: {warning}\n";
        }
    }
}
