using NashGame.Domain.EntityBase;

namespace NashGame.Domain.Entities
{
    public class Payoff:BaseEntity
    {
        public decimal RowPlayerValue { get; set; }
        public decimal ColPlayerValue { get; set; }

        public int GameId { get; set; }        
        public int RowStrategyId { get; set; }        
        public int ColStrategyId { get; set; }  

        public virtual Strategy RowStrategy { get; set; } = null!;
        public virtual Strategy ColStrategy { get; set; } = null!;
    }
}
