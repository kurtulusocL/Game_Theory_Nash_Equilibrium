namespace NashGame.FormUI.Forms
{
    partial class RepeatedGameAnalysisForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RepeatedGameAnalysisForm));
            numUpDownBStrategyQuantity = new NumericUpDown();
            label6 = new Label();
            numDiscountFactor = new NumericUpDown();
            label8 = new Label();
            label7 = new Label();
            label5 = new Label();
            txtBStrategies = new TextBox();
            txtRepeatedReport = new TextBox();
            label27 = new Label();
            lblTitForTat = new Label();
            txtAStrategies = new TextBox();
            groupBox2 = new GroupBox();
            txtSearch = new TextBox();
            lblThresholdA = new Label();
            btnStart = new Button();
            label3 = new Label();
            txtMixedBalanceTest = new TextBox();
            label2 = new Label();
            txtPriceCompetition = new TextBox();
            label1 = new Label();
            label26 = new Label();
            lblThresholdB = new Label();
            label25 = new Label();
            lblCoopSustainable = new Label();
            label22 = new Label();
            label15 = new Label();
            label14 = new Label();
            lblNashPayoffA = new Label();
            label13 = new Label();
            txtGamerB = new TextBox();
            label4 = new Label();
            txtGamerA = new TextBox();
            groupBox8 = new GroupBox();
            dtRepeatedGame = new DataGridView();
            groupBox1 = new GroupBox();
            groupBox7 = new GroupBox();
            dtGridMatrix = new DataGridView();
            lblCoopPayoffB = new Label();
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
            groupBox3 = new GroupBox();
            numUpDownAStrategyQuantity = new NumericUpDown();
            btnCreateMatrix = new Button();
            groupBox4 = new GroupBox();
            lblDiscountFactor = new Label();
            label33 = new Label();
            label12 = new Label();
            label9 = new Label();
            lblDeviationPayoffB = new Label();
            label10 = new Label();
            label31 = new Label();
            lblDeviationPayoffA = new Label();
            label29 = new Label();
            lblNashPayoffB = new Label();
            lbl54 = new Label();
            lblCoopPayoffA = new Label();
            btnPdf = new Button();
            groupBox6 = new GroupBox();
            groupBox9 = new GroupBox();
            label24 = new Label();
            label23 = new Label();
            numCoopColB = new NumericUpDown();
            label11 = new Label();
            numCoopRowA = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numUpDownBStrategyQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiscountFactor).BeginInit();
            groupBox2.SuspendLayout();
            groupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtRepeatedGame).BeginInit();
            groupBox1.SuspendLayout();
            groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtGridMatrix).BeginInit();
            groupBox5.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDownAStrategyQuantity).BeginInit();
            groupBox4.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCoopColB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCoopRowA).BeginInit();
            SuspendLayout();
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
            // numDiscountFactor
            // 
            numDiscountFactor.DecimalPlaces = 2;
            numDiscountFactor.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            numDiscountFactor.Location = new Point(15, 52);
            numDiscountFactor.Maximum = new decimal(new int[] { 99, 0, 0, 131072 });
            numDiscountFactor.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            numDiscountFactor.Name = "numDiscountFactor";
            numDiscountFactor.Size = new Size(109, 27);
            numDiscountFactor.TabIndex = 0;
            numDiscountFactor.Value = new decimal(new int[] { 90, 0, 0, 131072 });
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
            // txtRepeatedReport
            // 
            txtRepeatedReport.BackColor = Color.PeachPuff;
            txtRepeatedReport.Location = new Point(447, 45);
            txtRepeatedReport.Multiline = true;
            txtRepeatedReport.Name = "txtRepeatedReport";
            txtRepeatedReport.ScrollBars = ScrollBars.Vertical;
            txtRepeatedReport.Size = new Size(359, 267);
            txtRepeatedReport.TabIndex = 8;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.FlatStyle = FlatStyle.Popup;
            label27.Location = new Point(6, 146);
            label27.Name = "label27";
            label27.Size = new Size(121, 20);
            label27.TabIndex = 6;
            label27.Text = "Tit-for-Tat Stabil:";
            // 
            // lblTitForTat
            // 
            lblTitForTat.AutoSize = true;
            lblTitForTat.FlatStyle = FlatStyle.Popup;
            lblTitForTat.Location = new Point(180, 146);
            lblTitForTat.Name = "lblTitForTat";
            lblTitForTat.Size = new Size(16, 20);
            lblTitForTat.TabIndex = 3;
            lblTitForTat.Text = "x";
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
            groupBox2.Location = new Point(698, 376);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(296, 57);
            groupBox2.TabIndex = 9;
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
            // lblThresholdA
            // 
            lblThresholdA.AutoSize = true;
            lblThresholdA.FlatStyle = FlatStyle.Popup;
            lblThresholdA.Location = new Point(180, 86);
            lblThresholdA.Name = "lblThresholdA";
            lblThresholdA.Size = new Size(16, 20);
            lblThresholdA.TabIndex = 3;
            lblThresholdA.Text = "x";
            // 
            // btnStart
            // 
            btnStart.FlatStyle = FlatStyle.Popup;
            btnStart.Location = new Point(503, 569);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(143, 29);
            btnStart.TabIndex = 6;
            btnStart.Text = "Start Analyze";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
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
            label2.Size = new Size(146, 20);
            label2.TabIndex = 3;
            label2.Text = "Repeated Game Test";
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
            // label26
            // 
            label26.AutoSize = true;
            label26.FlatStyle = FlatStyle.Popup;
            label26.Location = new Point(6, 116);
            label26.Name = "label26";
            label26.Size = new Size(100, 20);
            label26.TabIndex = 5;
            label26.Text = "Threshold (B):";
            // 
            // lblThresholdB
            // 
            lblThresholdB.AutoSize = true;
            lblThresholdB.FlatStyle = FlatStyle.Popup;
            lblThresholdB.Location = new Point(180, 116);
            lblThresholdB.Name = "lblThresholdB";
            lblThresholdB.Size = new Size(16, 20);
            lblThresholdB.TabIndex = 3;
            lblThresholdB.Text = "x";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.FlatStyle = FlatStyle.Popup;
            label25.Location = new Point(6, 86);
            label25.Name = "label25";
            label25.Size = new Size(101, 20);
            label25.TabIndex = 6;
            label25.Text = "Threshold (A):";
            // 
            // lblCoopSustainable
            // 
            lblCoopSustainable.AutoSize = true;
            lblCoopSustainable.FlatStyle = FlatStyle.Popup;
            lblCoopSustainable.Location = new Point(180, 56);
            lblCoopSustainable.Name = "lblCoopSustainable";
            lblCoopSustainable.Size = new Size(16, 20);
            lblCoopSustainable.TabIndex = 3;
            lblCoopSustainable.Text = "x";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.FlatStyle = FlatStyle.Popup;
            label22.Location = new Point(6, 56);
            label22.Name = "label22";
            label22.Size = new Size(175, 20);
            label22.TabIndex = 5;
            label22.Text = "Cooperation Sustainable:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.FlatStyle = FlatStyle.Popup;
            label15.Location = new Point(6, 262);
            label15.Name = "label15";
            label15.Size = new Size(156, 20);
            label15.TabIndex = 3;
            label15.Text = "Collaboration Gains B:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.FlatStyle = FlatStyle.Popup;
            label14.Location = new Point(6, 231);
            label14.Name = "label14";
            label14.Size = new Size(157, 20);
            label14.TabIndex = 3;
            label14.Text = "Collaboration Gains A:";
            // 
            // lblNashPayoffA
            // 
            lblNashPayoffA.AutoSize = true;
            lblNashPayoffA.FlatStyle = FlatStyle.Popup;
            lblNashPayoffA.Location = new Point(165, 292);
            lblNashPayoffA.Name = "lblNashPayoffA";
            lblNashPayoffA.Size = new Size(16, 20);
            lblNashPayoffA.TabIndex = 3;
            lblNashPayoffA.Text = "x";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.FlatStyle = FlatStyle.Popup;
            label13.Location = new Point(507, 22);
            label13.Name = "label13";
            label13.Size = new Size(221, 20);
            label13.TabIndex = 3;
            label13.Text = "Repeated Game Analyze Report";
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
            // groupBox8
            // 
            groupBox8.Controls.Add(dtRepeatedGame);
            groupBox8.Location = new Point(12, 12);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(680, 329);
            groupBox8.TabIndex = 57;
            groupBox8.TabStop = false;
            groupBox8.Text = "All Analyze List";
            // 
            // dtRepeatedGame
            // 
            dtRepeatedGame.CellBorderStyle = DataGridViewCellBorderStyle.Raised;
            dtRepeatedGame.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtRepeatedGame.Location = new Point(6, 26);
            dtRepeatedGame.Name = "dtRepeatedGame";
            dtRepeatedGame.RowHeadersWidth = 51;
            dtRepeatedGame.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtRepeatedGame.Size = new Size(660, 297);
            dtRepeatedGame.TabIndex = 0;
            dtRepeatedGame.CellClick += dtRepeatedGame_CellClick;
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
            groupBox1.Location = new Point(12, 349);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(332, 263);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Game Information";
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(dtGridMatrix);
            groupBox7.FlatStyle = FlatStyle.Popup;
            groupBox7.Location = new Point(12, 617);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(534, 125);
            groupBox7.TabIndex = 4;
            groupBox7.TabStop = false;
            groupBox7.Text = "ReSet Matrix";
            // 
            // dtGridMatrix
            // 
            dtGridMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtGridMatrix.Location = new Point(12, 26);
            dtGridMatrix.Name = "dtGridMatrix";
            dtGridMatrix.RowHeadersWidth = 51;
            dtGridMatrix.Size = new Size(505, 89);
            dtGridMatrix.TabIndex = 0;
            // 
            // lblCoopPayoffB
            // 
            lblCoopPayoffB.AutoSize = true;
            lblCoopPayoffB.FlatStyle = FlatStyle.Popup;
            lblCoopPayoffB.Location = new Point(165, 262);
            lblCoopPayoffB.Name = "lblCoopPayoffB";
            lblCoopPayoffB.Size = new Size(16, 20);
            lblCoopPayoffB.TabIndex = 3;
            lblCoopPayoffB.Text = "x";
            // 
            // btnClear
            // 
            btnClear.FlatStyle = FlatStyle.Popup;
            btnClear.Location = new Point(1140, 60);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(326, 29);
            btnClear.TabIndex = 8;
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
            groupBox5.Location = new Point(1093, 348);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(373, 138);
            groupBox5.TabIndex = 54;
            groupBox5.TabStop = false;
            groupBox5.Text = "Achievement Matrix";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.FlatStyle = FlatStyle.Popup;
            label20.Location = new Point(288, 21);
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
            label19.Location = new Point(169, 21);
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
            lblBeCo.Location = new Point(202, 86);
            lblBeCo.Name = "lblBeCo";
            lblBeCo.Size = new Size(16, 20);
            lblBeCo.TabIndex = 3;
            lblBeCo.Text = "x";
            // 
            // lblBeBe
            // 
            lblBeBe.AutoSize = true;
            lblBeBe.FlatStyle = FlatStyle.Popup;
            lblBeBe.Location = new Point(314, 86);
            lblBeBe.Name = "lblBeBe";
            lblBeBe.Size = new Size(16, 20);
            lblBeBe.TabIndex = 3;
            lblBeBe.Text = "x";
            // 
            // lblCoBe
            // 
            lblCoBe.AutoSize = true;
            lblCoBe.FlatStyle = FlatStyle.Popup;
            lblCoBe.Location = new Point(314, 53);
            lblCoBe.Name = "lblCoBe";
            lblCoBe.Size = new Size(16, 20);
            lblCoBe.TabIndex = 3;
            lblCoBe.Text = "x";
            // 
            // lblCoCo
            // 
            lblCoCo.AutoSize = true;
            lblCoCo.FlatStyle = FlatStyle.Popup;
            lblCoCo.Location = new Point(202, 53);
            lblCoCo.Name = "lblCoCo";
            lblCoCo.Size = new Size(16, 20);
            lblCoCo.TabIndex = 3;
            lblCoCo.Text = "x";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(numUpDownBStrategyQuantity);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(numUpDownAStrategyQuantity);
            groupBox3.Controls.Add(txtBStrategies);
            groupBox3.Controls.Add(txtAStrategies);
            groupBox3.FlatStyle = FlatStyle.Popup;
            groupBox3.Location = new Point(350, 349);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(296, 206);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Strategy Setting";
            // 
            // numUpDownAStrategyQuantity
            // 
            numUpDownAStrategyQuantity.Location = new Point(6, 57);
            numUpDownAStrategyQuantity.Name = "numUpDownAStrategyQuantity";
            numUpDownAStrategyQuantity.Size = new Size(109, 27);
            numUpDownAStrategyQuantity.TabIndex = 0;
            // 
            // btnCreateMatrix
            // 
            btnCreateMatrix.FlatStyle = FlatStyle.Popup;
            btnCreateMatrix.Location = new Point(350, 569);
            btnCreateMatrix.Name = "btnCreateMatrix";
            btnCreateMatrix.Size = new Size(144, 29);
            btnCreateMatrix.TabIndex = 5;
            btnCreateMatrix.Text = "Create Matrix";
            btnCreateMatrix.UseVisualStyleBackColor = true;
            btnCreateMatrix.Click += btnCreateMatrix_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtRepeatedReport);
            groupBox4.Controls.Add(label27);
            groupBox4.Controls.Add(lblDiscountFactor);
            groupBox4.Controls.Add(lblTitForTat);
            groupBox4.Controls.Add(lblThresholdA);
            groupBox4.Controls.Add(label26);
            groupBox4.Controls.Add(lblThresholdB);
            groupBox4.Controls.Add(label25);
            groupBox4.Controls.Add(lblCoopSustainable);
            groupBox4.Controls.Add(label22);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(label33);
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(label9);
            groupBox4.Controls.Add(lblDeviationPayoffB);
            groupBox4.Controls.Add(lblNashPayoffA);
            groupBox4.Controls.Add(label10);
            groupBox4.Controls.Add(label31);
            groupBox4.Controls.Add(lblDeviationPayoffA);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(label29);
            groupBox4.Controls.Add(lblCoopPayoffB);
            groupBox4.Controls.Add(lblNashPayoffB);
            groupBox4.Controls.Add(lbl54);
            groupBox4.Controls.Add(lblCoopPayoffA);
            groupBox4.FlatStyle = FlatStyle.Popup;
            groupBox4.Location = new Point(652, 492);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(814, 324);
            groupBox4.TabIndex = 53;
            groupBox4.TabStop = false;
            groupBox4.Text = "Analyze Results";
            // 
            // lblDiscountFactor
            // 
            lblDiscountFactor.AutoSize = true;
            lblDiscountFactor.FlatStyle = FlatStyle.Popup;
            lblDiscountFactor.Location = new Point(180, 176);
            lblDiscountFactor.Name = "lblDiscountFactor";
            lblDiscountFactor.Size = new Size(16, 20);
            lblDiscountFactor.TabIndex = 3;
            lblDiscountFactor.Text = "x";
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.FlatStyle = FlatStyle.Popup;
            label33.Location = new Point(231, 262);
            label33.Name = "label33";
            label33.Size = new Size(124, 20);
            label33.TabIndex = 3;
            label33.Text = "Deviation Gain A:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.FlatStyle = FlatStyle.Popup;
            label12.Location = new Point(97, 23);
            label12.Name = "label12";
            label12.Size = new Size(99, 20);
            label12.TabIndex = 3;
            label12.Text = "Folk Theorem";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.FlatStyle = FlatStyle.Popup;
            label9.Location = new Point(6, 175);
            label9.Name = "label9";
            label9.Size = new Size(114, 20);
            label9.TabIndex = 5;
            label9.Text = "Discount Factor:";
            // 
            // lblDeviationPayoffB
            // 
            lblDeviationPayoffB.AutoSize = true;
            lblDeviationPayoffB.FlatStyle = FlatStyle.Popup;
            lblDeviationPayoffB.Location = new Point(361, 292);
            lblDeviationPayoffB.Name = "lblDeviationPayoffB";
            lblDeviationPayoffB.Size = new Size(16, 20);
            lblDeviationPayoffB.TabIndex = 3;
            lblDeviationPayoffB.Text = "x";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.FlatStyle = FlatStyle.Popup;
            label10.Location = new Point(124, 200);
            label10.Name = "label10";
            label10.Size = new Size(134, 20);
            label10.TabIndex = 3;
            label10.Text = "Payoff Comparison";
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.FlatStyle = FlatStyle.Popup;
            label31.Location = new Point(231, 231);
            label31.Name = "label31";
            label31.Size = new Size(92, 20);
            label31.TabIndex = 3;
            label31.Text = "Nash Gain B:";
            // 
            // lblDeviationPayoffA
            // 
            lblDeviationPayoffA.AutoSize = true;
            lblDeviationPayoffA.FlatStyle = FlatStyle.Popup;
            lblDeviationPayoffA.Location = new Point(361, 262);
            lblDeviationPayoffA.Name = "lblDeviationPayoffA";
            lblDeviationPayoffA.Size = new Size(16, 20);
            lblDeviationPayoffA.TabIndex = 3;
            lblDeviationPayoffA.Text = "x";
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.FlatStyle = FlatStyle.Popup;
            label29.Location = new Point(231, 292);
            label29.Name = "label29";
            label29.Size = new Size(123, 20);
            label29.TabIndex = 3;
            label29.Text = "Deviation Gain B:";
            // 
            // lblNashPayoffB
            // 
            lblNashPayoffB.AutoSize = true;
            lblNashPayoffB.FlatStyle = FlatStyle.Popup;
            lblNashPayoffB.Location = new Point(361, 230);
            lblNashPayoffB.Name = "lblNashPayoffB";
            lblNashPayoffB.Size = new Size(16, 20);
            lblNashPayoffB.TabIndex = 3;
            lblNashPayoffB.Text = "x";
            // 
            // lbl54
            // 
            lbl54.AutoSize = true;
            lbl54.FlatStyle = FlatStyle.Popup;
            lbl54.Location = new Point(6, 292);
            lbl54.Name = "lbl54";
            lbl54.Size = new Size(93, 20);
            lbl54.TabIndex = 3;
            lbl54.Text = "Nash Gain A:";
            // 
            // lblCoopPayoffA
            // 
            lblCoopPayoffA.AutoSize = true;
            lblCoopPayoffA.FlatStyle = FlatStyle.Popup;
            lblCoopPayoffA.Location = new Point(165, 230);
            lblCoopPayoffA.Name = "lblCoopPayoffA";
            lblCoopPayoffA.Size = new Size(16, 20);
            lblCoopPayoffA.TabIndex = 3;
            lblCoopPayoffA.Text = "x";
            // 
            // btnPdf
            // 
            btnPdf.FlatStyle = FlatStyle.Popup;
            btnPdf.Location = new Point(1140, 22);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new Size(326, 32);
            btnPdf.TabIndex = 7;
            btnPdf.Text = "Pdf Export";
            btnPdf.UseVisualStyleBackColor = true;
            btnPdf.Click += btnPdf_Click;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(lstHistory);
            groupBox6.Location = new Point(698, 12);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(436, 329);
            groupBox6.TabIndex = 55;
            groupBox6.TabStop = false;
            groupBox6.Text = "History";
            // 
            // groupBox9
            // 
            groupBox9.Controls.Add(label24);
            groupBox9.Controls.Add(label23);
            groupBox9.Controls.Add(numCoopColB);
            groupBox9.Controls.Add(label11);
            groupBox9.Controls.Add(numCoopRowA);
            groupBox9.Controls.Add(numDiscountFactor);
            groupBox9.FlatStyle = FlatStyle.Popup;
            groupBox9.Location = new Point(12, 748);
            groupBox9.Name = "groupBox9";
            groupBox9.Size = new Size(534, 88);
            groupBox9.TabIndex = 3;
            groupBox9.TabStop = false;
            groupBox9.Text = "Repeated Game Settings";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.FlatStyle = FlatStyle.Popup;
            label24.Location = new Point(350, 26);
            label24.Name = "label24";
            label24.Size = new Size(181, 20);
            label24.TabIndex = 5;
            label24.Text = "Collaboration Column (B):";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.FlatStyle = FlatStyle.Popup;
            label23.Location = new Point(184, 26);
            label23.Name = "label23";
            label23.Size = new Size(160, 20);
            label23.TabIndex = 5;
            label23.Text = "Collaboration Row (A):";
            // 
            // numCoopColB
            // 
            numCoopColB.Location = new Point(362, 49);
            numCoopColB.Name = "numCoopColB";
            numCoopColB.Size = new Size(109, 27);
            numCoopColB.TabIndex = 2;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.FlatStyle = FlatStyle.Popup;
            label11.Location = new Point(6, 26);
            label11.Name = "label11";
            label11.Size = new Size(172, 20);
            label11.TabIndex = 5;
            label11.Text = "Discount Factor (0.0-1.0):";
            // 
            // numCoopRowA
            // 
            numCoopRowA.Location = new Point(193, 50);
            numCoopRowA.Name = "numCoopRowA";
            numCoopRowA.Size = new Size(109, 27);
            numCoopRowA.TabIndex = 1;
            // 
            // RepeatedGameAnalysisForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1478, 847);
            Controls.Add(groupBox9);
            Controls.Add(groupBox2);
            Controls.Add(btnStart);
            Controls.Add(groupBox8);
            Controls.Add(groupBox1);
            Controls.Add(groupBox7);
            Controls.Add(btnClear);
            Controls.Add(groupBox5);
            Controls.Add(groupBox3);
            Controls.Add(btnCreateMatrix);
            Controls.Add(groupBox4);
            Controls.Add(btnPdf);
            Controls.Add(groupBox6);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "RepeatedGameAnalysisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Repeated Game Analysis Form";
            Load += RepeatedGameAnalysisForm_Load;
            ((System.ComponentModel.ISupportInitialize)numUpDownBStrategyQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiscountFactor).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtRepeatedGame).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtGridMatrix).EndInit();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDownAStrategyQuantity).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox9.ResumeLayout(false);
            groupBox9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCoopColB).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCoopRowA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private NumericUpDown numUpDownBStrategyQuantity;
        private Label label6;
        private NumericUpDown numDiscountFactor;
        private Label label8;
        private Label label7;
        private Label label5;
        private TextBox txtBStrategies;
        private TextBox txtRepeatedReport;
        private Label label27;
        private Label lblTitForTat;
        private TextBox txtAStrategies;
        private GroupBox groupBox2;
        private TextBox txtSearch;
        private Label lblThresholdA;
        private Button btnStart;
        private Label label3;
        private TextBox txtMixedBalanceTest;
        private Label label2;
        private TextBox txtPriceCompetition;
        private Label label1;
        private Label label26;
        private Label lblThresholdB;
        private Label label25;
        private Label lblCoopSustainable;
        private Label label22;
        private Label label15;
        private Label label14;
        private Label lblNashPayoffA;
        private Label label13;
        private TextBox txtGamerB;
        private Label label4;
        private TextBox txtGamerA;
        private GroupBox groupBox8;
        private DataGridView dtRepeatedGame;
        private GroupBox groupBox1;
        private GroupBox groupBox7;
        private DataGridView dtGridMatrix;
        private Label lblCoopPayoffB;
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
        private GroupBox groupBox3;
        private Button btnCreateMatrix;
        private GroupBox groupBox4;
        private Label label10;
        private Label lblCoopPayoffA;
        private Label label12;
        private Label lbl54;
        private Button btnPdf;
        private GroupBox groupBox6;
        private GroupBox groupBox9;
        private Label label11;
        private Label label9;
        private Label label23;
        private Label label24;
        private NumericUpDown numCoopColB;
        private NumericUpDown numCoopRowA;
        private NumericUpDown numUpDownAStrategyQuantity;
        private Label lblDiscountFactor;
        private Label label33;
        private Label lblDeviationPayoffB;
        private Label label31;
        private Label lblDeviationPayoffA;
        private Label label29;
        private Label lblNashPayoffB;
    }
}