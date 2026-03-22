using Microsoft.EntityFrameworkCore;
using NashGame.DataAccess.Context;
using NashGame.DataAccess.Repositories.Abstract;
using NashGame.Domain.Entities;
using NashGame.Shared.Enums;

namespace NashGame.DataAccess.Repositories
{
    public class GameRepository : IGameRepository
    {
        private readonly ApplicationDbContext _context;
        public GameRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Game> AddAsync(Game entity)
        {
            await _context.Games.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Game?> GetByIdAsync(int id)
        {
            return await _context.Games.FindAsync(id);
        }

        public async Task UpdateAsync(Game entity)
        {
            _context.Games.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await DeleteGameAsync(id);
        }

        public void EnsureCreated()
        {
            _context.Database.EnsureCreated();
        }
        public async Task<List<Game>> GetAllGamesAsync()
        {
            return await _context.Games.OrderByDescending(g => g.Id).ToListAsync();
        }

        public async Task<Game?> GetGameFullAsync(int gameId)
        {
            return await _context.Games.Include(g => g.Players).ThenInclude(p => p.Strategies).FirstOrDefaultAsync(g => g.Id == gameId);
        }
        public async Task<int> SaveGameAsync(Game game)
        {
            await _context.Games.AddAsync(game);
            await _context.SaveChangesAsync();
            return game.Id;
        }
        public async Task<int> SavePlayerAsync(Player player)
        {
            await _context.Players.AddAsync(player);
            await _context.SaveChangesAsync();
            return player.Id;
        }
        public async Task<int> SaveStrategyAsync(Strategy strategy)
        {
            await _context.Strategies.AddAsync(strategy);
            await _context.SaveChangesAsync();
            return strategy.Id;
        }
        public async Task SavePayoffsAsync(List<Payoff> payoffs)
        {
            await _context.Payoffs.AddRangeAsync(payoffs);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Payoff>> GetPayoffsAsync(int gameId)
        {
            return await _context.Payoffs.Where(p => p.GameId == gameId).Include(p => p.RowStrategy).Include(p => p.ColStrategy).ToListAsync();
        }

        public async Task SaveResultAsync(GameResult result)
        {
            await _context.GameResults.AddAsync(result);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteGameAsync(int gameId)
        {
            var game = await _context.Games.FindAsync(gameId);
            if (game is not null)
            {
                _context.Games.Remove(game);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<(int GameId, string GameName, DateTime Date, string Recommendation, GameType GameType)>> GetResultSummariesAsync()
        {
            return await _context.GameResults
                .Include(r => r.Game).OrderByDescending(r => r.Id)
                .Select(r => ValueTuple.Create(r.GameId, r.Game.Name, r.AnalyzedAt, r.Recommendation.ToString(), r.Game.GameType)).ToListAsync();
        }
    }
}
