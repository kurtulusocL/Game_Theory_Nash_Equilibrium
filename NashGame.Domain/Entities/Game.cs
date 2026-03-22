using NashGame.Domain.EntityBase;
using NashGame.Shared.Enums;

namespace NashGame.Domain.Entities
{
    public class Game : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public GameType GameType { get; set; }
        public int RepeatCount { get; set; } = 1;

        public List<Player> Players { get; set; } = new();
        public List<GameResult> Results { get; set; } = new();
    }
}
