using NashGame.Domain.EntityBase;
using NashGame.Shared.Enums;

namespace NashGame.Domain.Entities
{
    public class GameResult : BaseEntity
    {

        public string ReportText { get; set; } = string.Empty;
        public string NashEquilibriaJson { get; set; } = "[]";
        public bool HasDominantStrategy { get; set; }
        public string? DominantStrategyDescription { get; set; }
        public bool IsParetoOptimal { get; set; }
        public DateTime AnalyzedAt { get; set; } = DateTime.Now;

        public int GameId { get; set; }

        public virtual Game Game { get; set; } = null!;
        public StrategyRecommendation Recommendation { get; set; }
    }
}
