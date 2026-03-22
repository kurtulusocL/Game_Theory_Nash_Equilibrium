using Microsoft.EntityFrameworkCore;
using NashGame.Domain.Entities;


namespace NashGame.DataAccess.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Game> Games { get; set; }
        public DbSet<GameResult> GameResults { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Payoff> Payoffs { get; set; }
        public DbSet<Strategy> Strategies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Game>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).IsRequired().HasMaxLength(200);
                e.Property(x => x.Description).HasMaxLength(500);
                e.HasMany(x => x.Players).WithOne(x => x.Game).HasForeignKey(x => x.GameId).OnDelete(DeleteBehavior.Cascade);
                e.HasMany(x => x.Results).WithOne(x => x.Game).HasForeignKey(x => x.GameId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Player>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).IsRequired().HasMaxLength(150);
                e.HasMany(x => x.Strategies).WithOne(x => x.Player).HasForeignKey(x => x.PlayerId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Strategy>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).IsRequired().HasMaxLength(150);
                e.HasMany(x => x.Payoffs).WithOne(x => x.RowStrategy).HasForeignKey(x => x.RowStrategyId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Payoff>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.RowPlayerValue).HasColumnType("decimal(18,4)");
                e.Property(x => x.ColPlayerValue).HasColumnType("decimal(18,4)");
                e.HasOne(x => x.ColStrategy).WithMany().HasForeignKey(x => x.ColStrategyId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => new { x.GameId, x.RowStrategyId, x.ColStrategyId }).IsUnique();
            });

            modelBuilder.Entity<GameResult>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.NashEquilibriaJson).HasMaxLength(2000);
                e.Property(x => x.ReportText).HasMaxLength(5000);
            });
        }
    }
}
