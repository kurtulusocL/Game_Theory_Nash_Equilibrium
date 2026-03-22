using NashGame.Shared.Enums;

namespace NashGame.Shared.Dtos
{
    public class AnalysisResultDto
    {
        public List<(int RowIdx, int ColIdx)> NashEquilibria { get; set; } = new();
        public List<string> NashEquilibriaNames { get; set; } = new();
        public bool HasDominantStrategy { get; set; }
        public string DominantStrategyDescription { get; set; } = string.Empty;
        public bool IsParetoOptimal { get; set; }
        public StrategyRecommendation Recommendation { get; set; }
        public string MarketInsight { get; set; } = string.Empty;
        public string FullReport { get; set; } = string.Empty;
        public decimal[,] PayoffMatrixRow { get; set; } = new decimal[0, 0];
        public decimal[,] PayoffMatrixCol { get; set; } = new decimal[0, 0];
        public string[] RowStrategyNames { get; set; } = Array.Empty<string>();
        public string[] ColStrategyNames { get; set; } = Array.Empty<string>();
        public string? DominantStrategyA { get; set; }
        public string? DominantStrategyB { get; set; }
        public string DominanceType { get; set; } = "None";
        public Dictionary<string, List<string>> IesdsSurvivingStrategies { get; set; } = new();
        public string DominanceReportText { get; set; } = string.Empty;
        public MixedStrategyResultDto? MixedStrategyResult { get; set; }
        public List<(string StrategyA, string StrategyB)> ParetoOptimalOutcomes { get; set; } = new();
        public bool IsNashPareto { get; set; }
        public (string StrategyA, string StrategyB) MaxWelfareOutcome { get; set; }
        public double MaxWelfareValue { get; set; }
        public string ParetoReportText { get; set; } = string.Empty;
        public RepeatedGameResultDto? RepeatedGameResult { get; set; }
        public string OverallRecommendation { get; set; } = string.Empty;


        public string PlayerAName { get; set; } = string.Empty;
        public string PlayerBName { get; set; } = string.Empty;
        public string GameDescription { get; set; } = string.Empty;
    }
}
