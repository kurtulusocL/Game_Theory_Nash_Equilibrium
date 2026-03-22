using System.Data;
using NashGame.Business.Services.Abstract;
using NashGame.Domain.Entities;
using NashGame.FormUI.PdfReport;
using NashGame.Shared.Dtos;
using NashGame.Shared.Enums;

namespace NashGame.FormUI.Forms
{
    public partial class DominantStrategyAnalysisForm : Form
    {
        private readonly IGameService _gameService;

        private int _rowCount;
        private int _colCount;
        private string[] _rowStrategyNames = Array.Empty<string>();
        private string[] _colStrategyNames = Array.Empty<string>();
        public DominantStrategyAnalysisForm(IGameService gameService)
        {
            InitializeComponent();
            _gameService = gameService;
        }

        private void DominantStrategyAnalysisForm_Load(object sender, EventArgs e)
        {
            lsbCompanyA.Items.Add("── Company A Survivors ──");
            lsbCompanyB.Items.Add("── Company B Survivors ──");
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
                FileName = $"NashGame_Dominant_{txtGameName.Text.Trim()}_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
                DefaultExt = "pdf",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            SetUiBusy(true);

            try
            {
                int gameId = await SaveGameToDatabase(rowMatrix, colMatrix);
                AnalysisResultDto result = await _gameService.AnalyzeGameAsync(gameId);

                PdfReportGenerator.GenerateDominantReport(result, txtGameName.Text.Trim(), dialog.FileName);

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
            dtGridDominant.SuspendLayout();
            dtGridDominant.Columns.Clear();
            dtGridDominant.Rows.Clear();

            ConfigureMatrixGrid();
            AddMatrixColumns();
            AddMatrixRows();

            dtGridDominant.ResumeLayout();
        }

        private void ConfigureMatrixGrid()
        {
            dtGridDominant.AllowUserToAddRows = false;
            dtGridDominant.AllowUserToDeleteRows = false;
            dtGridDominant.RowHeadersVisible = true;
            dtGridDominant.RowHeadersWidth = 120;
            dtGridDominant.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtGridDominant.ColumnHeadersHeight = 28;
            dtGridDominant.RowTemplate.Height = 26;

            dtGridDominant.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtGridDominant.DefaultCellStyle.Font = new Font("Courier New", 9f);
            dtGridDominant.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtGridDominant.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dtGridDominant.RowHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        }

        private void AddMatrixColumns()
        {
            for (int c = 0; c < _colCount; c++)
            {
                dtGridDominant.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = _colStrategyNames[c],
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    Name = $"col_{c}"
                });
            }
        }

        private void AddMatrixRows()
        {
            for (int r = 0; r < _rowCount; r++)
            {
                int rowIndex = dtGridDominant.Rows.Add();
                DataGridViewRow row = dtGridDominant.Rows[rowIndex];

                row.HeaderCell.Value = _rowStrategyNames[r];

                for (int c = 0; c < _colCount; c++)
                    row.Cells[c].Value = "0,0";
            }
        }

        #endregion

        #region Database

        private async Task<int> SaveGameToDatabase(decimal[,] rowMatrix, decimal[,] colMatrix)
        {
            int gameId = await _gameService.CreateGameAsync(
                txtGameName.Text.Trim(),
                string.IsNullOrWhiteSpace(txtDesc.Text) ? null : txtDesc.Text.Trim(),
                GameType.DominantStrategy);

            var playerData = new List<(string, string, List<string>)>
            {
                (txtGamerA.Text.Trim(), string.Empty, _rowStrategyNames.ToList()),
                (txtGamerB.Text.Trim(), string.Empty, _colStrategyNames.ToList())
            };

            await _gameService.SavePlayersAsync(gameId, playerData);

            Game game = await _gameService.LoadGameAsync(gameId)
                ?? throw new InvalidOperationException("Game could not save.");

            List<int> rowStrategyIds = game.Players[0].Strategies.OrderBy(s => s.OrderIndex).Select(s => s.Id).ToList();

            List<int> colStrategyIds = game.Players[1].Strategies.OrderBy(s => s.OrderIndex).Select(s => s.Id).ToList();

            await _gameService.SavePayoffsAsync(gameId, rowMatrix, colMatrix, rowStrategyIds, colStrategyIds);

            return gameId;
        }

        #endregion

        #region Display Results

        private void DisplayResults(AnalysisResultDto result)
        {
            DisplayDominantResults(result);
            DisplayIesdsResults(result);
            DisplayParetoResults(result);
            DisplayAchievementMatrix(result);
            HighlightDominantCells(result);
        }

        private void DisplayDominantResults(AnalysisResultDto result)
        {
            lblDominantA.Text = result.DominantStrategyA ?? "There is no dominant strategy";
            lblDominantB.Text = result.DominantStrategyB ?? "There is no dominant strategy";

            lblDominantA.ForeColor = result.DominantStrategyA is not null ? Color.DarkGreen : Color.DarkRed;
            lblDominantB.ForeColor = result.DominantStrategyB is not null ? Color.DarkGreen : Color.DarkRed;

            lblDominantType.Text = result.DominanceType switch
            {
                "Strict" => "Strict (Strictly Dominant)",
                "Weak" => "Weak (Weakly Dominant)",
                _ => "No dominant strategy found"
            };

            lblDominanceReport.Text = result.HasDominantStrategy
                 ? "A dominant strategy exists for both players."
                : result.DominantStrategyA is not null
                    ? $"A dominant strategy exists only for {txtGamerA.Text.Trim()}."
                    : result.DominantStrategyB is not null
                        ? $"A dominant strategy exists only for {txtGamerB.Text.Trim()}."
                        : "No dominant strategy found for any player.";

            lblDominanceReport.ForeColor = result.HasDominantStrategy
                ? Color.DarkGreen
                : Color.DarkOrange;
        }

        private void DisplayIesdsResults(AnalysisResultDto result)
        {
            lsbCompanyA.Items.Clear();
            lsbCompanyB.Items.Clear();

            if (result.IesdsSurvivingStrategies.TryGetValue("A", out var survivingA))
            {
                foreach (string strategy in survivingA)
                    lsbCompanyA.Items.Add($"✓  {strategy}");

                var eliminatedA = _rowStrategyNames
                    .Where(s => !survivingA.Contains(s))
                    .ToList();

                foreach (string strategy in eliminatedA)
                    lsbCompanyA.Items.Add($"✗  {strategy}  (eleminated)");
            }

            if (result.IesdsSurvivingStrategies.TryGetValue("B", out var survivingB))
            {
                foreach (string strategy in survivingB)
                    lsbCompanyB.Items.Add($"✓  {strategy}");

                var eliminatedB = _colStrategyNames
                    .Where(s => !survivingB.Contains(s))
                    .ToList();

                foreach (string strategy in eliminatedB)
                    lsbCompanyB.Items.Add($"✗  {strategy}  (eleminated)");
            }
        }

        private void DisplayParetoResults(AnalysisResultDto result)
        {
            lblParetoAnalyzeResult.Text = result.IsParetoOptimal ? "Pareto Optimal ✓" : "Pareto Not Optimal";
            lblParetoAnalyzeResult.ForeColor = result.IsParetoOptimal ? Color.DarkGreen : Color.DarkRed;

            lblMaxWelfare.Text = result.ParetoOptimalOutcomes.Count > 0
                ? $"({result.MaxWelfareOutcome.StrategyA}, {result.MaxWelfareOutcome.StrategyB})  →  {result.MaxWelfareValue:F2}"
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

        private void HighlightDominantCells(AnalysisResultDto result)
        {
            foreach (DataGridViewRow row in dtGridDominant.Rows)
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.BackColor = Color.Empty;
                    cell.Style.ForeColor = Color.Empty;
                    cell.Style.Font = null;
                }

            if (result.DominantStrategyA is null && result.DominantStrategyB is null) return;

            int dominantRow = result.DominantStrategyA is not null
                ? Array.IndexOf(_rowStrategyNames, result.DominantStrategyA)
                : -1;

            int dominantCol = result.DominantStrategyB is not null
                ? Array.IndexOf(_colStrategyNames, result.DominantStrategyB)
                : -1;

            for (int r = 0; r < _rowCount; r++)
            {
                for (int c = 0; c < _colCount; c++)
                {
                    bool isDominantIntersection = r == dominantRow && c == dominantCol;
                    bool isDominantRow = r == dominantRow && dominantRow >= 0;
                    bool isDominantCol = c == dominantCol && dominantCol >= 0;

                    if (isDominantIntersection)
                    {
                        dtGridDominant.Rows[r].Cells[c].Style.BackColor = Color.SteelBlue;
                        dtGridDominant.Rows[r].Cells[c].Style.ForeColor = Color.White;
                        dtGridDominant.Rows[r].Cells[c].Style.Font = new Font("Courier New", 9f, FontStyle.Bold);
                    }
                    else if (isDominantRow || isDominantCol)
                    {
                        dtGridDominant.Rows[r].Cells[c].Style.BackColor = Color.LightSteelBlue;
                        dtGridDominant.Rows[r].Cells[c].Style.ForeColor = Color.DarkBlue;
                    }
                }
            }
        }

        #endregion

        #region Clear
        void Clear()
        {
            txtAStrategies.Clear();
            txtBStrategies.Clear();
            txtDesc.Clear();
            txtGameName.Clear();
            txtGamerA.Clear();
            txtGamerB.Clear();
            txtSearch.Clear();
            lblBeBe.Text = "x";
            lblBeCo.Text = "x";
            lblCoBe.Text = "x";
            lblCoCo.Text = "x";
            lblDominantA.Text = "x";
            lblDominantB.Text = "x";
            lblMaxWelfare.Text = "x";
            lblDominantType.Text = "x";
            lblDominanceReport.Text = "x";
            lblParetoAnalyzeResult.Text = "x";
            lblSuggestion.Text = "x";
            lblParetoAnalyzeResult.ForeColor = SystemColors.ControlText;
            lblSuggestion.ForeColor = SystemColors.ControlText;
            lblDominantA.ForeColor = SystemColors.ControlText;
            lblDominantB.ForeColor = SystemColors.ControlText;
            lblDominanceReport.ForeColor = SystemColors.ControlText;
            numUpDownAStrategyQuantity.Value = 2;
            numUpDownBStrategyQuantity.Value = 2;
            dtGridDominant.Columns.Clear();
            dtGridDominant.Rows.Clear();
            lsbCompanyA.Items.Clear();
            lsbCompanyB.Items.Clear();
        }

        #endregion

        #region History

        private void ConfigureHistoryGrid()
        {
            dtGridDominantHistory.AutoGenerateColumns = false;
            dtGridDominantHistory.ReadOnly = true;
            dtGridDominantHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtGridDominantHistory.MultiSelect = false;
            dtGridDominantHistory.AllowUserToAddRows = false;
            dtGridDominantHistory.RowHeadersVisible = false;

            dtGridDominantHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", DataPropertyName = "GameId", Width = 40, Visible = false });
            dtGridDominantHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Game Name", DataPropertyName = "GameName", Width = 180 });
            dtGridDominantHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "Date", DataPropertyName = "Date", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" } });
            dtGridDominantHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colResult", HeaderText = "Suggestion", DataPropertyName = "Recommendation", Width = 120 });
        }

        private async Task LoadHistoryAsync(string filter = "")
        {
            try
            {
                var history = await _gameService.GetHistoryAsync(GameType.DominantStrategy);

                var filtered = string.IsNullOrWhiteSpace(filter)
                    ? history
                    : history.Where(h =>
                        h.GameName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                        h.Recommendation.Contains(filter, StringComparison.OrdinalIgnoreCase))
                      .ToList();

                dtGridDominantHistory.DataSource = filtered.Select(h => new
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

        private async void dtGridDominantHistory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int gameId = (int)dtGridDominantHistory.Rows[e.RowIndex].Cells["colId"].Value;

            Game? game = await _gameService.LoadGameAsync(gameId);
            if (game is null) return;

            txtGameName.Text = game.Name;
            txtDesc.Text = game.Description ?? string.Empty;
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

            AnalysisResultDto result = await _gameService.AnalyzeGameAsync(gameId);

            for (int r = 0; r < _rowCount; r++)
                for (int c = 0; c < _colCount; c++)
                    dtGridDominant.Rows[r].Cells[c].Value =
                    $"{result.PayoffMatrixRow[r, c]:F0},{result.PayoffMatrixCol[r, c]:F0}";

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
            if (string.IsNullOrWhiteSpace(txtGameName.Text))
            {
                MessageBox.Show("Game name is required.", "Missing Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGameName.Focus();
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
            if (dtGridDominant.Columns.Count == 0 || dtGridDominant.Rows.Count == 0)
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
            rowMatrix = new decimal[_rowCount, _colCount];
            colMatrix = new decimal[_rowCount, _colCount];
            for (int r = 0; r < _rowCount; r++)
            {
                for (int c = 0; c < _colCount; c++)
                {
                    string? raw = dtGridDominant.Rows[r].Cells[c].Value?.ToString()?.Trim();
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
            dtGridDominant.CurrentCell = dtGridDominant.Rows[row].Cells[col];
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