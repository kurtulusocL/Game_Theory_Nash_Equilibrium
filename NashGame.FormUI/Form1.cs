using NashGame.Business.Services.Abstract;
using NashGame.FormUI.Forms;

namespace NashGame.FormUI
{
    public partial class Form1 : Form
    {
        private readonly IGameService _gameService;
        public Form1(IGameService gameService)
        {
            InitializeComponent();
            _gameService = gameService;
        }

        private void btnPureNashEquilibriumForm_Click(object sender, EventArgs e)
        {
            PureNashEquilibriumForm pureNashEquilibriumForm = new PureNashEquilibriumForm(_gameService);
            pureNashEquilibriumForm.Show();
        }

        private void btnDominantStrategyAnalysis_Click(object sender, EventArgs e)
        {
            DominantStrategyAnalysisForm dominantStrategyAnalysisForm = new DominantStrategyAnalysisForm(_gameService);
            dominantStrategyAnalysisForm.Show();
        }

        private void btnMixedStrategyBalance_Click(object sender, EventArgs e)
        {
            MixedStrategyBalanceForm mixedStrategyBalanceForm = new MixedStrategyBalanceForm(_gameService);
            mixedStrategyBalanceForm.Show();
        }

        private void btnParetoWelfareAnalysis_Click(object sender, EventArgs e)
        {
            ParetoWelfareAnalysisForm paretoWelfareAnalysisForm = new ParetoWelfareAnalysisForm(_gameService);
            paretoWelfareAnalysisForm.Show();
        }

        private void btnRepeatedGameAnalysis_Click(object sender, EventArgs e)
        {
            RepeatedGameAnalysisForm repeatedGameAnalysisForm = new RepeatedGameAnalysisForm(_gameService);
            repeatedGameAnalysisForm.Show();
        }

        private void btnFullAnalysisReport_Click(object sender, EventArgs e)
        {
            FullAnalysisReportForm fullAnalysisReportForm = new FullAnalysisReportForm(_gameService);
            fullAnalysisReportForm.Show();
        }
    }
}
