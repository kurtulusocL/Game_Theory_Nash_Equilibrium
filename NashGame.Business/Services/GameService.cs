using System.Text.Json;
using NashGame.Business.Constants.Nash;
using NashGame.Business.Services.Abstract;
using NashGame.DataAccess.Repositories.Abstract;
using NashGame.Domain.Entities;
using NashGame.Shared.Dtos;
using NashGame.Shared.Enums;

namespace NashGame.Business.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;

        public GameService(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }
        public void InitializeDatabase() => _gameRepository.EnsureCreated();

        public async Task<int> CreateGameAsync(string name, string? description, GameType gameType, int repeatCount = 1)
        {
            var game = new Game
            {
                Name = name,
                Description = description,
                GameType = gameType,
                RepeatCount = repeatCount,
                CreatedDate = DateTime.Now
            };
            return await _gameRepository.SaveGameAsync(game);
        }

        public async Task<List<Game>> GetAllGamesAsync()
            => await _gameRepository.GetAllGamesAsync();

        public async Task<Game?> LoadGameAsync(int gameId)
            => await _gameRepository.GetGameFullAsync(gameId);

        public async Task UpdateGameAsync(Game game)
            => await _gameRepository.UpdateAsync(game);

        public async Task DeleteGameAsync(int gameId)
            => await _gameRepository.DeleteGameAsync(gameId);

        public async Task SavePlayersAsync(int gameId, List<(string PlayerName, string PlayerDesc, List<string> StrategyNames)> playerData)
        {
            for (int pi = 0; pi < playerData.Count; pi++)
            {
                var (pName, pDesc, strategies) = playerData[pi];

                var player = new Player
                {
                    GameId = gameId,
                    Name = pName,
                    Description = pDesc,
                    OrderIndex = pi
                };
                int playerId = await _gameRepository.SavePlayerAsync(player);

                for (int si = 0; si < strategies.Count; si++)
                {
                    var strategy = new Strategy
                    {
                        PlayerId = playerId,
                        Name = strategies[si],
                        OrderIndex = si
                    };
                    await _gameRepository.SaveStrategyAsync(strategy);
                }
            }
        }

        public async Task SavePayoffsAsync(int gameId, decimal[,] rowMatrix, decimal[,] colMatrix, List<int> rowStrategyIds, List<int> colStrategyIds)
        {
            var payoffs = new List<Payoff>();

            for (int r = 0; r < rowStrategyIds.Count; r++)
                for (int c = 0; c < colStrategyIds.Count; c++)
                    payoffs.Add(new Payoff
                    {
                        GameId = gameId,
                        RowStrategyId = rowStrategyIds[r],
                        ColStrategyId = colStrategyIds[c],
                        RowPlayerValue = rowMatrix[r, c],
                        ColPlayerValue = colMatrix[r, c]
                    });
            await _gameRepository.SavePayoffsAsync(payoffs);
        }

        public async Task<AnalysisResultDto> AnalyzeGameAsync(int gameId)
        {
            var game = await _gameRepository.GetGameFullAsync(gameId)
                ?? throw new InvalidOperationException("Game could not find.");

            if (game.Players.Count < 2)
                throw new InvalidOperationException("At least 2 players are required for the analysis.");

            var rowPlayer = game.Players[0];
            var colPlayer = game.Players[1];
            var rowStrategies = rowPlayer.Strategies;
            var colStrategies = colPlayer.Strategies;

            if (rowStrategies.Count == 0 || colStrategies.Count == 0)
                throw new InvalidOperationException("Every player should have at least one strategy.");

            var payoffs = await _gameRepository.GetPayoffsAsync(gameId);
            var (rowMatrix, colMatrix) = NashSolver.BuildMatrices(payoffs, rowStrategies, colStrategies);

            var solver = new NashSolver(
                rowMatrix, colMatrix,
                rowStrategies.Select(s => s.Name).ToArray(),
                colStrategies.Select(s => s.Name).ToArray(),
                rowPlayer.Name,
                colPlayer.Name);

            var result = solver.Analyze();

            var nashIdx = result.NashEquilibria.Select(n => (n.RowIdx, n.ColIdx)).ToList();

            ParetoAnalyzer.Analyze(ConvertToDouble(rowMatrix), ConvertToDouble(colMatrix), result.RowStrategyNames, result.ColStrategyNames, result, nashIdx);

            var dbResult = new GameResult
            {
                GameId = gameId,
                HasDominantStrategy = result.HasDominantStrategy,
                DominantStrategyDescription = result.DominantStrategyDescription,
                IsParetoOptimal = result.IsParetoOptimal,
                Recommendation = result.Recommendation,
                ReportText = result.FullReport,
                NashEquilibriaJson = JsonSerializer.Serialize(
                    result.NashEquilibria.Select(ne => new { row = ne.RowIdx, col = ne.ColIdx }))
            };
            await _gameRepository.SaveResultAsync(dbResult);
            return result;
        }

        public MixedStrategyResultDto AnalyzeMixedStrategy(double[,] payoffsA, double[,] payoffsB, string[] strategyNamesA, string[] strategyNamesB)
        {
            if (payoffsA.GetLength(0) != 2 || payoffsA.GetLength(1) != 2)
            {
                return new MixedStrategyResultDto
                {
                    EquilibriumFound = false,
                    WarningMessage =
                        "Karma strateji analizi yalnızca 2x2 matrisler için desteklenmektedir. " +
                        "Farklı boyutlu matrisler için Saf Nash veya Dominant Strateji analizini kullanınız.",
                    ReportText =
                        "═══════════════════════════════════════════════════\n" +
                        "          KARMA STRATEJİ DENGESİ ANALİZİ          \n" +
                        "═══════════════════════════════════════════════════\n\n" +
                        "Bu analiz yalnızca 2x2 matrisler için geçerlidir.\n"
                };
            }
            var names = new[]
            {
                strategyNamesA[0], strategyNamesA[1],
                strategyNamesB[0], strategyNamesB[1]
            };
            return MixedStrategySolver.Solve(payoffsA, payoffsB, names);
        }

        public RepeatedGameResultDto AnalyzeRepeatedGame(double[,] payoffsA, double[,] payoffsB, double discountFactor, int cooperationRowA = 0, int cooperationColB = 0)
        {
            return RepeatedGameSolver.Solve(payoffsA, payoffsB, discountFactor, cooperationRowA, cooperationColB);
        }

        public async Task<AnalysisResultDto> GenerateFullReportAsync(int gameId, double discountFactor = 0.9)
        {
            var result = await AnalyzeGameAsync(gameId);
            var game = await _gameRepository.GetGameFullAsync(gameId)
                ?? throw new InvalidOperationException("Game could not find.");

            var payoffs = await _gameRepository.GetPayoffsAsync(gameId);
            var rowStrategies = game.Players[0].Strategies;
            var colStrategies = game.Players[1].Strategies;

            var (rowMatrix, colMatrix) = NashSolver.BuildMatrices(payoffs, rowStrategies, colStrategies);
            var doubleRow = ConvertToDouble(rowMatrix);
            var doubleCol = ConvertToDouble(colMatrix);

            result.MixedStrategyResult = AnalyzeMixedStrategy(doubleRow, doubleCol, result.RowStrategyNames, result.ColStrategyNames);
            result.RepeatedGameResult = AnalyzeRepeatedGame(doubleRow, doubleCol, discountFactor);
            result.OverallRecommendation = DetermineOverallRecommendation(result);
            result.FullReport = BuildFullReport(result);

            return result;
        }

        private static double[,] ConvertToDouble(decimal[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            var result = new double[rows, cols];
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    result[r, c] = (double)matrix[r, c];
            return result;
        }

        private static string DetermineOverallRecommendation(AnalysisResultDto r)
        {
            if (r.HasDominantStrategy)
                return "Dominant";

            if (r.RepeatedGameResult?.CooperationSustainable == true)
                return "Cooperate";

            if (r.NashEquilibria.Count > 0 && r.IsNashPareto)
                return "Cooperate";

            if (r.NashEquilibria.Count > 0 && !r.IsNashPareto)
                return "Compete";

            if (r.MixedStrategyResult?.EquilibriumFound == true)
                return "Mixed";

            return "Uncertain";
        }

        private static string BuildFullReport(AnalysisResultDto r)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("╔═══════════════════════════════════════════════════╗");
            sb.AppendLine("║          COMPREHENSIVE ANALYSIS REPORT               ║");
            sb.AppendLine($"║  Date: {DateTime.Now:dd.MM.yyyy HH:mm}                          ║");
            sb.AppendLine("╚═══════════════════════════════════════════════════╝");
            sb.AppendLine();

            if (!string.IsNullOrEmpty(r.FullReport))
                sb.AppendLine(r.FullReport);

            if (!string.IsNullOrEmpty(r.ParetoReportText))
                sb.AppendLine(r.ParetoReportText);

            if (r.MixedStrategyResult is not null)
                sb.AppendLine(r.MixedStrategyResult.ReportText);

            if (r.RepeatedGameResult is not null)
                sb.AppendLine(r.RepeatedGameResult.ReportText);

            sb.AppendLine();
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine($"  GENERAL RECOMMENDATION : {r.OverallRecommendation}");
            sb.AppendLine("═══════════════════════════════════════════════════");

            return sb.ToString();
        }

        public async Task<AnalysisResultDto?> GetExistingResultAsync(int gameId)
        {
            var game = await _gameRepository.GetGameFullAsync(gameId);
            if (game is null) return null;

            var payoffs = await _gameRepository.GetPayoffsAsync(gameId);
            var rowStrategies = game.Players[0].Strategies;
            var colStrategies = game.Players[1].Strategies;

            var (rowMatrix, colMatrix) = NashSolver.BuildMatrices(payoffs, rowStrategies, colStrategies);

            var solver = new NashSolver(rowMatrix, colMatrix,
                rowStrategies.Select(s => s.Name).ToArray(),
                colStrategies.Select(s => s.Name).ToArray(),
                game.Players[0].Name,
                game.Players[1].Name);

            var result = solver.Analyze();

            ParetoAnalyzer.Analyze(
                ConvertToDouble(rowMatrix), ConvertToDouble(colMatrix),
                result.RowStrategyNames, result.ColStrategyNames,
                result, result.NashEquilibria.Select(n => (n.RowIdx, n.ColIdx)).ToList());

            return result;
        }

        public async Task<List<(int GameId, string GameName, DateTime Date, string Recommendation, GameType GameType)>> GetHistoryAsync(GameType? gameType = null)
        {
            var history = await _gameRepository.GetResultSummariesAsync();

            if (gameType.HasValue)
                history = history.Where(h => h.GameType == gameType.Value).ToList();

            return history;
        }
    }
}