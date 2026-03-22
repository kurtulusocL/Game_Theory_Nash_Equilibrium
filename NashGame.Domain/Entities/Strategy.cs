using NashGame.Domain.EntityBase;

namespace NashGame.Domain.Entities
{
    public class Strategy : BaseEntity
    {       
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int OrderIndex { get; set; }

        public int PlayerId { get; set; }
        public virtual Player Player { get; set; } = null!;

        public virtual List<Payoff> Payoffs { get; set; } = new();
    }
}
