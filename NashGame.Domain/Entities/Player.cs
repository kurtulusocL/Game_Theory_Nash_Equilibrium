using NashGame.Domain.EntityBase;

namespace NashGame.Domain.Entities
{
    public class Player : BaseEntity
    {       
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int OrderIndex { get; set; }

        public int GameId { get; set; }

        public virtual Game Game { get; set; } = null!;
        public virtual List<Strategy> Strategies { get; set; } = new();
    }
}
