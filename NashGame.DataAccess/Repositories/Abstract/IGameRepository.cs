using NashGame.Domain.Entities;
using NashGame.Shared.Enums;

namespace NashGame.DataAccess.Repositories.Abstract
{
    public interface IGameRepository : IGenericRepository<Game>
    {
        void EnsureCreated();

        Task<List<Game>> GetAllGamesAsync();
        Task<Game?> GetGameFullAsync(int gameId);
        Task<int> SaveGameAsync(Game game);
        Task<int> SavePlayerAsync(Player player);
        Task<int> SaveStrategyAsync(Strategy strategy);
        Task SavePayoffsAsync(List<Payoff> payoffs);
        Task<List<Payoff>> GetPayoffsAsync(int gameId);
        Task SaveResultAsync(GameResult result);
        Task<List<(int GameId, string GameName, DateTime Date, string Recommendation, GameType GameType)>> GetResultSummariesAsync();
        Task DeleteGameAsync(int gameId);
    }
}
