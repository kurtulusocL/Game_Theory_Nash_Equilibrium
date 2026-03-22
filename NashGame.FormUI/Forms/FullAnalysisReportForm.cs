using NashGame.Business.Services.Abstract;
using NashGame.FormUI.PdfReport;
using NashGame.Shared.Dtos;
using NashGame.Shared.Enums;

namespace NashGame.FormUI.Forms
{
    public partial class FullAnalysisReportForm : Form
    {
        private readonly IGameService _gameService;
        private int _selectedGameId = -1;
        private AnalysisResultDto? _lastResult;
        public FullAnalysisReportForm(IGameService gameService)
        {
            InitializeComponent();
            _gameService = gameService;
        }

        private void FullAnalysisReportForm_Load(object sender, EventArgs e)
        {
            lblTitle.Text = "It is used for repetitive game analysis.";
            lblSubtitle.Text = "The complete report for the selected game is calculated using this value.";

            ConfigureAnalysisGrid();
            Clear();
            _ = LoadAllGamesAsync();
        }

        private async void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (_selectedGameId <= 0)
            {
                MessageBox.Show("Please select a game from the list.", "No Game Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetUiBusy(true);

            try
            {
                double discountFactor = (double)numDiscountFactor.Value;

                AnalysisResultDto result = await _gameService.GenerateFullReportAsync(_selectedGameId, discountFactor);
                _lastResult = result;
                txtUnifiedAnalysisReport.Text = result.FullReport ?? string.Empty;
                txtUnifiedAnalysisReport.Text = result.FullReport ?? string.Empty;

                MessageBox.Show("Full report has been generated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while generating the report:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiBusy(false);
            }
        }

        private async void btnPdfReport_Click(object sender, EventArgs e)
        {
            if (_selectedGameId <= 0)
            {
                MessageBox.Show("Please select a game from the list.", "No Game Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_lastResult == null)
            {
                MessageBox.Show("First, click Generate Report.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog dialog = new()
            {
                Title = "Save Full PDF Raport",
                Filter = "PDF File (*.pdf)|*.pdf",
                FileName = $"NashGame_TamRapor_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
                DefaultExt = "pdf",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;
            SetUiBusy(true);

            try
            {
                double discountFactor = (double)numDiscountFactor.Value;

                AnalysisResultDto result = await _gameService.GenerateFullReportAsync(_selectedGameId, discountFactor);

                var game = await _gameService.LoadGameAsync(_selectedGameId);
                string gameName = game?.Name ?? "Bilinmeyen Oyun";

                PdfReportGenerator.GenerateFullReport(_lastResult, gameName, dialog.FileName);
                txtUnifiedAnalysisReport.Text = result.FullReport ?? string.Empty;

                MessageBox.Show($"PDF report has been created:\n{dialog.FileName}", "PDF Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while creating the PDF:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiBusy(false);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        #region History

        private void ConfigureAnalysisGrid()
        {
            dtGridAllAnalysis.AutoGenerateColumns = false;
            dtGridAllAnalysis.ReadOnly = true;
            dtGridAllAnalysis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtGridAllAnalysis.MultiSelect = false;
            dtGridAllAnalysis.AllowUserToAddRows = false;
            dtGridAllAnalysis.RowHeadersVisible = false;

            dtGridAllAnalysis.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", DataPropertyName = "GameId", Width = 40, Visible = false });
            dtGridAllAnalysis.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Game Name", DataPropertyName = "GameName", Width = 200 });
            dtGridAllAnalysis.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "Date", DataPropertyName = "Date", Width = 130, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" } });
            dtGridAllAnalysis.Columns.Add(new DataGridViewTextBoxColumn { Name = "colType", HeaderText = "Type", DataPropertyName = "GameType", Width = 120 });
            dtGridAllAnalysis.Columns.Add(new DataGridViewTextBoxColumn { Name = "colResult", HeaderText = "Suggestion", DataPropertyName = "Recommendation", Width = 120 });

            dtGridAllAnalysis.CellClick += dtGridAllAnalysis_CellClick;
        }

        private async Task LoadAllGamesAsync()
        {
            try
            {
                var history = await _gameService.GetHistoryAsync();

                dtGridAllAnalysis.DataSource = history.Select(h => new
                {
                    h.GameId,
                    h.GameName,
                    h.Date,
                    GameType = TranslateGameType(h.GameType),
                    h.Recommendation
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading games:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtGridAllAnalysis_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            _selectedGameId = (int)dtGridAllAnalysis.Rows[e.RowIndex].Cells["colId"].Value;

            txtUnifiedAnalysisReport.Text =
                $"Selected Game ID: {_selectedGameId}\r\n" +
                $"Please click the \"Generate Report\" button to create the report.";
        }

        #endregion

        #region Clear

        private void Clear()
        {
            _selectedGameId = -1;
            txtUnifiedAnalysisReport.Clear();
            numDiscountFactor.Value = (decimal)0.9;
        }

        #endregion

        #region Helpers

        private void SetUiBusy(bool busy)
        {
            btnGenerateReport.Enabled = !busy;
            btnPdfReport.Enabled = !busy;
            btnClear.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private static string TranslateGameType(GameType type) => type switch
        {
            GameType.SingleShot => "Pure Nash",
            GameType.DominantStrategy => "Dominant",
            GameType.MixedStrategy => "Mixed",
            GameType.ParetoWelfare => "Pareto",
            GameType.Repeated => "Recurring",
            _ => "Unknown"
        };

        #endregion
    }
}
