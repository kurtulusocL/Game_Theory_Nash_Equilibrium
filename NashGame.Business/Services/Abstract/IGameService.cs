using NashGame.Domain.Entities;
using NashGame.Shared.Dtos;
using NashGame.Shared.Enums;

namespace NashGame.Business.Services.Abstract
{
    public interface IGameService
    {
        void InitializeDatabase();
        Task<int> CreateGameAsync(string name, string? description, GameType gameType, int repeatCount = 1);
        Task<List<Game>> GetAllGamesAsync();
        Task<Game?> LoadGameAsync(int gameId);
        Task UpdateGameAsync(Game game);
        Task DeleteGameAsync(int gameId);
        Task SavePlayersAsync(int gameId, List<(string PlayerName, string PlayerDesc, List<string> StrategyNames)> playerData);
        Task SavePayoffsAsync(int gameId, decimal[,] rowMatrix, decimal[,] colMatrix, List<int> rowStrategyIds, List<int> colStrategyIds);
        Task<List<(int GameId, string GameName, DateTime Date, string Recommendation, GameType GameType)>> GetHistoryAsync(GameType? gameType = null);
        Task<AnalysisResultDto> AnalyzeGameAsync(int gameId);
        MixedStrategyResultDto AnalyzeMixedStrategy(double[,] payoffsA, double[,] payoffsB, string[] strategyNamesA, string[] strategyNamesB);
        RepeatedGameResultDto AnalyzeRepeatedGame(double[,] payoffsA, double[,] payoffsB, double discountFactor, int cooperationRowA = 0, int cooperationColB = 0);
        Task<AnalysisResultDto> GenerateFullReportAsync(int gameId, double discountFactor = 0.9);
        Task<AnalysisResultDto?> GetExistingResultAsync(int gameId);
       
    }
}
