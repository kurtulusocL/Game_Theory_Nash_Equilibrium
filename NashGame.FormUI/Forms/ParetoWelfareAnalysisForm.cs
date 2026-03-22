using NashGame.Business.Services.Abstract;
using NashGame.Domain.Entities;
using NashGame.FormUI.PdfReport;
using NashGame.Shared.Dtos;
using NashGame.Shared.Enums;

namespace NashGame.FormUI.Forms
{
    public partial class ParetoWelfareAnalysisForm : Form
    {
        private readonly IGameService _gameService;

        private int _rowCount;
        private int _colCount;
        private string[] _rowStrategyNames = Array.Empty<string>();
        private string[] _colStrategyNames = Array.Empty<string>();

        private decimal[,] _payoffMatrixRow = new decimal[0, 0];
        private decimal[,] _payoffMatrixCol = new decimal[0, 0];
        public ParetoWelfareAnalysisForm(IGameService gameService)
        {
            InitializeComponent();
            _gameService = gameService;
        }

        private void ParetoWelfareAnalysisForm_Load(object sender, EventArgs e)
        {
            _gameService.InitializeDatabase();
            ConfigureHistoryGrid();
            Clear();
            dtGridMatrix.DataError += (s, e) => e.ThrowException = false;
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

            SetUiBusy(true);

            try
            {
                int gameId = await SaveGameToDatabase(rowMatrix, colMatrix);
                AnalysisResultDto result = await _gameService.AnalyzeGameAsync(gameId);

                DisplayResults(result);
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
                FileName = $"NashGame_Pareto_{txtPriceCompetition.Text.Trim()}_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
                DefaultExt = "pdf",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            SetUiBusy(true);

            try
            {
                int gameId = await SaveGameToDatabase(rowMatrix, colMatrix);
                AnalysisResultDto result = await _gameService.AnalyzeGameAsync(gameId);

                PdfReportGenerator.GenerateParetoReport(result, txtPriceCompetition.Text.Trim(), dialog.FileName);

                DisplayResults(result);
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

            foreach (DataGridViewColumn col in dtGridMatrix.Columns)
                col.ValueType = typeof(string);
        }

        private void AddMatrixColumns()
        {
            for (int c = 0; c < _colCount; c++)
            {
                dtGridMatrix.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = _colStrategyNames[c],
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    Name = $"col_{c}",
                    ValueType = typeof(string)
                });
            }
        }

        private void AddMatrixRows()
        {
            for (int r = 0; r < _rowCount; r++)
            {
                int rowIndex = dtGridMatrix.Rows.Add();
                DataGridViewRow row = dtGridMatrix.Rows[rowIndex];
                row.HeaderCell.Value = _rowStrategyNames[r];

                for (int c = 0; c < _colCount; c++)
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
                GameType.ParetoWelfare);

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

        private void DisplayResults(AnalysisResultDto result)
        {
            DisplayParetoOutcomes(result);
            DisplayWelfareReport(result);
            DisplayAchievementMatrix(result);
            DisplayParetoReport(result);
        }

        private void DisplayParetoOutcomes(AnalysisResultDto result)
        {
            var outcomeLabels = new[] { lblParetoOutcome1, lblParetoOutcome2, lblParetoOutcome3, lblParetoOutcome4 };

            foreach (var lbl in outcomeLabels)
            {
                lbl.Text = "-";
                lbl.ForeColor = SystemColors.ControlText;
            }

            for (int i = 0; i < outcomeLabels.Length; i++)
            {
                if (i < result.ParetoOptimalOutcomes.Count)
                {
                    var outcome = result.ParetoOptimalOutcomes[i];
                    outcomeLabels[i].Text = $"({outcome.StrategyA}, {outcome.StrategyB})";
                    outcomeLabels[i].ForeColor = Color.DarkGreen;
                }
            }
        }

        private void DisplayWelfareReport(AnalysisResultDto result)
        {
            lblNashPareto.Text = result.IsNashPareto ? "Yes ✓" : "No ✗";
            lblNashPareto.ForeColor = result.IsNashPareto ? Color.DarkGreen : Color.DarkRed;

            lblMaxWelfare.Text = result.ParetoOptimalOutcomes.Count > 0
                ? $"({result.MaxWelfareOutcome.StrategyA}, {result.MaxWelfareOutcome.StrategyB})"
                : "-";

            lblWelfareValue.Text = result.MaxWelfareValue > 0
                ? $"{result.MaxWelfareValue:F2}"
                : "-";

            lblSuggestion.Text = result.Recommendation.ToString();
            lblSuggestion.ForeColor = result.Recommendation.ToString() switch
            {
                "Cooperate" => Color.DarkGreen,
                "Compete" => Color.DarkRed,
                "Mixed" => Color.DarkOrange,
                "Dominant" => Color.DarkBlue,
                _ => SystemColors.ControlText
            };
        }

        private void DisplayAchievementMatrix(AnalysisResultDto result)
        {
            bool is2x2 = _rowCount == 2 && _colCount == 2;

            lblCoCo.Visible = is2x2;
            lblCoBe.Visible = is2x2;
            lblBeCo.Visible = is2x2;
            lblBeBe.Visible = is2x2;

            if (!is2x2) return;

            lblCoCo.Text = $"{result.PayoffMatrixRow[0, 0]:F0} , {result.PayoffMatrixCol[0, 0]:F0}";
            lblCoBe.Text = $"{result.PayoffMatrixRow[0, 1]:F0} , {result.PayoffMatrixCol[0, 1]:F0}";
            lblBeCo.Text = $"{result.PayoffMatrixRow[1, 0]:F0} , {result.PayoffMatrixCol[1, 0]:F0}";
            lblBeBe.Text = $"{result.PayoffMatrixRow[1, 1]:F0} , {result.PayoffMatrixCol[1, 1]:F0}";
        }

        private void DisplayParetoReport(AnalysisResultDto result)
        {
            txtParetoReport.Text = result.ParetoReportText ?? string.Empty;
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

            lblParetoOutcome1.Text = "x";
            lblParetoOutcome2.Text = "x";
            lblParetoOutcome3.Text = "x";
            lblParetoOutcome4.Text = "x";
            lblNashPareto.Text = "x";
            lblMaxWelfare.Text = "x";
            lblWelfareValue.Text = "x";
            lblSuggestion.Text = "x";

            lblParetoOutcome1.ForeColor = SystemColors.ControlText;
            lblParetoOutcome2.ForeColor = SystemColors.ControlText;
            lblParetoOutcome3.ForeColor = SystemColors.ControlText;
            lblParetoOutcome4.ForeColor = SystemColors.ControlText;
            lblNashPareto.ForeColor = SystemColors.ControlText;
            lblSuggestion.ForeColor = SystemColors.ControlText;

            lblCoCo.Text = "x";
            lblCoBe.Text = "x";
            lblBeCo.Text = "x";
            lblBeBe.Text = "x";

            txtParetoReport.Clear();

            _rowStrategyNames = Array.Empty<string>();
            _colStrategyNames = Array.Empty<string>();
        }

        #endregion

        #region History

        private void ConfigureHistoryGrid()
        {
            dtParetoWelfare.AutoGenerateColumns = false;
            dtParetoWelfare.ReadOnly = true;
            dtParetoWelfare.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtParetoWelfare.MultiSelect = false;
            dtParetoWelfare.AllowUserToAddRows = false;
            dtParetoWelfare.RowHeadersVisible = false;

            dtParetoWelfare.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", DataPropertyName = "GameId", Width = 40, Visible = false });
            dtParetoWelfare.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Game Name", DataPropertyName = "GameName", Width = 180 });
            dtParetoWelfare.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "Date", DataPropertyName = "Date", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" } });
            dtParetoWelfare.Columns.Add(new DataGridViewTextBoxColumn { Name = "colResult", HeaderText = "Suggestion", DataPropertyName = "Recommendation", Width = 120 });
        }

        private async Task LoadHistoryAsync(string filter = "")
        {
            try
            {
                var history = await _gameService.GetHistoryAsync(GameType.ParetoWelfare);

                var filtered = string.IsNullOrWhiteSpace(filter)
                    ? history
                    : history.Where(h =>
                        h.GameName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                        h.Recommendation.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();

                dtParetoWelfare.DataSource = filtered.Select(h => new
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
        private async void dtParetoWelfare_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int gameId = (int)dtParetoWelfare.Rows[e.RowIndex].Cells["colId"].Value;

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

            BuildPayoffMatrix();

            AnalysisResultDto result = await _gameService.GetExistingResultAsync(gameId)
                ?? throw new InvalidOperationException("The analysis results could not be loaded.");

            _payoffMatrixRow = result.PayoffMatrixRow;
            _payoffMatrixCol = result.PayoffMatrixCol;

            DisplayResults(result);
        }

        #endregion

        #region Validation

        private bool ValidateStrategyInputs()
        {
            if (numUpDownAStrategyQuantity.Value < 2 || numUpDownBStrategyQuantity.Value < 2)
            {
                MessageBox.Show("At least 2 strategies must be entered for each player.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private bool ValidateFormInputs()
        {
            if (string.IsNullOrWhiteSpace(txtPriceCompetition.Text))
            {
                MessageBox.Show("Game name is required.", "Missing Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Please create the payoff matrix first by clicking the \"Create Matrix\" button.", "Matrix Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
