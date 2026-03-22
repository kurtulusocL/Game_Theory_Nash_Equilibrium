using NashGame.Business.Services.Abstract;
using NashGame.Domain.Entities;
using NashGame.FormUI.PdfReport;
using NashGame.Shared.Dtos;
using NashGame.Shared.Enums;

namespace NashGame.FormUI.Forms
{
    public partial class RepeatedGameAnalysisForm : Form
    {
        private readonly IGameService _gameService;

        private int _rowCount;
        private int _colCount;
        private string[] _rowStrategyNames = Array.Empty<string>();
        private string[] _colStrategyNames = Array.Empty<string>();

        private decimal[,] _payoffMatrixRow = new decimal[0, 0];
        private decimal[,] _payoffMatrixCol = new decimal[0, 0];
        public RepeatedGameAnalysisForm(IGameService gameService)
        {
            InitializeComponent();
            _gameService = gameService;
        }

        private void RepeatedGameAnalysisForm_Load(object sender, EventArgs e)
        {
            _gameService.InitializeDatabase();
            ConfigureHistoryGrid();
            Clear();
            _ = LoadHistoryAsync();
        }

        private void btnCreateMatrix_Click(object sender, EventArgs e)
        {
            if (!ValidateStrategyInputs()) return;

            _rowCount = (int)numUpDownAStrategyQuantity.Value;
            _colCount = (int)numUpDownBStrategyQuantity.Value;
            _rowStrategyNames = ParseStrategyNames(txtAStrategies.Text, _rowCount, "A");
            _colStrategyNames = ParseStrategyNames(txtBStrategies.Text, _colCount, "B");

            BuildPayoffMatrix();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (!ValidateFormInputs()) return;
            if (!ValidateMatrixBuilt()) return;
            if (!TryReadMatrix(out decimal[,] rowMatrix, out decimal[,] colMatrix)) return;
            if (!ValidateRepeatedGameSettings()) return;

            SetUiBusy(true);

            try
            {
                int gameId = await SaveGameToDatabase(rowMatrix, colMatrix);

                AnalysisResultDto nashResult = await _gameService.AnalyzeGameAsync(gameId);

                double discountFactor = (double)numDiscountFactor.Value;
                int cooperationRowA = (int)numCoopRowA.Value;
                int cooperationColB = (int)numCoopColB.Value;

                RepeatedGameResultDto repeatedResult = _gameService.AnalyzeRepeatedGame(
                    ConvertToDouble(rowMatrix),
                    ConvertToDouble(colMatrix),
                    discountFactor,
                    cooperationRowA,
                    cooperationColB);

                DisplayResults(repeatedResult, nashResult);
                _ = LoadHistoryAsync();

                MessageBox.Show("The analysis is complete and has been saved to the database.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during the analysis:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (!ValidateRepeatedGameSettings()) return;

            using SaveFileDialog dialog = new()
            {
                Title = "Save PDF Report",
                Filter = "PDF File (*.pdf)|*.pdf",
                FileName = $"NashGame_Repeated_{txtPriceCompetition.Text.Trim()}_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
                DefaultExt = "pdf",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            SetUiBusy(true);

            try
            {
                int gameId = await SaveGameToDatabase(rowMatrix, colMatrix);

                AnalysisResultDto nashResult = await _gameService.AnalyzeGameAsync(gameId);

                double discountFactor = (double)numDiscountFactor.Value;
                int cooperationRowA = (int)numCoopRowA.Value;
                int cooperationColB = (int)numCoopColB.Value;

                RepeatedGameResultDto repeatedResult = _gameService.AnalyzeRepeatedGame(
                    ConvertToDouble(rowMatrix),
                    ConvertToDouble(colMatrix),
                    discountFactor,
                    cooperationRowA,
                    cooperationColB);

                PdfReportGenerator.GenerateRepeatedReport(nashResult, txtPriceCompetition.Text.Trim(), dialog.FileName);

                DisplayResults(repeatedResult, nashResult);
                _ = LoadHistoryAsync();

                MessageBox.Show($"A PDF report has been generated:\n{dialog.FileName}", "PDF Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            for (int c = 0; c < _colCount; c++)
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
                GameType.Repeated);

            var playerData = new List<(string, string, List<string>)>
            {
                (txtGamerA.Text.Trim(), string.Empty, _rowStrategyNames.ToList()),
                (txtGamerB.Text.Trim(), string.Empty, _colStrategyNames.ToList())
            };

            await _gameService.SavePlayersAsync(gameId, playerData);

            Game game = await _gameService.LoadGameAsync(gameId)
                ?? throw new InvalidOperationException("The game could not be saved.");

            List<int> rowStrategyIds = game.Players[0].Strategies
                .OrderBy(s => s.OrderIndex).Select(s => s.Id).ToList();

            List<int> colStrategyIds = game.Players[1].Strategies
                .OrderBy(s => s.OrderIndex).Select(s => s.Id).ToList();

            await _gameService.SavePayoffsAsync(gameId, rowMatrix, colMatrix, rowStrategyIds, colStrategyIds);

            return gameId;
        }

        #endregion

        #region Display Results

        private void DisplayResults(RepeatedGameResultDto repeated, AnalysisResultDto nash)
        {
            DisplayFolkTheoremResults(repeated);
            DisplayPayoffComparison(repeated);
            DisplayAchievementMatrix(nash);
            DisplayRepeatedReport(repeated);
        }

        private void DisplayFolkTheoremResults(RepeatedGameResultDto result)
        {
            lblCoopSustainable.Text = result.CooperationSustainable ? "Yes ✓" : "No ✗";
            lblCoopSustainable.ForeColor = result.CooperationSustainable ? Color.DarkGreen : Color.DarkRed;

            lblThresholdA.Text = $"{result.CooperationThresholdA:F4}";
            lblThresholdB.Text = $"{result.CooperationThresholdB:F4}";

            lblTitForTat.Text = result.TitForTatStable ? "Stabil ✓" : "Not Stabil ✗";
            lblTitForTat.ForeColor = result.TitForTatStable ? Color.DarkGreen : Color.DarkRed;

            lblDiscountFactor.Text = $"{result.DiscountFactor:F2}";
        }

        private void DisplayPayoffComparison(RepeatedGameResultDto result)
        {
            lblCoopPayoffA.Text = $"{result.CooperationPayoffA:F4}";
            lblCoopPayoffB.Text = $"{result.CooperationPayoffB:F4}";
            lblNashPayoffA.Text = $"{result.NashPayoffA:F4}";
            lblNashPayoffB.Text = $"{result.NashPayoffB:F4}";
            lblDeviationPayoffA.Text = $"{result.OneTimeDeviationPayoffA:F4}";
            lblDeviationPayoffB.Text = $"{result.OneTimeDeviationPayoffB:F4}";
        }

        private void DisplayAchievementMatrix(AnalysisResultDto nash)
        {
            bool is2x2 = _rowCount == 2 && _colCount == 2;

            lblCoCo.Visible = is2x2;
            lblCoBe.Visible = is2x2;
            lblBeCo.Visible = is2x2;
            lblBeBe.Visible = is2x2;

            if (!is2x2) return;

            lblCoCo.Text = $"{nash.PayoffMatrixRow[0, 0]:F0} , {nash.PayoffMatrixCol[0, 0]:F0}";
            lblCoBe.Text = $"{nash.PayoffMatrixRow[0, 1]:F0} , {nash.PayoffMatrixCol[0, 1]:F0}";
            lblBeCo.Text = $"{nash.PayoffMatrixRow[1, 0]:F0} , {nash.PayoffMatrixCol[1, 0]:F0}";
            lblBeBe.Text = $"{nash.PayoffMatrixRow[1, 1]:F0} , {nash.PayoffMatrixCol[1, 1]:F0}";
        }

        private void DisplayRepeatedReport(RepeatedGameResultDto result)
        {
            txtRepeatedReport.Text = result.ReportText ?? string.Empty;

            if (!string.IsNullOrEmpty(result.WarningMessage))
                txtRepeatedReport.Text += $"\r\n\r\n⚠ Warning: {result.WarningMessage}";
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
            numDiscountFactor.Value = (decimal)0.9;
            numCoopRowA.Value = 0;
            numCoopColB.Value = 0;

            dtGridMatrix.Columns.Clear();
            dtGridMatrix.Rows.Clear();

            lblCoopSustainable.Text = "x";
            lblThresholdA.Text = "x";
            lblThresholdB.Text = "x";
            lblTitForTat.Text = "x";
            lblDiscountFactor.Text = "x";
            lblCoopPayoffA.Text = "x";
            lblCoopPayoffB.Text = "x";
            lblNashPayoffA.Text = "x";
            lblNashPayoffB.Text = "x";
            lblDeviationPayoffA.Text = "x";
            lblDeviationPayoffB.Text = "x";

            lblCoopSustainable.ForeColor = SystemColors.ControlText;
            lblTitForTat.ForeColor = SystemColors.ControlText;

            lblCoCo.Text = "x"; lblCoBe.Text = "x";
            lblBeCo.Text = "x"; lblBeBe.Text = "x";

            txtRepeatedReport.Clear();

            _rowStrategyNames = Array.Empty<string>();
            _colStrategyNames = Array.Empty<string>();
        }

        #endregion

        #region History

        private void ConfigureHistoryGrid()
        {
            dtRepeatedGame.AutoGenerateColumns = false;
            dtRepeatedGame.ReadOnly = true;
            dtRepeatedGame.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtRepeatedGame.MultiSelect = false;
            dtRepeatedGame.AllowUserToAddRows = false;
            dtRepeatedGame.RowHeadersVisible = false;

            dtRepeatedGame.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", DataPropertyName = "GameId", Width = 40, Visible = false });
            dtRepeatedGame.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Game Name", DataPropertyName = "GameName", Width = 180 });
            dtRepeatedGame.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "Date", DataPropertyName = "Date", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" } });
            dtRepeatedGame.Columns.Add(new DataGridViewTextBoxColumn { Name = "colResult", HeaderText = "Suggestion", DataPropertyName = "Recommendation", Width = 120 });
        }

        private async Task LoadHistoryAsync(string filter = "")
        {
            try
            {
                var history = await _gameService.GetHistoryAsync(GameType.Repeated);

                var filtered = string.IsNullOrWhiteSpace(filter)
                    ? history
                    : history.Where(h =>
                        h.GameName.Contains(filter, StringComparison.OrdinalIgnoreCase) || h.Recommendation.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();

                dtRepeatedGame.DataSource = filtered.Select(h => new
                {
                    h.GameId,
                    h.GameName,
                    h.Date,
                    h.Recommendation
                }).ToList();

                lstHistory.Items.Clear();
                foreach (var item in filtered)
                    lstHistory.Items.Add($"{item.Date:dd.MM.yyyy HH:mm}  |  {item.GameName}  |  {item.Recommendation}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading the history:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void dtRepeatedGame_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int gameId = (int)dtRepeatedGame.Rows[e.RowIndex].Cells["colId"].Value;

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
            _rowCount = game.Players[0].Strategies.Count;
            _colCount = game.Players[1].Strategies.Count;
            _rowStrategyNames = game.Players[0].Strategies.OrderBy(s => s.OrderIndex).Select(s => s.Name).ToArray();
            _colStrategyNames = game.Players[1].Strategies.OrderBy(s => s.OrderIndex).Select(s => s.Name).ToArray();

            AnalysisResultDto nashResult = await _gameService.GetExistingResultAsync(gameId)
                ?? throw new InvalidOperationException("The analysis results could not be loaded.");
            _payoffMatrixRow = nashResult.PayoffMatrixRow;
            _payoffMatrixCol = nashResult.PayoffMatrixCol;

            BuildPayoffMatrix();

            RepeatedGameResultDto repeatedResult = _gameService.AnalyzeRepeatedGame(
                ConvertToDouble(nashResult.PayoffMatrixRow),
                ConvertToDouble(nashResult.PayoffMatrixCol),
                (double)numDiscountFactor.Value,
                (int)numCoopRowA.Value,
                (int)numCoopColB.Value);

            DisplayResults(repeatedResult, nashResult);
        }

        #endregion

        #region Validation

        private bool ValidateStrategyInputs()
        {
            if (numUpDownAStrategyQuantity.Value < 2 || numUpDownBStrategyQuantity.Value < 2)
            {
                MessageBox.Show("At least two strategies must be entered for each player.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool ValidateFormInputs()
        {
            if (string.IsNullOrWhiteSpace(txtPriceCompetition.Text))
            {
                MessageBox.Show("The game title must be entered.", "Missing Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Please click the \"Create Matrix\" button to generate the learning outcomes matrix.", "Matrix Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool ValidateRepeatedGameSettings()
        {
            if (numDiscountFactor.Value <= 0 || numDiscountFactor.Value >= 1)
            {
                MessageBox.Show("The discount factor (%) must be between 0 and 1 (excluding 0 and 1).", "Invalid Value", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numDiscountFactor.Focus();
                return false;
            }

            if (numCoopRowA.Value >= _rowCount || numCoopColB.Value >= _colCount)
            {
                MessageBox.Show("The collaboration row/column index exceeds the matrix dimensions.", "Invalid Value", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        #endregion

        #region Helpers

        private bool TryReadMatrix(out decimal[,] rowMatrix, out decimal[,] colMatrix)
        {
            rowMatrix = new decimal[_rowCount, _colCount];
            colMatrix = new decimal[_rowCount, _colCount];

            for (int r = 0; r < _rowCount; r++)
            {
                for (int c = 0; c < _colCount; c++)
                {
                    string? raw = dtGridMatrix.Rows[r].Cells[c].Value?.ToString()?.Trim();

                    if (string.IsNullOrEmpty(raw))
                    {
                        ShowCellError(r, c, "The cell cannot be left blank.");
                        return false;
                    }

                    string[] parts = raw.Split(',');

                    if (parts.Length != 2)
                    {
                        ShowCellError(r, c, "Expected format: \"A_learning outcome, B_learning outcome\"  (ex: 3,5)");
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
                        ShowCellError(r, c, "Enter a numerical value.  (ex: 3,5  or  -1,2)");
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
            string[] parts = input.Split(',').Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToArray();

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
