using System.Globalization;
using NashGame.Shared.Dtos;
using NashGame.Shared.Enums;
using NashGame.Shared.Utilities.PdfReportGenerate;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace NashGame.FormUI.PdfReport
{
    public static class PdfReportGenerator
    {
        public static string GenerateNashReport(AnalysisResultDto result, string gameName, string outputPath = "")
        {
            outputPath = ResolveOutputPath(outputPath, $"NashReport_{gameName}");
            using var doc = CreateDocument(gameName, "Pure Nash Equilibrium Analysis");
            var (page, gfx, fonts, colors) = SetupPage(doc);
            double x = 50, y = 50, pageW = page.Width - 100;

            DrawHeader(gfx, fonts, colors, gameName, "PURE NASH EQUILIBRIUM ANALYSIS REPORT", x, ref y, pageW);

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Nash Equilibrium Points", x, ref y, pageW);
            if (result.NashEquilibria.Count == 0)
            {
                gfx.DrawString("  No Nash equilibrium was found.", fonts.Body, colors.Warn, x, y); y += 18;
            }
            else
            {
                for (int i = 0; i < result.NashEquilibria.Count; i++)
                {
                    var (er, ec) = result.NashEquilibria[i];
                    gfx.DrawString(
                        $"  [{i + 1}] {result.NashEquilibriaNames[i]}  →  " +
                        $"{result.RowStrategyNames[er]}: {result.PayoffMatrixRow[er, ec]:F2} | " +
                        $"{result.ColStrategyNames[ec]}: {result.PayoffMatrixCol[er, ec]:F2}",
                        fonts.Body, colors.Nash, x, y); y += 16;
                }
            }
            y += 8;

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Pareto Efficiency", x, ref y, pageW);
            gfx.DrawString(
                "  " + (result.IsParetoOptimal
                    ? "The Nash equilibrium is Pareto-optimal."
                    : "The Nash equilibrium is NOT Pareto optimal."),
                fonts.Body, result.IsParetoOptimal ? colors.Nash : colors.Warn, x, y); y += 18;

            if (result.ParetoOptimalOutcomes?.Count > 0)
            {
                gfx.DrawString("  Pareto-optimal outcomes:", fonts.Body, colors.Body, x, y); y += 14;
                foreach (var o in result.ParetoOptimalOutcomes)
                {
                    gfx.DrawString($"    • ({o.StrategyA}, {o.StrategyB})", fonts.Body, colors.Nash, x, y); y += 14;
                }
            }
            y += 8;

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Learning Outcomes Matrix", x, ref y, pageW);
            DrawPayoffMatrix(gfx, fonts.Mono, fonts.Small, result, x + 10, ref y, pageW);
            y += 12;

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Market Analysis and Recommendations", x, ref y, pageW);
            gfx.DrawString($"  Suggestion: {TranslateRecommendation(result.Recommendation)}", fonts.Header, colors.Title, x, y); y += 18;
            DrawWrappedText(gfx, fonts.Body, colors.Body, "  " + result.MarketInsight, x + 10, ref y, pageW - 10, 14);

            DrawFooter(gfx, fonts.Small, page);
            doc.Save(outputPath);
            return outputPath;
        }
       
        public static string GenerateDominantReport(AnalysisResultDto result, string gameName, string outputPath = "")
        {
            outputPath = ResolveOutputPath(outputPath, $"DominantRaport_{gameName}");
            using var doc = CreateDocument(gameName, "Dominant Strategy Analysis");
            var (page, gfx, fonts, colors) = SetupPage(doc);
            double x = 50, y = 50, pageW = page.Width - 100;

            DrawHeader(gfx, fonts, colors, gameName, "DOMINANT STRATEGY ANALYSIS REPORT", x, ref y, pageW);

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Dominant Strategy Outcomes", x, ref y, pageW);
            gfx.DrawString($"  Player A's dominant strategy : {result.DominantStrategyA ?? "None"}", fonts.Body, result.DominantStrategyA != null ? colors.Nash : colors.Warn, x, y); y += 16;
            gfx.DrawString($"  Player B's dominant strategy : {result.DominantStrategyB ?? "None"}", fonts.Body, result.DominantStrategyB != null ? colors.Nash : colors.Warn, x, y); y += 16;
            gfx.DrawString($"  Type of dominance               : {result.DominanceType}", fonts.Body, colors.Body, x, y); y += 16;
            y += 8;

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "IESDS — Survival Strategies", x, ref y, pageW);
            if (result.IesdsSurvivingStrategies?.Count > 0)
            {
                foreach (var kvp in result.IesdsSurvivingStrategies)
                {
                    gfx.DrawString($"  Gamer {kvp.Key}: {string.Join(", ", kvp.Value)}", fonts.Body, colors.Nash, x, y); y += 16;
                }
            }
            else
            {
                gfx.DrawString("  No IESDS data found.", fonts.Body, colors.Warn, x, y); y += 16;
            }
            y += 8;

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Dominance Raport", x, ref y, pageW);
            DrawWrappedText(gfx, fonts.Body, colors.Body, result.DominantStrategyDescription ?? "", x + 10, ref y, pageW - 10, 14);            

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Learning Outcomes Matrix", x, ref y, pageW);
            DrawPayoffMatrix(gfx, fonts.Mono, fonts.Small, result, x + 10, ref y, pageW);
            y += 12;

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Suggestion", x, ref y, pageW);
            gfx.DrawString($"  {TranslateRecommendation(result.Recommendation)}", fonts.Header, colors.Title, x, y); y += 18;

            DrawFooter(gfx, fonts.Small, page);
            doc.Save(outputPath);
            return outputPath;
        }
                
        public static string GenerateMixedReport(AnalysisResultDto result, string gameName, string outputPath = "")
        {
            outputPath = ResolveOutputPath(outputPath, $"MixedRaport_{gameName}");
            using var doc = CreateDocument(gameName, "Mixed Strategy Analysis");
            var (page, gfx, fonts, colors) = SetupPage(doc);
            double x = 50, y = 50, pageW = page.Width - 100;

            DrawHeader(gfx, fonts, colors, gameName, "MIXED STRATEGY EQUILIBRIUM ANALYSIS REPORT", x, ref y, pageW);

            var mixed = result.MixedStrategyResult;
            if (mixed != null)
            {
                DrawSectionHeader(gfx, fonts.Header, colors.Header, "Mixed Strategy Equilibrium", x, ref y, pageW);

                if (mixed.EquilibriumFound)
                {
                    gfx.DrawString($"  Player A — {mixed.PlayerAStrategy1Name} probability of playing : %{mixed.PlayerAProbability * 100:F1}", fonts.Body, colors.Nash, x, y); y += 16;
                    gfx.DrawString($"  Player A — {mixed.PlayerAStrategy2Name} probability of playing : %{(1 - mixed.PlayerAProbability) * 100:F1}", fonts.Body, colors.Nash, x, y); y += 16;
                    gfx.DrawString($"  Player B — {mixed.PlayerBStrategy1Name} probability of playing : %{mixed.PlayerBProbability * 100:F1}", fonts.Body, colors.Nash, x, y); y += 16;
                    gfx.DrawString($"  Player B — {mixed.PlayerBStrategy2Name} probability of playing : %{(1 - mixed.PlayerBProbability) * 100:F1}", fonts.Body, colors.Nash, x, y); y += 16;
                    y += 8;
                    gfx.DrawString($"  Expected learning outcome A : {mixed.ExpectedPayoffA:F4}", fonts.Body, colors.Body, x, y); y += 16;
                    gfx.DrawString($"  Expected learning outcome B : {mixed.ExpectedPayoffB:F4}", fonts.Body, colors.Body, x, y); y += 16;
                }
                else
                {
                    gfx.DrawString("  A mixed strategy equilibrium is not available for this game.", fonts.Body, colors.Warn, x, y); y += 16;
                }

                if (!string.IsNullOrEmpty(mixed.WarningMessage))
                {
                    y += 4;
                    gfx.DrawString($"  ⚠ {mixed.WarningMessage}", fonts.Body, colors.Warn, x, y); y += 16;
                }

                y += 8;
                DrawSectionHeader(gfx, fonts.Header, colors.Header, "No data was found for the mixed strategy analysis", x, ref y, pageW);
                DrawWrappedText(gfx, fonts.Body, colors.Body, mixed.ReportText ?? "", x + 10, ref y, pageW - 10, 14);
            }
            else
            {
                gfx.DrawString("  No data was found for the mixed strategy analysis.", fonts.Body, colors.Warn, x, y); y += 16;
            }

            y += 8;
            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Pareto Efficiency", x, ref y, pageW);
            gfx.DrawString(
                "  " + (result.IsParetoOptimal ? "The Nash equilibrium is Pareto optimal." : "The Nash equilibrium is NOT Pareto optimal."),
                fonts.Body, result.IsParetoOptimal ? colors.Nash : colors.Warn, x, y); y += 18;

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Suggestion", x, ref y, pageW);
            gfx.DrawString($"  {TranslateRecommendation(result.Recommendation)}", fonts.Header, colors.Title, x, y); y += 18;

            DrawFooter(gfx, fonts.Small, page);
            doc.Save(outputPath);
            return outputPath;
        }
      
        public static string GenerateParetoReport(AnalysisResultDto result, string gameName, string outputPath = "")
        {
            outputPath = ResolveOutputPath(outputPath, $"ParetoRaport_{gameName}");
            using var doc = CreateDocument(gameName, "Pareto & Social Welfare Analysis");
            var (page, gfx, fonts, colors) = SetupPage(doc);
            double x = 50, y = 50, pageW = page.Width - 100;

            DrawHeader(gfx, fonts, colors, gameName, "PARETO & SOCIAL WELFARE ANALYSIS REPORT", x, ref y, pageW);

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Pareto-Optimal Outcomes", x, ref y, pageW);
            if (result.ParetoOptimalOutcomes?.Count > 0)
            {
                foreach (var o in result.ParetoOptimalOutcomes)
                {
                    gfx.DrawString($"  • ({o.StrategyA}, {o.StrategyB})", fonts.Body, colors.Nash, x, y); y += 16;
                }
            }
            else
            {
                gfx.DrawString("  No Pareto-optimal solution was found.", fonts.Body, colors.Warn, x, y); y += 16;
            }
            y += 8;

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Social Welfare Report", x, ref y, pageW);
            gfx.DrawString($"  Nash-Pareto : {(result.IsNashPareto ? "Yes ✓" : "No ✗")}", fonts.Body, result.IsNashPareto ? colors.Nash : colors.Warn, x, y); y += 16;
            gfx.DrawString($"  Max Welfare : ({result.MaxWelfareOutcome.StrategyA}, {result.MaxWelfareOutcome.StrategyB})  →  {result.MaxWelfareValue:F2}", fonts.Body, colors.Body, x, y); y += 16;
            gfx.DrawString($"  Suggestion       : {TranslateRecommendation(result.Recommendation)}", fonts.Body, colors.Title, x, y); y += 16;
            y += 8;

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Detailed Pareto Report", x, ref y, pageW);
            DrawWrappedText(gfx, fonts.Body, colors.Body, result.ParetoReportText ?? "", x + 10, ref y, pageW - 10, 14);

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Learning Outcomes Matrix", x, ref y, pageW);
            DrawPayoffMatrix(gfx, fonts.Mono, fonts.Small, result, x + 10, ref y, pageW);

            DrawFooter(gfx, fonts.Small, page);
            doc.Save(outputPath);
            return outputPath;
        }
       
        public static string GenerateRepeatedReport(AnalysisResultDto result, string gameName, string outputPath = "")
        {
            outputPath = ResolveOutputPath(outputPath, $"RecurringReport_{gameName}");
            using var doc = CreateDocument(gameName, "Recurring Game Analysis");
            var (page, gfx, fonts, colors) = SetupPage(doc);
            double x = 50, y = 50, pageW = page.Width - 100;

            DrawHeader(gfx, fonts, colors, gameName, "REPEATED GAME ANALYSIS REPORT", x, ref y, pageW);

            var repeated = result.RepeatedGameResult;
            if (repeated != null)
            {
                DrawSectionHeader(gfx, fonts.Header, colors.Header, "Folk Theorem — Cooperation Analysis", x, ref y, pageW);
                gfx.DrawString($"  Discount Factor (δ)       : {repeated.DiscountFactor:F4}", fonts.Body, colors.Body, x, y); y += 16;
                gfx.DrawString($"  Collaboration is Sustainable  : {(repeated.CooperationSustainable ? "Yes ✓" : "No ✗")}", fonts.Body, repeated.CooperationSustainable ? colors.Nash : colors.Warn, x, y); y += 16;
                gfx.DrawString($"  Threshold δ (A)                : {repeated.CooperationThresholdA:F4}", fonts.Body, colors.Body, x, y); y += 16;
                gfx.DrawString($"  Threshold δ (B)                : {repeated.CooperationThresholdB:F4}", fonts.Body, colors.Body, x, y); y += 16;
                gfx.DrawString($"  Tit-for-Tat Stabil        : {(repeated.TitForTatStable ? "Yes ✓" : "No ✗")}", fonts.Body, repeated.TitForTatStable ? colors.Nash : colors.Warn, x, y); y += 16;
                y += 8;

                DrawSectionHeader(gfx, fonts.Header, colors.Header, "Payoff Comparison", x, ref y, pageW);
                gfx.DrawString($"  Benefits of collaboration A : {repeated.CooperationPayoffA:F4}", fonts.Body, colors.Body, x, y); y += 16;
                gfx.DrawString($"  Benefits of collaboration B : {repeated.CooperationPayoffB:F4}", fonts.Body, colors.Body, x, y); y += 16;
                gfx.DrawString($"  Nash Equilibrium A      : {repeated.NashPayoffA:F4}", fonts.Body, colors.Body, x, y); y += 16;
                gfx.DrawString($"  Nash Equilibrium B      : {repeated.NashPayoffB:F4}", fonts.Body, colors.Body, x, y); y += 16;
                gfx.DrawString($"  Sapma Equilibrium A     : {repeated.OneTimeDeviationPayoffA:F4}", fonts.Body, colors.Body, x, y); y += 16;
                gfx.DrawString($"  Sapma Equilibrium B     : {repeated.OneTimeDeviationPayoffB:F4}", fonts.Body, colors.Body, x, y); y += 16;
                y += 8;

                DrawSectionHeader(gfx, fonts.Header, colors.Header, "Detailed Recurring Game Report", x, ref y, pageW);
                DrawWrappedText(gfx, fonts.Body, colors.Body, repeated.ReportText ?? "", x + 10, ref y, pageW - 10, 14);
            }
            else
            {
                gfx.DrawString("  No recurring game analysis data was found.", fonts.Body, colors.Warn, x, y); y += 16;
            }

            DrawFooter(gfx, fonts.Small, page);
            doc.Save(outputPath);
            return outputPath;
        }

        public static string GenerateFullReport(AnalysisResultDto result, string gameName, string outputPath = "")
        {
            outputPath = ResolveOutputPath(outputPath, $"FullRaport_{gameName}");
            using var doc = CreateDocument(gameName, "Full Analysis Report");
            var (page, gfx, fonts, colors) = SetupPage(doc);
            double x = 50, y = 50, pageW = page.Width - 100;

            DrawHeader(gfx, fonts, colors, gameName, "COMPREHENSIVE ANALYSIS REPORT", x, ref y, pageW);

            DrawSectionHeader(gfx, fonts.Header, colors.Header, "Full Report", x, ref y, pageW);
            gfx.DrawString($"  {result.OverallRecommendation ?? TranslateRecommendation(result.Recommendation)}", fonts.Header, colors.Title, x, y); y += 20;

            foreach (var line in (result.FullReport ?? "").Split('\n'))
            {
                if (y > page.Height - 60)
                {
                    DrawFooter(gfx, fonts.Small, page);
                    page = doc.AddPage();
                    page.Size = PdfSharp.PageSize.A4;
                    gfx = XGraphics.FromPdfPage(page);
                    y = 50;
                }
                gfx.DrawString(line.TrimEnd('\r'), fonts.Body, colors.Body, x + 10, y);
                y += 14;
            }

            DrawFooter(gfx, fonts.Small, page);
            doc.Save(outputPath);
            return outputPath;
        }

        public static string GenerateReport(AnalysisResultDto result, string gameName, string outputPath = "")
        {
            return GenerateNashReport(result, gameName, outputPath);
        }

        private static string ResolveOutputPath(string outputPath, string prefix)
        {
            if (string.IsNullOrEmpty(outputPath))
                outputPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"{prefix}_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
            return outputPath;
        }

        private static PdfDocument CreateDocument(string gameName, string subject)
        {
            var doc = new PdfDocument();
            doc.Info.Title = $"Nash Analysis Report - {gameName}";
            doc.Info.Subject = subject;
            doc.Info.Author = "Nash Analyzer";
            return doc;
        }

        private static (PdfPage page, XGraphics gfx, FontSet fonts, ColorSet colors) SetupPage(PdfDocument doc)
        {
            var page = doc.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            var gfx = XGraphics.FromPdfPage(page);

            var fonts = new FontSet
            {
                Title = new XFont("Arial", 16, XFontStyleEx.Bold),
                Header = new XFont("Arial", 12, XFontStyleEx.Bold),
                Body = new XFont("Arial", 10, XFontStyleEx.Regular),
                Small = new XFont("Arial", 8, XFontStyleEx.Regular),
                Mono = new XFont("Courier New", 9, XFontStyleEx.Regular)
            };

            var colors = new ColorSet
            {
                Title = XBrushes.DarkSlateBlue,
                Header = XBrushes.DarkCyan,
                Body = XBrushes.Black,
                Nash = XBrushes.DarkGreen,
                Warn = XBrushes.DarkOrange,
                Bg = new XSolidBrush(XColor.FromArgb(240, 240, 255))
            };

            return (page, gfx, fonts, colors);
        }

        private static void DrawHeader(XGraphics gfx, FontSet fonts, ColorSet colors,
            string gameName, string title, double x, ref double y, double pageW)
        {
            gfx.DrawRectangle(colors.Bg, x - 10, y - 10, pageW + 20, 60);
            gfx.DrawString(title, fonts.Title, colors.Title,
                new XRect(x, y, pageW, 25), XStringFormats.Center);
            y += 25;
            gfx.DrawString($"Game: {gameName}  |  Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}",
                fonts.Small, XBrushes.Gray,
                new XRect(x, y, pageW, 15), XStringFormats.Center);
            y += 30;
            gfx.DrawLine(XPens.DarkSlateBlue, x, y, x + pageW, y);
            y += 12;
        }

        private static void DrawFooter(XGraphics gfx, XFont fontSmall, PdfPage page)
        {
            double x = 50, pageW = page.Width - 100;
            double y = page.Height - 40;
            gfx.DrawLine(XPens.LightGray, x, y, x + pageW, y);
            y += 8;
            gfx.DrawString("Nash Analyzer — Game Theory Market Analysis Tool",
                fontSmall, XBrushes.Gray,
                new XRect(x, y, pageW, 15), XStringFormats.Center);
        }

        private static void DrawSectionHeader(XGraphics gfx, XFont font, XBrush color,
            string text, double x, ref double y, double width)
        {
            gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(230, 245, 255)), x - 5, y - 2, width + 5, 18);
            gfx.DrawString(text, font, color, x, y + 12);
            y += 22;
        }

        private static void DrawWrappedText(XGraphics gfx, XFont font, XBrush brush,
            string text, double x, ref double y, double maxWidth, double lineHeight)
        {
            foreach (var rawLine in text.Split('\n'))
            {
                var words = rawLine.Split(' ');
                var currentLine = "";
                foreach (var word in words)
                {
                    var test = currentLine.Length == 0 ? word : currentLine + " " + word;
                    if (gfx.MeasureString(test, font).Width > maxWidth && currentLine.Length > 0)
                    {
                        gfx.DrawString(currentLine, font, brush, x, y);
                        y += lineHeight;
                        currentLine = word;
                    }
                    else currentLine = test;
                }
                if (currentLine.Length > 0) { gfx.DrawString(currentLine, font, brush, x, y); y += lineHeight; }
            }
        }

        private static void DrawPayoffMatrix(XGraphics gfx, XFont fontMono, XFont fontSmall,
            AnalysisResultDto result, double x, ref double y, double maxWidth)
        {
            double colW = Math.Min(80, (maxWidth - 120) / result.ColStrategyNames.Length);
            double rowH = 16;

            for (int c = 0; c < result.ColStrategyNames.Length; c++)
                gfx.DrawString(TruncateStr(result.ColStrategyNames[c], 10),
                    fontSmall, XBrushes.DarkBlue, x + 120 + c * colW, y);
            y += rowH;

            for (int r = 0; r < result.RowStrategyNames.Length; r++)
            {
                gfx.DrawString(TruncateStr(result.RowStrategyNames[r], 15), fontSmall, XBrushes.DarkRed, x, y);
                for (int c = 0; c < result.ColStrategyNames.Length; c++)
                {
                    string cell = $"({result.PayoffMatrixRow[r, c].ToString("F1", CultureInfo.InvariantCulture)}," +
                                  $"{result.PayoffMatrixCol[r, c].ToString("F1", CultureInfo.InvariantCulture)})";
                    bool isNash = result.NashEquilibria.Contains((r, c));
                    if (isNash)
                        gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(200, 255, 200)),
                            x + 115 + c * colW, y - 11, colW - 2, 14);
                    gfx.DrawString(cell, fontMono,
                        isNash ? XBrushes.DarkGreen : XBrushes.Black,
                        x + 120 + c * colW, y);
                }
                y += rowH;
            }
        }

        private static string TruncateStr(string s, int max) =>
            s.Length <= max ? s : s[..max] + "..";

        private static string TranslateRecommendation(StrategyRecommendation rec) => rec switch
        {
            StrategyRecommendation.Cooperate => "Collaborate",
            StrategyRecommendation.Compete => "Compete (The Prisoner's Dilemma)",
            StrategyRecommendation.Mixed => "Hybrid Strategy",
            StrategyRecommendation.Dominant => "Follow the Dominant Strategy",
            _ => "Undefinite"
        };
    }
}
