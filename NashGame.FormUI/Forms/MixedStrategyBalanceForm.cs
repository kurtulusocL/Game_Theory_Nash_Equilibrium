using NashGame.Business.Services.Abstract;
using NashGame.Domain.Entities;
using NashGame.FormUI.PdfReport;
using NashGame.Shared.Dtos;
using NashGame.Shared.Enums;

namespace NashGame.FormUI.Forms
{
    public partial class MixedStrategyBalanceForm : Form
    {
        private readonly IGameService _gameService;
        private int _rowCount;
        private int _colCount;
        private string[] _rowStrategyNames = Array.Empty<string>();
        private string[] _colStrategyNames = Array.Empty<string>();

        private decimal[,] _payoffMatrixRow = new decimal[0, 0];
        private decimal[,] _payoffMatrixCol = new decimal[0, 0];

        public MixedStrategyBalanceForm(IGameService gameService)
        {
            InitializeComponent();
            _gameService = gameService;
        }

        private void MixedStrategyBalanceForm_Load(object sender, EventArgs e)
        {
            _gameService.InitializeDatabase();
            ConfigureHistoryGrid();
            Clear();
            _ = LoadHistoryAsync();
        }

        private void btnCreateMatrix_Click(object sender, EventArgs e)
        {
            if (numUpDownAStrategyQuantity.Value != 2 || numUpDownBStrategyQuantity.Value != 2)
            {
                MessageBox.Show("Mixed strategy analysis is only valid for a 2x2 matrix.\nPlease enter 2 strategies for each player.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _rowStrategyNames = ParseStrategyNames(txtAStrategies.Text, 2, "A");
            _colStrategyNames = ParseStrategyNames(txtBStrategies.Text, 2, "B");

            BuildPayoffMatrix();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (!ValidateFormInputs()) return;
            if (!ValidateMatrixBuilt()) return;
            if (!TryReadMatrix(out decimal[,] rowMatrix, out decimal[,] colMatrix)) return;

            SetUiBusy(true);

            try
            {
                int gameId = await SaveGameToDatabase(rowMatrix, colMatrix);

                AnalysisResultDto nashResult = await _gameService.AnalyzeGameAsync(gameId);

                MixedStrategyResultDto mixedResult = _gameService.AnalyzeMixedStrategy(
                    ConvertToDouble(rowMatrix),
                    ConvertToDouble(colMatrix),
                    _rowStrategyNames,
                    _colStrategyNames);

                DisplayResults(mixedResult, nashResult);
                _ = LoadHistoryAsync();

                MessageBox.Show("Analysis completed and saved to the database.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during analysis:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiBusy(false);
            }
        }

        private async void btnPdf_Click(object sender, EventArgs e)
        {
            if (!ValidateFormInputs()) return;
            if (!ValidateMatrixBuilt()) return;
            if (!TryReadMatrix(out decimal[,] rowMatrix, out decimal[,] colMatrix)) return;

            using SaveFileDialog dialog = new()
            {
                Title = "Save PDF Report",
                Filter = "PDF File (*.pdf)|*.pdf",
                FileName = $"NashGame_Mixed_{txtPriceCompetition.Text.Trim()}_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
                DefaultExt = "pdf",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            SetUiBusy(true);

            try
            {
                int gameId = await SaveGameToDatabase(rowMatrix, colMatrix);

                AnalysisResultDto nashResult = await _gameService.AnalyzeGameAsync(gameId);

                MixedStrategyResultDto mixedResult = _gameService.AnalyzeMixedStrategy(
                    ConvertToDouble(rowMatrix),
                    ConvertToDouble(colMatrix),
                    _rowStrategyNames,
                    _colStrategyNames);

                PdfReportGenerator.GenerateMixedReport(nashResult, txtPriceCompetition.Text.Trim(), dialog.FileName);

                DisplayResults(mixedResult, nashResult);
                _ = LoadHistoryAsync();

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

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _ = LoadHistoryAsync(txtSearch.Text.Trim());
        }

        #region Matrix Build

        private void BuildPayoffMatrix()
        {
            dtGridMatrix.SuspendLayout();
            dtGridMatrix.Columns.Clear();
            dtGridMatrix.Rows.Clear();

            ConfigureMatrixGrid();
            AddMatrixColumns();
            AddMatrixRows();

            dtGridMatrix.ResumeLayout();
        }

        private void ConfigureMatrixGrid()
        {
            dtGridMatrix.AllowUserToAddRows = false;
            dtGridMatrix.AllowUserToDeleteRows = false;
            dtGridMatrix.RowHeadersVisible = true;
            dtGridMatrix.RowHeadersWidth = 120;
            dtGridMatrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtGridMatrix.ColumnHeadersHeight = 28;
            dtGridMatrix.RowTemplate.Height = 26;

            dtGridMatrix.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtGridMatrix.DefaultCellStyle.Font = new Font("Courier New", 9f);
            dtGridMatrix.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtGridMatrix.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dtGridMatrix.RowHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        }

        private void AddMatrixColumns()
        {
            for (int c = 0; c < _colStrategyNames.Length; c++)
            {
                dtGridMatrix.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = _colStrategyNames[c],
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    Name = $"col_{c}"
                });
            }
        }

        private void AddMatrixRows()
        {
            for (int r = 0; r < _rowStrategyNames.Length; r++)
            {
                int rowIndex = dtGridMatrix.Rows.Add();
                DataGridViewRow row = dtGridMatrix.Rows[rowIndex];
                row.HeaderCell.Value = _rowStrategyNames[r];

                for (int c = 0; c < _colStrategyNames.Length; c++)
                {
                    if (_payoffMatrixRow.GetLength(0) > r && _payoffMatrixRow.GetLength(1) > c)
                        row.Cells[c].Value = $"{_payoffMatrixRow[r, c]:F0},{_payoffMatrixCol[r, c]:F0}";
                    else
                        row.Cells[c].Value = "0,0";
                }
            }
        }

        #endregion

        #region Database

        private async Task<int> SaveGameToDatabase(decimal[,] rowMatrix, decimal[,] colMatrix)
        {
            int gameId = await _gameService.CreateGameAsync(
                txtPriceCompetition.Text.Trim(),
                string.IsNullOrWhiteSpace(txtMixedBalanceTest.Text) ? null : txtMixedBalanceTest.Text.Trim(),
                GameType.MixedStrategy);

            var playerData = new List<(string, string, List<string>)>
            {
                (txtGamerA.Text.Trim(), string.Empty, _rowStrategyNames.ToList()),
                (txtGamerB.Text.Trim(), string.Empty, _colStrategyNames.ToList())
            };

            await _gameService.SavePlayersAsync(gameId, playerData);

            Game game = await _gameService.LoadGameAsync(gameId)
                ?? throw new InvalidOperationException("Game could not save.");

            List<int> rowStrategyIds = game.Players[0].Strategies
                .OrderBy(s => s.OrderIndex).Select(s => s.Id).ToList();

            List<int> colStrategyIds = game.Players[1].Strategies
                .OrderBy(s => s.OrderIndex).Select(s => s.Id).ToList();

            await _gameService.SavePayoffsAsync(gameId, rowMatrix, colMatrix, rowStrategyIds, colStrategyIds);

            return gameId;
        }

        #endregion

        #region Display Results

        private void DisplayResults(MixedStrategyResultDto mixed, AnalysisResultDto nash)
        {
            DisplayMixedResults(mixed);
            DisplayParetoResults(nash);
            DisplayAchievementMatrix(nash);
        }

        private void DisplayMixedResults(MixedStrategyResultDto mixed)
        {
            double p = mixed.PlayerAProbability;
            double q = mixed.PlayerBProbability;

            bool validP = p >= 0 && p <= 1;
            bool validQ = q >= 0 && q <= 1;

            pBPlayerACo.Visible = validP;
            pBPlayerABet.Visible = validP;
            pBPlayerBCo.Visible = validQ;
            pBPlayerBBet.Visible = validQ;

            if (validP)
            {
                pBPlayerACo.Value = Clamp((int)(p * 100));
                pBPlayerABet.Value = Clamp((int)((1 - p) * 100));
            }

            if (validQ)
            {
                pBPlayerBCo.Value = Clamp((int)(q * 100));
                pBPlayerBBet.Value = Clamp((int)((1 - q) * 100));
            }

            lblPlayerACoPercent.Text = validP ? $"{p * 100:F1}%" : "No Equilibrium";
            lblPlayerABetPercent.Text = validP ? $"{(1 - p) * 100:F1}%" : "No Equilibrium";
            lblPlayerBCoPercent.Text = validQ ? $"{q * 100:F1}%" : "No Equilibrium";
            lblPlayerBBetPercent.Text = validQ ? $"{(1 - q) * 100:F1}%" : "No Equilibrium";

            lblExpectedGainA.Text = mixed.EquilibriumFound ? $"{mixed.ExpectedPayoffA:F4}" : "No Equilibrium";
            lblExpectedGainB.Text = mixed.EquilibriumFound ? $"{mixed.ExpectedPayoffB:F4}" : "No Equilibrium";

            if (!mixed.EquilibriumFound || !string.IsNullOrEmpty(mixed.WarningMessage))
            {
                txtWarning.Text = mixed.WarningMessage ?? "A mixed strategy equilibrium is not available for this game.";
                txtWarning.Visible = true;
            }
            else
            {
                txtWarning.Visible = false;
            }
        }

        private void DisplayParetoResults(AnalysisResultDto nash)
        {
            lblParetoAnalyzeResult.Text = nash.IsParetoOptimal ? "Pareto Optimal ✓" : "Pareto Not Optimal";
            lblParetoAnalyzeResult.ForeColor = nash.IsParetoOptimal ? Color.DarkGreen : Color.DarkRed;

            lblMaxWelfare.Text = nash.ParetoOptimalOutcomes.Count > 0
                ? $"({nash.MaxWelfareOutcome.StrategyA}, {nash.MaxWelfareOutcome.StrategyB})  →  {nash.MaxWelfareValue:F2}"
                : "-";

            lblSuggestion.Text = nash.Recommendation.ToString();
            lblSuggestion.ForeColor = nash.Recommendation.ToString() switch
            {
                "Cooperate" => Color.DarkGreen,
                "Compete" => Color.DarkRed,
                "Mixed" => Color.DarkOrange,
                "Dominant" => Color.DarkBlue,
                _ => SystemColors.ControlText
            };
        }

        private void DisplayAchievementMatrix(AnalysisResultDto nash)
        {
            lblCoCo.Text = $"{nash.PayoffMatrixRow[0, 0]:F0} , {nash.PayoffMatrixCol[0, 0]:F0}";
            lblCoBe.Text = $"{nash.PayoffMatrixRow[0, 1]:F0} , {nash.PayoffMatrixCol[0, 1]:F0}";
            lblBeCo.Text = $"{nash.PayoffMatrixRow[1, 0]:F0} , {nash.PayoffMatrixCol[1, 0]:F0}";
            lblBeBe.Text = $"{nash.PayoffMatrixRow[1, 1]:F0} , {nash.PayoffMatrixCol[1, 1]:F0}";
        }

        #endregion

        #region Clear

        private void Clear()
        {
            txtPriceCompetition.Clear();
            txtMixedBalanceTest.Clear();
            txtGamerA.Clear();
            txtGamerB.Clear();
            txtAStrategies.Clear();
            txtBStrategies.Clear();
            txtSearch.Clear();

            numUpDownAStrategyQuantity.Value = 2;
            numUpDownBStrategyQuantity.Value = 2;

            dtGridMatrix.Columns.Clear();
            dtGridMatrix.Rows.Clear();

            ResetProgressBars();
            lblExpectedGainA.Text = "x";
            lblExpectedGainB.Text = "x";
            lblParetoAnalyzeResult.Text = "x";
            lblMaxWelfare.Text = "x";
            lblSuggestion.Text = "x";
            lblCoCo.Text = "x";
            lblCoBe.Text = "x";
            lblBeCo.Text = "x";
            lblBeBe.Text = "x";

            lblParetoAnalyzeResult.ForeColor = SystemColors.ControlText;
            lblSuggestion.ForeColor = SystemColors.ControlText;

            txtWarning.Text = string.Empty;
            txtWarning.Visible = false;

            _rowStrategyNames = Array.Empty<string>();
            _colStrategyNames = Array.Empty<string>();
        }

        private void ResetProgressBars()
        {
            pBPlayerACo.Value = 0; lblPlayerACoPercent.Text = "0%";
            pBPlayerABet.Value = 0; lblPlayerABetPercent.Text = "0%";
            pBPlayerBCo.Value = 0; lblPlayerBCoPercent.Text = "0%";
            pBPlayerBBet.Value = 0; lblPlayerBBetPercent.Text = "0%";
        }

        #endregion

        #region History

        private void ConfigureHistoryGrid()
        {
            dtGridMixedStrategy.AutoGenerateColumns = false;
            dtGridMixedStrategy.ReadOnly = true;
            dtGridMixedStrategy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtGridMixedStrategy.MultiSelect = false;
            dtGridMixedStrategy.AllowUserToAddRows = false;
            dtGridMixedStrategy.RowHeadersVisible = false;

            dtGridMixedStrategy.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", DataPropertyName = "GameId", Width = 40, Visible = false });
            dtGridMixedStrategy.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Game Name", DataPropertyName = "GameName", Width = 180 });
            dtGridMixedStrategy.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "Tarih", DataPropertyName = "Date", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" } });
            dtGridMixedStrategy.Columns.Add(new DataGridViewTextBoxColumn { Name = "colResult", HeaderText = "Suggestion", DataPropertyName = "Recommendation", Width = 120 });
        }

        private async Task LoadHistoryAsync(string filter = "")
        {
            try
            {
                var history = await _gameService.GetHistoryAsync(GameType.MixedStrategy);

                var filtered = string.IsNullOrWhiteSpace(filter)
                    ? history
                    : history.Where(h =>
                        h.GameName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                        h.Recommendation.Contains(filter, StringComparison.OrdinalIgnoreCase))
                      .ToList();

                dtGridMixedStrategy.DataSource = filtered.Select(h => new
                {
                    h.GameId,
                    h.GameName,
                    h.Date,
                    h.Recommendation
                }).ToList();

                lstHistory.Items.Clear();
                foreach (var item in filtered)
                    lstHistory.Items.Add(
                        $"{item.Date:dd.MM.yyyy HH:mm}  |  {item.GameName}  |  {item.Recommendation}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading history:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void dtGridMixedStrategy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int gameId = (int)dtGridMixedStrategy.Rows[e.RowIndex].Cells["colId"].Value;

            Game? game = await _gameService.LoadGameAsync(gameId);
            if (game is null) return;

            txtPriceCompetition.Text = game.Name;
            txtMixedBalanceTest.Text = game.Description ?? string.Empty;
            txtGamerA.Text = game.Players[0].Name;
            txtGamerB.Text = game.Players[1].Name;
            txtAStrategies.Text = string.Join(",", game.Players[0].Strategies.OrderBy(s => s.OrderIndex).Select(s => s.Name));
            txtBStrategies.Text = string.Join(",", game.Players[1].Strategies.OrderBy(s => s.OrderIndex).Select(s => s.Name));

            numUpDownAStrategyQuantity.Value = game.Players[0].Strategies.Count;
            numUpDownBStrategyQuantity.Value = game.Players[1].Strategies.Count;

            _rowStrategyNames = game.Players[0].Strategies.OrderBy(s => s.OrderIndex).Select(s => s.Name).ToArray();
            _colStrategyNames = game.Players[1].Strategies.OrderBy(s => s.OrderIndex).Select(s => s.Name).ToArray();

            AnalysisResultDto nashResult = await _gameService.GetExistingResultAsync(gameId)
                ?? throw new InvalidOperationException("The analysis results could not be loaded.");

            _payoffMatrixRow = nashResult.PayoffMatrixRow;
            _payoffMatrixCol = nashResult.PayoffMatrixCol;

            BuildPayoffMatrix();

            MixedStrategyResultDto mixedResult = _gameService.AnalyzeMixedStrategy(
                ConvertToDouble(nashResult.PayoffMatrixRow),
                ConvertToDouble(nashResult.PayoffMatrixCol),
                _rowStrategyNames,
                _colStrategyNames);

            DisplayResults(mixedResult, nashResult);
        }

        #endregion

        #region Validation

        private bool ValidateFormInputs()
        {
            if (string.IsNullOrWhiteSpace(txtPriceCompetition.Text))
            {
                MessageBox.Show("Game name is required.", "Missing Field",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPriceCompetition.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtGamerA.Text) || string.IsNullOrWhiteSpace(txtGamerB.Text))
            {
                MessageBox.Show("Both player names must be entered.", "Missing Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private bool ValidateMatrixBuilt()
        {
            if (dtGridMatrix.Columns.Count == 0 || dtGridMatrix.Rows.Count == 0)
            {
                MessageBox.Show("Please create the payoff matrix first by clicking the \"Create Matrix\" button.", "Matrix Not Found", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        #endregion

        #region Helpers

        private bool TryReadMatrix(out decimal[,] rowMatrix, out decimal[,] colMatrix)
        {
            rowMatrix = new decimal[2, 2];
            colMatrix = new decimal[2, 2];
            for (int r = 0; r < 2; r++)
            {
                for (int c = 0; c < 2; c++)
                {
                    string? raw = dtGridMatrix.Rows[r].Cells[c].Value?.ToString()?.Trim();
                    if (string.IsNullOrEmpty(raw))
                    {
                        ShowCellError(r, c, "Cell cannot be left empty.");
                        return false;
                    }
                    string[] parts = raw.Split(',');
                    if (parts.Length != 2)
                    {
                        ShowCellError(r, c, "Expected format: \"A_payoff,B_payoff\"  (e.g: 3,5)");
                        return false;
                    }
                    bool validRow = decimal.TryParse(parts[0].Trim(),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out decimal rv);
                    bool validCol = decimal.TryParse(parts[1].Trim(),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out decimal cv);
                    if (!validRow || !validCol)
                    {
                        ShowCellError(r, c, "Please enter numeric values.  (e.g: 3,5  or  -1,2)");
                        return false;
                    }
                    rowMatrix[r, c] = rv;
                    colMatrix[r, c] = cv;
                }
            }
            return true;
        }
        private void ShowCellError(int row, int col, string message)
        {
            dtGridMatrix.CurrentCell = dtGridMatrix.Rows[row].Cells[col];
            MessageBox.Show($"Row [{row + 1}] — Column [{col + 1}]: {message}", "Cell Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static string[] ParseStrategyNames(string input, int count, string playerLabel)
        {
            string[] parts = input
                .Split(',').Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToArray();

            string[] names = new string[count];
            for (int i = 0; i < count; i++)
                names[i] = i < parts.Length ? parts[i] : $"{playerLabel}{i + 1}";

            return names;
        }

        private static double[,] ConvertToDouble(decimal[,] m)
        {
            int r = m.GetLength(0), c = m.GetLength(1);
            var d = new double[r, c];
            for (int i = 0; i < r; i++)
                for (int j = 0; j < c; j++)
                    d[i, j] = (double)m[i, j];
            return d;
        }

        private static int Clamp(int v) => Math.Max(0, Math.Min(100, v));

        private void SetUiBusy(bool busy)
        {
            btnStart.Enabled = !busy;
            btnCreateMatrix.Enabled = !busy;
            btnClear.Enabled = !busy;
            btnPdf.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        #endregion
    }
}