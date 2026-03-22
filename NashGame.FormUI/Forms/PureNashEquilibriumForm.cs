using System.Data;
using NashGame.Business.Services.Abstract;
using NashGame.Domain.Entities;
using NashGame.FormUI.PdfReport;
using NashGame.Shared.Dtos;
using NashGame.Shared.Enums;

namespace NashGame.FormUI.Forms
{
    public partial class PureNashEquilibriumForm : Form
    {
        private readonly IGameService _gameService;

        private int _rowCount;
        private int _colCount;
        private string[] _rowStrategyNames = Array.Empty<string>();
        private string[] _colStrategyNames = Array.Empty<string>();
        private List<(int Row, int Col)> _nashCells = new();
        public PureNashEquilibriumForm(IGameService gameService)
        {
            InitializeComponent();
            _gameService = gameService;
        }
        private void PureNashEquilibriumForm_Load(object sender, EventArgs e)
        {
            _gameService.InitializeDatabase();
            ConfigureHistoryGrid();
            Clear();
            _ = LoadHistoryAsync();
        }

        private void btnCreateMatrix_Click(object sender, EventArgs e)
        {
            if (!ValidateStrategyInputs()) return;

            _rowCount = (int)numUpDowndAStrategyQuantity.Value;
            _colCount = (int)numUpDowndBStrategyQuantity.Value;
            _rowStrategyNames = ParseStrategyNames(txtAStrategies.Text, _rowCount, "A");
            _colStrategyNames = ParseStrategyNames(txtBStrategies.Text, _colCount, "B");

            _nashCells.Clear();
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

                MessageBox.Show("The analysis is complete and has been saved to the database.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

            using SaveFileDialog dialog = new()
            {
                Title = "Save PDF Report",
                Filter = "PDF File (*.pdf)|*.pdf",
                FileName = $"NashGame_{txtGameName.Text.Trim()}_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
                DefaultExt = "pdf",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            SetUiBusy(true);

            try
            {
                int gameId = await SaveGameToDatabase(rowMatrix, colMatrix);
                AnalysisResultDto result = await _gameService.AnalyzeGameAsync(gameId);

                PdfReportGenerator.GenerateNashReport(result, txtGameName.Text.Trim(), dialog.FileName);

                DisplayResults(result);
                _ = LoadHistoryAsync();

                MessageBox.Show($"PDF Report Created:\n{dialog.FileName}", "PDF Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            dtGridPureNash.SuspendLayout();
            dtGridPureNash.Columns.Clear();
            dtGridPureNash.Rows.Clear();

            ConfigureMatrixGrid();
            AddMatrixColumns();
            AddMatrixRows();

            dtGridPureNash.ResumeLayout();
        }
        private void ConfigureMatrixGrid()
        {
            dtGridPureNash.AllowUserToAddRows = false;
            dtGridPureNash.AllowUserToDeleteRows = false;
            dtGridPureNash.RowHeadersVisible = true;
            dtGridPureNash.RowHeadersWidth = 120;
            dtGridPureNash.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtGridPureNash.ColumnHeadersHeight = 28;
            dtGridPureNash.RowTemplate.Height = 26;

            dtGridPureNash.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtGridPureNash.DefaultCellStyle.Font = new Font("Courier New", 9f);
            dtGridPureNash.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtGridPureNash.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dtGridPureNash.RowHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        }
        private void AddMatrixColumns()
        {
            for (int c = 0; c < _colCount; c++)
            {
                dtGridPureNash.Columns.Add(new DataGridViewTextBoxColumn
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
                int rowIndex = dtGridPureNash.Rows.Add();
                DataGridViewRow row = dtGridPureNash.Rows[rowIndex];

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
                GameType.SingleShot);

            var playerData = new List<(string, string, List<string>)>
            {
                (txtGamerA.Text.Trim(), string.Empty, _rowStrategyNames.ToList()),
                (txtGamerB.Text.Trim(), string.Empty, _colStrategyNames.ToList())
            };

            await _gameService.SavePlayersAsync(gameId, playerData);

            Game game = await _gameService.LoadGameAsync(gameId)
                ?? throw new InvalidOperationException("Game Saved.");

            List<int> rowStrategyIds = game.Players[0].Strategies
                .OrderBy(s => s.OrderIndex).Select(s => s.Id).ToList();

            List<int> colStrategyIds = game.Players[1].Strategies
                .OrderBy(s => s.OrderIndex).Select(s => s.Id).ToList();

            await _gameService.SavePayoffsAsync(
                gameId, rowMatrix, colMatrix, rowStrategyIds, colStrategyIds);

            return gameId;
        }

        #endregion

        #region Display Results

        private void DisplayResults(AnalysisResultDto result)
        {
            DisplayNashResults(result);
            DisplayParetoResults(result);
            DisplayAchievementMatrix(result);
            HighlightNashCells(result);
        }

        private void DisplayNashResults(AnalysisResultDto result)
        {
            if (result.NashEquilibria.Count == 0)
            {
                lblNashEquilibrium.Text = "No pure Nash equilibrium was found";
                lblCompanyAGain.Text = "-";
                lblCompanyBGain.Text = "-";
                return;
            }

            lblNashEquilibrium.Text = string.Join("  |  ",
                result.NashEquilibria.Select(n =>
                    $"({_rowStrategyNames[n.RowIdx]}, {_colStrategyNames[n.ColIdx]})"));

            int r = result.NashEquilibria[0].RowIdx;
            int c = result.NashEquilibria[0].ColIdx;
            lblCompanyAGain.Text = result.PayoffMatrixRow[r, c].ToString("F2");
            lblCompanyBGain.Text = result.PayoffMatrixCol[r, c].ToString("F2");
        }

        private void DisplayParetoResults(AnalysisResultDto result)
        {
            lblParetoAnalyzeResult.Text = result.IsParetoOptimal ? "Pareto-optimal ✓" : "NOT Pareto-optimal";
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

        private void HighlightNashCells(AnalysisResultDto result)
        {
            _nashCells = result.NashEquilibria
                .Select(n => (n.RowIdx, n.ColIdx))
                .ToList();

            foreach (DataGridViewRow row in dtGridPureNash.Rows)
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.BackColor = Color.Empty;
                    cell.Style.ForeColor = Color.Empty;
                    cell.Style.Font = null;
                }

            foreach ((int r, int c) in _nashCells)
            {
                DataGridViewCell cell = dtGridPureNash.Rows[r].Cells[c];
                cell.Style.BackColor = Color.SteelBlue;
                cell.Style.ForeColor = Color.White;
                cell.Style.Font = new Font("Courier New", 9f, FontStyle.Bold);
            }
        }

        #endregion

        #region History

        private async Task LoadHistoryAsync(string filter = "")
        {
            try
            {
                var history = await _gameService.GetHistoryAsync(GameType.SingleShot);

                var filtered = string.IsNullOrWhiteSpace(filter)
                    ? history
                    : history.Where(h =>
                        h.GameName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                        h.Recommendation.Contains(filter, StringComparison.OrdinalIgnoreCase))
                      .ToList();

                dtGridPureNashHistory.DataSource = filtered.Select(h => new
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
                MessageBox.Show($"An error occurred while loading the history:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureHistoryGrid()
        {
            dtGridPureNashHistory.AutoGenerateColumns = false;
            dtGridPureNashHistory.ReadOnly = true;
            dtGridPureNashHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtGridPureNashHistory.MultiSelect = false;
            dtGridPureNashHistory.AllowUserToAddRows = false;
            dtGridPureNashHistory.RowHeadersVisible = false;

            dtGridPureNashHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", DataPropertyName = "GameId", Width = 40, Visible = false });
            dtGridPureNashHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Game Name", DataPropertyName = "GameName", Width = 180 });
            dtGridPureNashHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "Date", DataPropertyName = "Date", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" } });
            dtGridPureNashHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colResult", HeaderText = "Suggestion", DataPropertyName = "Recommendation", Width = 120 });
        }

        #endregion

        #region Validations

        private bool ValidateStrategyInputs()
        {
            if (numUpDowndAStrategyQuantity.Value < 2 || numUpDowndBStrategyQuantity.Value < 2)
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
            if (dtGridPureNash.Columns.Count == 0 || dtGridPureNash.Rows.Count == 0)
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
                    string? raw = dtGridPureNash.Rows[r].Cells[c].Value?.ToString()?.Trim();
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
            dtGridPureNash.CurrentCell = dtGridPureNash.Rows[row].Cells[col];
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
            lblCompanyAGain.Text = "x";
            lblCompanyBGain.Text = "x";
            lblMaxWelfare.Text = "x";
            lblNashEquilibrium.Text = "x";
            lblParetoAnalyzeResult.Text = "x";
            lblSuggestion.Text = "x";
            lblParetoAnalyzeResult.ForeColor = SystemColors.ControlText;
            lblSuggestion.ForeColor = SystemColors.ControlText;
            numUpDowndAStrategyQuantity.Value = 2;
            numUpDowndBStrategyQuantity.Value = 2;
            dtGridPureNash.Columns.Clear();
            dtGridPureNash.Rows.Clear();
            _nashCells = new();
            _rowStrategyNames = Array.Empty<string>();
            _colStrategyNames = Array.Empty<string>();
        }

        #endregion

        private async void dtGridPureNashHistory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int gameId = (int)dtGridPureNashHistory.Rows[e.RowIndex].Cells["colId"].Value;

            Game? game = await _gameService.LoadGameAsync(gameId);
            if (game is null) return;

            txtGameName.Text = game.Name;
            txtDesc.Text = game.Description ?? string.Empty;
            txtGamerA.Text = game.Players[0].Name;
            txtGamerB.Text = game.Players[1].Name;
            txtAStrategies.Text = string.Join(",", game.Players[0].Strategies.OrderBy(s => s.OrderIndex).Select(s => s.Name));
            txtBStrategies.Text = string.Join(",", game.Players[1].Strategies.OrderBy(s => s.OrderIndex).Select(s => s.Name));

            numUpDowndAStrategyQuantity.Value = game.Players[0].Strategies.Count;
            numUpDowndBStrategyQuantity.Value = game.Players[1].Strategies.Count;

            _rowCount = game.Players[0].Strategies.Count;
            _colCount = game.Players[1].Strategies.Count;
            _rowStrategyNames = game.Players[0].Strategies.OrderBy(s => s.OrderIndex).Select(s => s.Name).ToArray();
            _colStrategyNames = game.Players[1].Strategies.OrderBy(s => s.OrderIndex).Select(s => s.Name).ToArray();

            BuildPayoffMatrix();
            AnalysisResultDto result = await _gameService.AnalyzeGameAsync(gameId);

            for (int r = 0; r < _rowCount; r++)
                for (int c = 0; c < _colCount; c++)
                    dtGridPureNash.Rows[r].Cells[c].Value =
                        $"{result.PayoffMatrixRow[r, c]:F0},{result.PayoffMatrixCol[r, c]:F0}";


            DisplayResults(result);
        }
    }
}
