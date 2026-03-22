using System.Text;
using NashGame.Domain.Entities;
using NashGame.Shared.Dtos;
using NashGame.Shared.Enums;

namespace NashGame.Business.Constants.Nash
{
    public class NashSolver
    {
        private readonly decimal[,] _rowPayoff;
        private readonly decimal[,] _colPayoff;
        private readonly int _rowCount;
        private readonly int _colCount;
        private readonly string[] _rowStrategyNames;
        private readonly string[] _colStrategyNames;
        private readonly string _rowPlayerName;
        private readonly string _colPlayerName;

        public NashSolver(decimal[,] rowPayoff, decimal[,] colPayoff, string[] rowStrategyNames, string[] colStrategyNames, string rowPlayerName = "Gamer 1",
            string colPlayerName = "Gamer 2")
        {
            _rowPayoff = rowPayoff;
            _colPayoff = colPayoff;
            _rowCount = rowPayoff.GetLength(0);
            _colCount = rowPayoff.GetLength(1);
            _rowStrategyNames = rowStrategyNames;
            _colStrategyNames = colStrategyNames;
            _rowPlayerName = rowPlayerName;
            _colPlayerName = colPlayerName;
        }

        public AnalysisResultDto Analyze()
        {
            var result = new AnalysisResultDto
            {
                PayoffMatrixRow = _rowPayoff,
                PayoffMatrixCol = _colPayoff,
                RowStrategyNames = _rowStrategyNames,
                ColStrategyNames = _colStrategyNames
            };

            result.NashEquilibria = FindPureNashEquilibria();
            result.NashEquilibriaNames = result.NashEquilibria
                .Select(ne => $"({_rowStrategyNames[ne.RowIdx]}, {_colStrategyNames[ne.ColIdx]})")
                .ToList();

            var (hasDominant, dominantDesc) = FindDominantStrategies();
            result.HasDominantStrategy = hasDominant;
            result.DominantStrategyDescription = dominantDesc;

            for (int r = 0; r < _rowCount; r++)
            {
                if (IsStrictlyDominantRow(r))
                {
                    result.DominantStrategyA = _rowStrategyNames[r];
                    result.DominanceType = "Strict";
                    break;
                }
                else if (IsWeaklyDominantRow(r))
                {
                    result.DominantStrategyA = _rowStrategyNames[r];
                    result.DominanceType = "Weak";
                    break;
                }
            }

            for (int c = 0; c < _colCount; c++)
            {
                if (IsStrictlyDominantCol(c))
                {
                    result.DominantStrategyB = _colStrategyNames[c];
                    if (result.DominanceType != "Weak") result.DominanceType = "Strict";
                    break;
                }
                else if (IsWeaklyDominantCol(c))
                {
                    result.DominantStrategyB = _colStrategyNames[c];
                    result.DominanceType = "Weak";
                    break;
                }
            }

            if (result.DominantStrategyA is null && result.DominantStrategyB is null)
                result.DominanceType = "None";

            result.IesdsSurvivingStrategies = new Dictionary<string, List<string>>
            {
                ["A"] = GetSurvivingStrategiesRow(),
                ["B"] = GetSurvivingStrategiesCol()
            };

            result.IsParetoOptimal = CheckParetoOptimality(result.NashEquilibria);
            result.Recommendation = DetermineRecommendation(result);
            result.MarketInsight = GenerateMarketInsight(result);
            result.FullReport = GenerateReport(result);

            return result;
        }

        private List<string> GetSurvivingStrategiesRow()
        {
            var surviving = new List<string>();

            for (int r = 0; r < _rowCount; r++)
            {
                bool isDominated = false;

                for (int other = 0; other < _rowCount; other++)
                {
                    if (other == r) continue;

                    bool otherDominatesR = true;
                    for (int c = 0; c < _colCount; c++)
                    {
                        if (_rowPayoff[other, c] <= _rowPayoff[r, c])
                        {
                            otherDominatesR = false;
                            break;
                        }
                    }

                    if (otherDominatesR) { isDominated = true; break; }
                }

                if (!isDominated)
                    surviving.Add(_rowStrategyNames[r]);
            }

            return surviving.Count > 0 ? surviving : _rowStrategyNames.ToList();
        }

        private List<string> GetSurvivingStrategiesCol()
        {
            var surviving = new List<string>();

            for (int c = 0; c < _colCount; c++)
            {
                bool isDominated = false;

                for (int other = 0; other < _colCount; other++)
                {
                    if (other == c) continue;

                    bool otherDominatesC = true;
                    for (int r = 0; r < _rowCount; r++)
                    {
                        if (_colPayoff[r, other] <= _colPayoff[r, c])
                        {
                            otherDominatesC = false;
                            break;
                        }
                    }

                    if (otherDominatesC) { isDominated = true; break; }
                }

                if (!isDominated)
                    surviving.Add(_colStrategyNames[c]);
            }

            return surviving.Count > 0 ? surviving : _colStrategyNames.ToList();
        }

        private List<(int RowIdx, int ColIdx)> FindPureNashEquilibria()
        {
            var equilibria = new List<(int, int)>();
            for (int r = 0; r < _rowCount; r++)
            {
                for (int c = 0; c < _colCount; c++)
                {
                    if (IsBestResponseForRow(r, c) && IsBestResponseForCol(r, c))
                        equilibria.Add((r, c));
                }
            }
            return equilibria;
        }

        private bool IsBestResponseForRow(int r, int c)
        {
            decimal val = _rowPayoff[r, c];
            for (int i = 0; i < _rowCount; i++)
                if (_rowPayoff[i, c] > val) return false;
            return true;
        }

        private bool IsBestResponseForCol(int r, int c)
        {
            decimal val = _colPayoff[r, c];
            for (int j = 0; j < _colCount; j++)
                if (_colPayoff[r, j] > val) return false;
            return true;
        }

        private (bool hasDominant, string description) FindDominantStrategies()
        {
            var sb = new StringBuilder();
            bool found = false;

            for (int r = 0; r < _rowCount; r++)
            {
                if (IsStrictlyDominantRow(r))
                {
                    sb.AppendLine($"Dominant strategy for {_rowPlayerName}: \"{_rowStrategyNames[r]}\"");
                    sb.AppendLine($"  → Regardless of the opponent's choice, this strategy always yields a higher payoff.");
                    found = true;
                }
                else if (IsWeaklyDominantRow(r))
                {
                    sb.AppendLine($"Weakly dominant strategy for {_rowPlayerName}: \"{_rowStrategyNames[r]}\"");
                    sb.AppendLine($"  → Yields at least as much as the opponent, and more in some cases.");
                    found = true;
                }
            }

            for (int c = 0; c < _colCount; c++)
            {
                if (IsStrictlyDominantCol(c))
                {
                    sb.AppendLine($"Dominant strategy for {_colPlayerName}: \"{_colStrategyNames[c]}\"");
                    sb.AppendLine($"  → Regardless of the opponent's choice, this strategy always yields a higher payoff.");
                    found = true;
                }
                else if (IsWeaklyDominantCol(c))
                {
                    sb.AppendLine($"Weakly dominant strategy for {_colPlayerName}: \"{_colStrategyNames[c]}\"");
                    found = true;
                }
            }
            AppendDominatedStrategies(sb);
            if (!found) sb.AppendLine("No strictly dominant strategy found for any player.");

            return (found, sb.ToString());
        }

        private bool IsStrictlyDominantRow(int r)
        {
            for (int other = 0; other < _rowCount; other++)
            {
                if (other == r) continue;
                for (int c = 0; c < _colCount; c++)
                    if (_rowPayoff[r, c] <= _rowPayoff[other, c]) return false;
            }
            return _rowCount > 1;
        }

        private bool IsWeaklyDominantRow(int r)
        {
            bool strictlySomeCol = false;
            for (int other = 0; other < _rowCount; other++)
            {
                if (other == r) continue;
                for (int c = 0; c < _colCount; c++)
                {
                    if (_rowPayoff[r, c] < _rowPayoff[other, c]) return false;
                    if (_rowPayoff[r, c] > _rowPayoff[other, c]) strictlySomeCol = true;
                }
            }
            return strictlySomeCol && _rowCount > 1;
        }

        private bool IsStrictlyDominantCol(int c)
        {
            for (int other = 0; other < _colCount; other++)
            {
                if (other == c) continue;
                for (int r = 0; r < _rowCount; r++)
                    if (_colPayoff[r, c] <= _colPayoff[r, other]) return false;
            }
            return _colCount > 1;
        }

        private bool IsWeaklyDominantCol(int c)
        {
            bool strictlySomeRow = false;
            for (int other = 0; other < _colCount; other++)
            {
                if (other == c) continue;
                for (int r = 0; r < _rowCount; r++)
                {
                    if (_colPayoff[r, c] < _colPayoff[r, other]) return false;
                    if (_colPayoff[r, c] > _colPayoff[r, other]) strictlySomeRow = true;
                }
            }
            return strictlySomeRow && _colCount > 1;
        }

        private void AppendDominatedStrategies(StringBuilder sb)
        {
            var dominated = new List<string>();
            for (int r = 0; r < _rowCount; r++)
                if (IsStrictlyDominatedRow(r))
                    dominated.Add($"{_rowPlayerName}: \"{_rowStrategyNames[r]}\" overruled (never selected)");
            for (int c = 0; c < _colCount; c++)
                if (IsStrictlyDominatedCol(c))
                    dominated.Add($"{_colPlayerName}: \"{_colStrategyNames[c]}\" overruled (never selected)");

            if (dominated.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Dominant strategies:");
                foreach (var d in dominated) sb.AppendLine($"  • {d}");
            }
        }

        private bool IsStrictlyDominatedRow(int r)
        {
            for (int other = 0; other < _rowCount; other++)
            {
                if (other == r) continue;
                bool dominated = true;
                for (int c = 0; c < _colCount; c++)
                    if (_rowPayoff[r, c] >= _rowPayoff[other, c]) { dominated = false; break; }
                if (dominated) return true;
            }
            return false;
        }

        private bool IsStrictlyDominatedCol(int c)
        {
            for (int other = 0; other < _colCount; other++)
            {
                if (other == c) continue;
                bool dominated = true;
                for (int r = 0; r < _rowCount; r++)
                    if (_colPayoff[r, c] >= _colPayoff[r, other]) { dominated = false; break; }
                if (dominated) return true;
            }
            return false;
        }

        private bool CheckParetoOptimality(List<(int RowIdx, int ColIdx)> equilibria)
        {
            if (equilibria.Count == 0) return false;

            foreach (var (er, ec) in equilibria)
            {
                decimal nashRowVal = _rowPayoff[er, ec];
                decimal nashColVal = _colPayoff[er, ec];

                bool dominated = false;
                for (int r = 0; r < _rowCount && !dominated; r++)
                    for (int c = 0; c < _colCount && !dominated; c++)
                    {
                        if (r == er && c == ec) continue;
                        if (_rowPayoff[r, c] >= nashRowVal && _colPayoff[r, c] >= nashColVal &&
                            (_rowPayoff[r, c] > nashRowVal || _colPayoff[r, c] > nashColVal))
                            dominated = true;
                    }
                if (!dominated) return true;
            }
            return false;
        }

        private StrategyRecommendation DetermineRecommendation(AnalysisResultDto r)
        {
            if (r.HasDominantStrategy) return StrategyRecommendation.Dominant;
            if (r.NashEquilibria.Count == 0) return StrategyRecommendation.Mixed;

            var (er, ec) = r.NashEquilibria[0];
            decimal nashTotal = _rowPayoff[er, ec] + _colPayoff[er, ec];

            decimal maxTotal = decimal.MinValue;
            for (int i = 0; i < _rowCount; i++)
                for (int j = 0; j < _colCount; j++)
                    maxTotal = Math.Max(maxTotal, _rowPayoff[i, j] + _colPayoff[i, j]);

            if (nashTotal >= maxTotal * 0.9m) return StrategyRecommendation.Cooperate;
            if (nashTotal < maxTotal * 0.8m) return StrategyRecommendation.Compete;

            return StrategyRecommendation.Mixed;
        }

        private string GenerateMarketInsight(AnalysisResultDto r)
        {
            return r.Recommendation switch
            {
                StrategyRecommendation.Dominant =>
                    "A clearly dominant strategy exists in the market. This strategy yields the best outcome regardless of the opponent's behavior. " +
                    "A rational player will choose this strategy.",
                StrategyRecommendation.Cooperate =>
                    "The Nash equilibrium is also the social optimum. Cooperation is beneficial for both parties. " +
                    "In a repeated market, this equilibrium remains stable.",
                StrategyRecommendation.Compete =>
                    "A prisoner's dilemma structure was observed: individual rationality undermines the collective optimum. " +
                    "Although both parties are forced to compete, cooperation would yield higher joint payoffs. " +
                    "Regulation or communication mechanisms may resolve this dilemma.",
                StrategyRecommendation.Mixed =>
                    "No pure Nash equilibrium exists, or there are multiple equilibria. Mixed strategies (probabilistic choices) " +
                    "or coordination mechanisms may be required. The market is unstable.",
                _ => "Analysis completed. Please review the results in detail."
            };
        }

        private string GenerateReport(AnalysisResultDto r)
        {
            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("       GAME THEORY MARKET ANALYSIS REPORT");
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine($"Analysis Date: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Players: {_rowPlayerName} (Row) vs {_colPlayerName} (Column)");
            sb.AppendLine();
            sb.AppendLine("── PAYOFF MATRIX ────────────────────────────────");
            sb.AppendLine("Format: (Row Player, Column Player)");
            sb.AppendLine();

            sb.Append($"{"",20}");
            foreach (var cs in _colStrategyNames) sb.Append($"{cs,16}");
            sb.AppendLine();
            sb.AppendLine(new string('-', 20 + _colCount * 16));

            for (int row = 0; row < _rowCount; row++)
            {
                sb.Append($"{_rowStrategyNames[row],-20}");
                for (int col = 0; col < _colCount; col++)
                    sb.Append($"({_rowPayoff[row, col]:F1},{_colPayoff[row, col]:F1})".PadLeft(16));
                sb.AppendLine();
            }

            sb.AppendLine();
            sb.AppendLine("── PURE NASH EQUILIBRIUM ────────────────────────");
            if (r.NashEquilibria.Count == 0)
            {
                sb.AppendLine("No pure Nash equilibrium found.");
                sb.AppendLine("→ A mixed strategy equilibrium exists (not calculated).");
            }
            else
            {
                sb.AppendLine($"{r.NashEquilibria.Count} A Nash equilibrium point(s) was found:");
                for (int i = 0; i < r.NashEquilibria.Count; i++)
                {
                    var (er, ec) = r.NashEquilibria[i];
                    sb.AppendLine($"  [{i + 1}] {r.NashEquilibriaNames[i]}");
                    sb.AppendLine($"       Gains → {_rowPlayerName}: {_rowPayoff[er, ec]:F2} | {_colPlayerName}: {_colPayoff[er, ec]:F2}");
                }
            }

            sb.AppendLine();
            sb.AppendLine("── DOMINANT STRATEGY ANALYSIS ───────────────────");
            sb.AppendLine(r.DominantStrategyDescription);

            sb.AppendLine();
            sb.AppendLine("── PARETO EFFICIENCY ────────────────────────────");
            if (r.IsParetoOptimal)
                sb.AppendLine("Nash equilibrium is Pareto optimal. Social welfare is maximized.");
            else
                sb.AppendLine("Nash equilibrium is NOT Pareto optimal. A better outcome is theoretically possible.");
            sb.AppendLine();
            sb.AppendLine("── MARKET INTERPRETATION AND RECOMMENDATION ─────");
            sb.AppendLine($"Recommendation Category: {TranslateRecommendation(r.Recommendation)}");
            sb.AppendLine();
            sb.AppendLine(r.MarketInsight);
            sb.AppendLine();
            sb.AppendLine("─────────────────────────────────────────────────");
            sb.AppendLine("Nash Analyzer | Game Theory Market Analysis Tool");

            return sb.ToString();
        }

        private static string TranslateRecommendation(StrategyRecommendation rec) => rec switch
        {
            StrategyRecommendation.Cooperate => "Cooperate",
            StrategyRecommendation.Compete => "Compete (Prisoner's Dilemma)",
            StrategyRecommendation.Mixed => "Mixed Strategy",
            StrategyRecommendation.Dominant => "Follow Dominant Strategy",
            StrategyRecommendation.NoEquilibrium => "No Equilibrium",
            _ => "Undefined"
        };

        public static (decimal[,] rowMatrix, decimal[,] colMatrix) BuildMatrices(List<Payoff> payoffs, List<Strategy> rowStrategies, List<Strategy> colStrategies)
        {
            int r = rowStrategies.Count;
            int c = colStrategies.Count;
            var rowM = new decimal[r, c];
            var colM = new decimal[r, c];

            for (int ri = 0; ri < r; ri++)
            {
                for (int ci = 0; ci < c; ci++)
                {
                    var p = payoffs.FirstOrDefault(x =>
                        x.RowStrategyId == rowStrategies[ri].Id &&
                        x.ColStrategyId == colStrategies[ci].Id);

                    rowM[ri, ci] = p?.RowPlayerValue ?? 0;
                    colM[ri, ci] = p?.ColPlayerValue ?? 0;
                }
            }
            return (rowM, colM);
        }
    }
}
