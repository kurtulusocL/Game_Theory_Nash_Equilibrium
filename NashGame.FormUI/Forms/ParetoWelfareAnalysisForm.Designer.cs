namespace NashGame.FormUI.Forms
{
    partial class ParetoWelfareAnalysisForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ParetoWelfareAnalysisForm));
            btnClear = new Button();
            lstHistory = new ListBox();
            groupBox5 = new GroupBox();
            label20 = new Label();
            label18 = new Label();
            label21 = new Label();
            label19 = new Label();
            label17 = new Label();
            lblBeCo = new Label();
            lblBeBe = new Label();
            lblCoBe = new Label();
            lblCoCo = new Label();
            btnCreateMatrix = new Button();
            groupBox4 = new GroupBox();
            txtParetoReport = new TextBox();
            label27 = new Label();
            lblParetoOutcome4 = new Label();
            lblParetoOutcome2 = new Label();
            label26 = new Label();
            lblParetoOutcome3 = new Label();
            lblSuggestion = new Label();
            label25 = new Label();
            lblParetoOutcome1 = new Label();
            label22 = new Label();
            label15 = new Label();
            label16 = new Label();
            label14 = new Label();
            lblWelfareValue = new Label();
            label13 = new Label();
            lblMaxWelfare = new Label();
            label10 = new Label();
            lblNashPareto = new Label();
            label12 = new Label();
            lbl54 = new Label();
            groupBox6 = new GroupBox();
            dtGridMatrix = new DataGridView();
            groupBox3 = new GroupBox();
            numUpDownBStrategyQuantity = new NumericUpDown();
            label6 = new Label();
            numUpDownAStrategyQuantity = new NumericUpDown();
            label8 = new Label();
            label7 = new Label();
            label5 = new Label();
            txtBStrategies = new TextBox();
            txtAStrategies = new TextBox();
            groupBox2 = new GroupBox();
            txtSearch = new TextBox();
            groupBox7 = new GroupBox();
            dtParetoWelfare = new DataGridView();
            groupBox8 = new GroupBox();
            groupBox1 = new GroupBox();
            txtGamerB = new TextBox();
            label4 = new Label();
            txtGamerA = new TextBox();
            label3 = new Label();
            txtMixedBalanceTest = new TextBox();
            label2 = new Label();
            txtPriceCompetition = new TextBox();
            label1 = new Label();
            btnPdf = new Button();
            btnStart = new Button();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtGridMatrix).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDownBStrategyQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numUpDownAStrategyQuantity).BeginInit();
            groupBox2.SuspendLayout();
            groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtParetoWelfare).BeginInit();
            groupBox8.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnClear
            // 
            btnClear.FlatStyle = FlatStyle.Popup;
            btnClear.Location = new Point(545, 452);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(198, 29);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear Form";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lstHistory
            // 
            lstHistory.FormattingEnabled = true;
            lstHistory.Location = new Point(6, 26);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(420, 284);
            lstHistory.TabIndex = 0;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(label20);
            groupBox5.Controls.Add(label18);
            groupBox5.Controls.Add(label21);
            groupBox5.Controls.Add(label19);
            groupBox5.Controls.Add(label17);
            groupBox5.Controls.Add(lblBeCo);
            groupBox5.Controls.Add(lblBeBe);
            groupBox5.Controls.Add(lblCoBe);
            groupBox5.Controls.Add(lblCoCo);
            groupBox5.FlatStyle = FlatStyle.Popup;
            groupBox5.Location = new Point(754, 347);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(380, 130);
            groupBox5.TabIndex = 42;
            groupBox5.TabStop = false;
            groupBox5.Text = "Achievement Matrix";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.FlatStyle = FlatStyle.Popup;
            label20.Location = new Point(281, 21);
            label20.Name = "label20";
            label20.Size = new Size(63, 20);
            label20.TabIndex = 3;
            label20.Text = "Betrayal";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.FlatStyle = FlatStyle.Popup;
            label18.Location = new Point(6, 88);
            label18.Name = "label18";
            label18.Size = new Size(63, 20);
            label18.TabIndex = 3;
            label18.Text = "Betrayal";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.FlatStyle = FlatStyle.Popup;
            label21.Location = new Point(16, 21);
            label21.Name = "label21";
            label21.Size = new Size(42, 20);
            label21.TabIndex = 3;
            label21.Text = "A / B";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.FlatStyle = FlatStyle.Popup;
            label19.Location = new Point(162, 21);
            label19.Name = "label19";
            label19.Size = new Size(92, 20);
            label19.TabIndex = 3;
            label19.Text = "Cooperation";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.FlatStyle = FlatStyle.Popup;
            label17.Location = new Point(6, 55);
            label17.Name = "label17";
            label17.Size = new Size(92, 20);
            label17.TabIndex = 3;
            label17.Text = "Cooperation";
            // 
            // lblBeCo
            // 
            lblBeCo.AutoSize = true;
            lblBeCo.FlatStyle = FlatStyle.Popup;
            lblBeCo.Location = new Point(195, 86);
            lblBeCo.Name = "lblBeCo";
            lblBeCo.Size = new Size(16, 20);
            lblBeCo.TabIndex = 3;
            lblBeCo.Text = "x";
            // 
            // lblBeBe
            // 
            lblBeBe.AutoSize = true;
            lblBeBe.FlatStyle = FlatStyle.Popup;
            lblBeBe.Location = new Point(307, 86);
            lblBeBe.Name = "lblBeBe";
            lblBeBe.Size = new Size(16, 20);
            lblBeBe.TabIndex = 3;
            lblBeBe.Text = "x";
            // 
            // lblCoBe
            // 
            lblCoBe.AutoSize = true;
            lblCoBe.FlatStyle = FlatStyle.Popup;
            lblCoBe.Location = new Point(307, 53);
            lblCoBe.Name = "lblCoBe";
            lblCoBe.Size = new Size(16, 20);
            lblCoBe.TabIndex = 3;
            lblCoBe.Text = "x";
            // 
            // lblCoCo
            // 
            lblCoCo.AutoSize = true;
            lblCoCo.FlatStyle = FlatStyle.Popup;
            lblCoCo.Location = new Point(195, 53);
            lblCoCo.Name = "lblCoCo";
            lblCoCo.Size = new Size(16, 20);
            lblCoCo.TabIndex = 3;
            lblCoCo.Text = "x";
            // 
            // btnCreateMatrix
            // 
            btnCreateMatrix.FlatStyle = FlatStyle.Popup;
            btnCreateMatrix.Location = new Point(545, 347);
            btnCreateMatrix.Name = "btnCreateMatrix";
            btnCreateMatrix.Size = new Size(198, 29);
            btnCreateMatrix.TabIndex = 4;
            btnCreateMatrix.Text = "Create Matrix";
            btnCreateMatrix.UseVisualStyleBackColor = true;
            btnCreateMatrix.Click += btnCreateMatrix_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtParetoReport);
            groupBox4.Controls.Add(label27);
            groupBox4.Controls.Add(lblParetoOutcome4);
            groupBox4.Controls.Add(lblParetoOutcome2);
            groupBox4.Controls.Add(label26);
            groupBox4.Controls.Add(lblParetoOutcome3);
            groupBox4.Controls.Add(lblSuggestion);
            groupBox4.Controls.Add(label25);
            groupBox4.Controls.Add(lblParetoOutcome1);
            groupBox4.Controls.Add(label22);
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(label16);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(lblWelfareValue);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(lblMaxWelfare);
            groupBox4.Controls.Add(label10);
            groupBox4.Controls.Add(lblNashPareto);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(lbl54);
            groupBox4.FlatStyle = FlatStyle.Popup;
            groupBox4.Location = new Point(652, 492);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(762, 324);
            groupBox4.TabIndex = 41;
            groupBox4.TabStop = false;
            groupBox4.Text = "Analyze Results";
            // 
            // txtParetoReport
            // 
            txtParetoReport.BackColor = Color.PeachPuff;
            txtParetoReport.Location = new Point(438, 45);
            txtParetoReport.Multiline = true;
            txtParetoReport.Name = "txtParetoReport";
            txtParetoReport.ScrollBars = ScrollBars.Vertical;
            txtParetoReport.Size = new Size(318, 267);
            txtParetoReport.TabIndex = 8;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.FlatStyle = FlatStyle.Popup;
            label27.Location = new Point(6, 146);
            label27.Name = "label27";
            label27.Size = new Size(85, 20);
            label27.TabIndex = 6;
            label27.Text = "Outcome 4:";
            // 
            // lblParetoOutcome4
            // 
            lblParetoOutcome4.AutoSize = true;
            lblParetoOutcome4.FlatStyle = FlatStyle.Popup;
            lblParetoOutcome4.Location = new Point(97, 146);
            lblParetoOutcome4.Name = "lblParetoOutcome4";
            lblParetoOutcome4.Size = new Size(16, 20);
            lblParetoOutcome4.TabIndex = 3;
            lblParetoOutcome4.Text = "x";
            // 
            // lblParetoOutcome2
            // 
            lblParetoOutcome2.AutoSize = true;
            lblParetoOutcome2.FlatStyle = FlatStyle.Popup;
            lblParetoOutcome2.Location = new Point(97, 86);
            lblParetoOutcome2.Name = "lblParetoOutcome2";
            lblParetoOutcome2.Size = new Size(16, 20);
            lblParetoOutcome2.TabIndex = 3;
            lblParetoOutcome2.Text = "x";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.FlatStyle = FlatStyle.Popup;
            label26.Location = new Point(6, 116);
            label26.Name = "label26";
            label26.Size = new Size(85, 20);
            label26.TabIndex = 5;
            label26.Text = "Outcome 3:";
            // 
            // lblParetoOutcome3
            // 
            lblParetoOutcome3.AutoSize = true;
            lblParetoOutcome3.FlatStyle = FlatStyle.Popup;
            lblParetoOutcome3.Location = new Point(97, 116);
            lblParetoOutcome3.Name = "lblParetoOutcome3";
            lblParetoOutcome3.Size = new Size(16, 20);
            lblParetoOutcome3.TabIndex = 3;
            lblParetoOutcome3.Text = "x";
            // 
            // lblSuggestion
            // 
            lblSuggestion.AutoSize = true;
            lblSuggestion.FlatStyle = FlatStyle.Popup;
            lblSuggestion.Location = new Point(107, 292);
            lblSuggestion.Name = "lblSuggestion";
            lblSuggestion.Size = new Size(16, 20);
            lblSuggestion.TabIndex = 3;
            lblSuggestion.Text = "x";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.FlatStyle = FlatStyle.Popup;
            label25.Location = new Point(6, 86);
            label25.Name = "label25";
            label25.Size = new Size(85, 20);
            label25.TabIndex = 6;
            label25.Text = "Outcome 2:";
            // 
            // lblParetoOutcome1
            // 
            lblParetoOutcome1.AutoSize = true;
            lblParetoOutcome1.FlatStyle = FlatStyle.Popup;
            lblParetoOutcome1.Location = new Point(97, 56);
            lblParetoOutcome1.Name = "lblParetoOutcome1";
            lblParetoOutcome1.Size = new Size(16, 20);
            lblParetoOutcome1.TabIndex = 3;
            lblParetoOutcome1.Text = "x";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.FlatStyle = FlatStyle.Popup;
            label22.Location = new Point(6, 56);
            label22.Name = "label22";
            label22.Size = new Size(85, 20);
            label22.TabIndex = 5;
            label22.Text = "Outcome 1:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.FlatStyle = FlatStyle.Popup;
            label15.Location = new Point(6, 262);
            label15.Name = "label15";
            label15.Size = new Size(103, 20);
            label15.TabIndex = 3;
            label15.Text = "Welfare Value:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.FlatStyle = FlatStyle.Popup;
            label16.Location = new Point(6, 201);
            label16.Name = "label16";
            label16.Size = new Size(83, 20);
            label16.TabIndex = 3;
            label16.Text = "Nas Pareto:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.FlatStyle = FlatStyle.Popup;
            label14.Location = new Point(6, 231);
            label14.Name = "label14";
            label14.Size = new Size(95, 20);
            label14.TabIndex = 3;
            label14.Text = "Max Welfare:";
            // 
            // lblWelfareValue
            // 
            lblWelfareValue.AutoSize = true;
            lblWelfareValue.FlatStyle = FlatStyle.Popup;
            lblWelfareValue.Location = new Point(107, 262);
            lblWelfareValue.Name = "lblWelfareValue";
            lblWelfareValue.Size = new Size(16, 20);
            lblWelfareValue.TabIndex = 3;
            lblWelfareValue.Text = "x";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.FlatStyle = FlatStyle.Popup;
            label13.Location = new Point(515, 22);
            label13.Name = "label13";
            label13.Size = new Size(149, 20);
            label13.TabIndex = 3;
            label13.Text = "Preto Analyze Report";
            // 
            // lblMaxWelfare
            // 
            lblMaxWelfare.AutoSize = true;
            lblMaxWelfare.FlatStyle = FlatStyle.Popup;
            lblMaxWelfare.Location = new Point(107, 230);
            lblMaxWelfare.Name = "lblMaxWelfare";
            lblMaxWelfare.Size = new Size(16, 20);
            lblMaxWelfare.TabIndex = 3;
            lblMaxWelfare.Text = "x";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.FlatStyle = FlatStyle.Popup;
            label10.Location = new Point(97, 175);
            label10.Name = "label10";
            label10.Size = new Size(153, 20);
            label10.TabIndex = 3;
            label10.Text = "Social Walfare Report";
            // 
            // lblNashPareto
            // 
            lblNashPareto.AutoSize = true;
            lblNashPareto.FlatStyle = FlatStyle.Popup;
            lblNashPareto.Location = new Point(107, 200);
            lblNashPareto.Name = "lblNashPareto";
            lblNashPareto.Size = new Size(16, 20);
            lblNashPareto.TabIndex = 3;
            lblNashPareto.Text = "x";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.FlatStyle = FlatStyle.Popup;
            label12.Location = new Point(97, 23);
            label12.Name = "label12";
            label12.Size = new Size(180, 20);
            label12.TabIndex = 3;
            label12.Text = "Pareto Optimal Outcomes";
            // 
            // lbl54
            // 
            lbl54.AutoSize = true;
            lbl54.FlatStyle = FlatStyle.Popup;
            lbl54.Location = new Point(6, 292);
            lbl54.Name = "lbl54";
            lbl54.Size = new Size(86, 20);
            lbl54.TabIndex = 3;
            lbl54.Text = "Suggestion:";
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(lstHistory);
            groupBox6.Location = new Point(698, 12);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(436, 329);
            groupBox6.TabIndex = 43;
            groupBox6.TabStop = false;
            groupBox6.Text = "History";
            // 
            // dtGridMatrix
            // 
            dtGridMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtGridMatrix.Location = new Point(12, 26);
            dtGridMatrix.Name = "dtGridMatrix";
            dtGridMatrix.RowHeadersWidth = 51;
            dtGridMatrix.Size = new Size(505, 104);
            dtGridMatrix.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(numUpDownBStrategyQuantity);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(numUpDownAStrategyQuantity);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(txtBStrategies);
            groupBox3.Controls.Add(txtAStrategies);
            groupBox3.FlatStyle = FlatStyle.Popup;
            groupBox3.Location = new Point(350, 492);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(296, 206);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Strategy Setting";
            // 
            // numUpDownBStrategyQuantity
            // 
            numUpDownBStrategyQuantity.Location = new Point(153, 57);
            numUpDownBStrategyQuantity.Name = "numUpDownBStrategyQuantity";
            numUpDownBStrategyQuantity.Size = new Size(109, 27);
            numUpDownBStrategyQuantity.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.FlatStyle = FlatStyle.Popup;
            label6.Location = new Point(153, 34);
            label6.Name = "label6";
            label6.Size = new Size(137, 20);
            label6.TabIndex = 3;
            label6.Text = "B Strategy Quantity";
            // 
            // numUpDownAStrategyQuantity
            // 
            numUpDownAStrategyQuantity.Location = new Point(22, 56);
            numUpDownAStrategyQuantity.Name = "numUpDownAStrategyQuantity";
            numUpDownAStrategyQuantity.Size = new Size(109, 27);
            numUpDownAStrategyQuantity.TabIndex = 0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.FlatStyle = FlatStyle.Popup;
            label8.Location = new Point(6, 145);
            label8.Name = "label8";
            label8.Size = new Size(88, 20);
            label8.TabIndex = 3;
            label8.Text = "B Strategies";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.FlatStyle = FlatStyle.Popup;
            label7.Location = new Point(6, 86);
            label7.Name = "label7";
            label7.Size = new Size(89, 20);
            label7.TabIndex = 3;
            label7.Text = "A Strategies";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.FlatStyle = FlatStyle.Popup;
            label5.Location = new Point(6, 33);
            label5.Name = "label5";
            label5.Size = new Size(138, 20);
            label5.TabIndex = 3;
            label5.Text = "A Strategy Quantity";
            // 
            // txtBStrategies
            // 
            txtBStrategies.Location = new Point(6, 168);
            txtBStrategies.Name = "txtBStrategies";
            txtBStrategies.Size = new Size(242, 27);
            txtBStrategies.TabIndex = 3;
            // 
            // txtAStrategies
            // 
            txtAStrategies.Location = new Point(6, 109);
            txtAStrategies.Name = "txtAStrategies";
            txtAStrategies.Size = new Size(242, 27);
            txtAStrategies.TabIndex = 2;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtSearch);
            groupBox2.FlatStyle = FlatStyle.Popup;
            groupBox2.Location = new Point(350, 704);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(296, 57);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Search Analyze";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(6, 23);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(284, 27);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(dtGridMatrix);
            groupBox7.FlatStyle = FlatStyle.Popup;
            groupBox7.Location = new Point(12, 347);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(527, 138);
            groupBox7.TabIndex = 3;
            groupBox7.TabStop = false;
            groupBox7.Text = "ReSet Matrix";
            // 
            // dtParetoWelfare
            // 
            dtParetoWelfare.CellBorderStyle = DataGridViewCellBorderStyle.Raised;
            dtParetoWelfare.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtParetoWelfare.Location = new Point(6, 26);
            dtParetoWelfare.Name = "dtParetoWelfare";
            dtParetoWelfare.RowHeadersWidth = 51;
            dtParetoWelfare.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtParetoWelfare.Size = new Size(660, 297);
            dtParetoWelfare.TabIndex = 0;
            dtParetoWelfare.CellClick += dtParetoWelfare_CellClick;
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(dtParetoWelfare);
            groupBox8.Location = new Point(12, 12);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(680, 329);
            groupBox8.TabIndex = 45;
            groupBox8.TabStop = false;
            groupBox8.Text = "All Analyze List";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtGamerB);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtGamerA);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtMixedBalanceTest);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtPriceCompetition);
            groupBox1.Controls.Add(label1);
            groupBox1.FlatStyle = FlatStyle.Popup;
            groupBox1.Location = new Point(12, 491);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(332, 263);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Game Information";
            // 
            // txtGamerB
            // 
            txtGamerB.Location = new Point(6, 224);
            txtGamerB.Name = "txtGamerB";
            txtGamerB.Size = new Size(311, 27);
            txtGamerB.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.FlatStyle = FlatStyle.Popup;
            label4.Location = new Point(6, 201);
            label4.Name = "label4";
            label4.Size = new Size(66, 20);
            label4.TabIndex = 3;
            label4.Text = "Gamer B";
            // 
            // txtGamerA
            // 
            txtGamerA.Location = new Point(6, 165);
            txtGamerA.Name = "txtGamerA";
            txtGamerA.Size = new Size(311, 27);
            txtGamerA.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.FlatStyle = FlatStyle.Popup;
            label3.Location = new Point(6, 142);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 3;
            label3.Text = "Gamer A";
            // 
            // txtMixedBalanceTest
            // 
            txtMixedBalanceTest.Location = new Point(6, 105);
            txtMixedBalanceTest.Name = "txtMixedBalanceTest";
            txtMixedBalanceTest.Size = new Size(311, 27);
            txtMixedBalanceTest.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Popup;
            label2.Location = new Point(6, 82);
            label2.Name = "label2";
            label2.Size = new Size(136, 20);
            label2.TabIndex = 3;
            label2.Text = "Pareto Welfare Test";
            // 
            // txtPriceCompetition
            // 
            txtPriceCompetition.Location = new Point(6, 46);
            txtPriceCompetition.Name = "txtPriceCompetition";
            txtPriceCompetition.Size = new Size(311, 27);
            txtPriceCompetition.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Location = new Point(6, 23);
            label1.Name = "label1";
            label1.Size = new Size(128, 20);
            label1.TabIndex = 3;
            label1.Text = "Price Competition";
            // 
            // btnPdf
            // 
            btnPdf.FlatStyle = FlatStyle.Popup;
            btnPdf.Location = new Point(545, 417);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new Size(198, 29);
            btnPdf.TabIndex = 6;
            btnPdf.Text = "Pdf Export";
            btnPdf.UseVisualStyleBackColor = true;
            btnPdf.Click += btnPdf_Click;
            // 
            // btnStart
            // 
            btnStart.FlatStyle = FlatStyle.Popup;
            btnStart.Location = new Point(545, 382);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(198, 29);
            btnStart.TabIndex = 5;
            btnStart.Text = "Start Analyze";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // ParetoWelfareAnalysisForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1425, 828);
            Controls.Add(btnClear);
            Controls.Add(groupBox5);
            Controls.Add(btnCreateMatrix);
            Controls.Add(groupBox4);
            Controls.Add(groupBox6);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox7);
            Controls.Add(groupBox8);
            Controls.Add(groupBox1);
            Controls.Add(btnPdf);
            Controls.Add(btnStart);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "ParetoWelfareAnalysisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pareto Welfare Analysis Form";
            Load += ParetoWelfareAnalysisForm_Load;
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtGridMatrix).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDownBStrategyQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numUpDownAStrategyQuantity).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtParetoWelfare).EndInit();
            groupBox8.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnClear;
        private ListBox lstHistory;
        private GroupBox groupBox5;
        private Label label20;
        private Label label18;
        private Label label21;
        private Label label19;
        private Label label17;
        private Label lblBeCo;
        private Label lblBeBe;
        private Label lblCoBe;
        private Label lblCoCo;
        private Button btnCreateMatrix;
        private GroupBox groupBox4;
        private Label label27;
        private Label lblParetoOutcome4;
        private Label lblParetoOutcome2;
        private Label lblSuggestion;
        private Label label26;
        private Label lblParetoOutcome3;
        private Label label25;
        private Label lblParetoOutcome1;
        private Label label22;
        private Label label15;
        private Label label16;
        private Label label14;
        private Label lbl54;
        private Label lblWelfareValue;
        private Label lblMaxWelfare;
        private Label label10;
        private Label label13;
        private Label lblNashPareto;
        private Label label12;
        private GroupBox groupBox6;
        private DataGridView dtGridMatrix;
        private GroupBox groupBox3;
        private NumericUpDown numUpDownBStrategyQuantity;
        private Label label6;
        private NumericUpDown numUpDownAStrategyQuantity;
        private Label label8;
        private Label label7;
        private Label label5;
        private TextBox txtBStrategies;
        private TextBox txtAStrategies;
        private GroupBox groupBox2;
        private TextBox txtSearch;
        private GroupBox groupBox7;
        private DataGridView dtParetoWelfare;
        private GroupBox groupBox8;
        private GroupBox groupBox1;
        private TextBox txtGamerB;
        private Label label4;
        private TextBox txtGamerA;
        private Label label3;
        private TextBox txtMixedBalanceTest;
        private Label label2;
        private TextBox txtPriceCompetition;
        private Label label1;
        private Button btnPdf;
        private Button btnStart;
        private TextBox txtParetoReport;
    }
}