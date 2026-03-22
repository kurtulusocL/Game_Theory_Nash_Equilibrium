namespace NashGame.FormUI.Forms
{
    partial class DominantStrategyAnalysisForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DominantStrategyAnalysisForm));
            groupBox8 = new GroupBox();
            dtGridDominantHistory = new DataGridView();
            groupBox7 = new GroupBox();
            dtGridDominant = new DataGridView();
            groupBox6 = new GroupBox();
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
            lsbCompanyB = new ListBox();
            lsbCompanyA = new ListBox();
            label15 = new Label();
            label16 = new Label();
            lblDominantB = new Label();
            lblDominantA = new Label();
            label14 = new Label();
            label23 = new Label();
            lblDominanceReport = new Label();
            lblSuggestion = new Label();
            lblDominantType = new Label();
            label24 = new Label();
            label11 = new Label();
            lblMaxWelfare = new Label();
            label10 = new Label();
            label13 = new Label();
            lblParetoAnalyzeResult = new Label();
            label12 = new Label();
            label9 = new Label();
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
            groupBox1 = new GroupBox();
            txtGamerB = new TextBox();
            label4 = new Label();
            txtGamerA = new TextBox();
            label3 = new Label();
            txtDesc = new TextBox();
            label2 = new Label();
            txtGameName = new TextBox();
            label1 = new Label();
            btnPdf = new Button();
            btnClear = new Button();
            btnStart = new Button();
            groupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtGridDominantHistory).BeginInit();
            groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtGridDominant).BeginInit();
            groupBox6.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDownBStrategyQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numUpDownAStrategyQuantity).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(dtGridDominantHistory);
            groupBox8.Location = new Point(12, 12);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(680, 329);
            groupBox8.TabIndex = 20;
            groupBox8.TabStop = false;
            groupBox8.Text = "All Analyze List";
            // 
            // dtGridDominantHistory
            // 
            dtGridDominantHistory.CellBorderStyle = DataGridViewCellBorderStyle.Raised;
            dtGridDominantHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtGridDominantHistory.Location = new Point(6, 26);
            dtGridDominantHistory.Name = "dtGridDominantHistory";
            dtGridDominantHistory.RowHeadersWidth = 51;
            dtGridDominantHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtGridDominantHistory.Size = new Size(660, 297);
            dtGridDominantHistory.TabIndex = 0;
            dtGridDominantHistory.CellClick += dtGridDominantHistory_CellClick;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(dtGridDominant);
            groupBox7.FlatStyle = FlatStyle.Popup;
            groupBox7.Location = new Point(12, 347);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(527, 138);
            groupBox7.TabIndex = 3;
            groupBox7.TabStop = false;
            groupBox7.Text = "ReSet Matrix";
            // 
            // dtGridDominant
            // 
            dtGridDominant.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtGridDominant.Location = new Point(12, 26);
            dtGridDominant.Name = "dtGridDominant";
            dtGridDominant.RowHeadersWidth = 51;
            dtGridDominant.Size = new Size(505, 104);
            dtGridDominant.TabIndex = 0;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(lstHistory);
            groupBox6.Location = new Point(698, 12);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(436, 329);
            groupBox6.TabIndex = 18;
            groupBox6.TabStop = false;
            groupBox6.Text = "History";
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
            groupBox5.Location = new Point(693, 347);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(441, 134);
            groupBox5.TabIndex = 17;
            groupBox5.TabStop = false;
            groupBox5.Text = "Achievement Matrix";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.FlatStyle = FlatStyle.Popup;
            label20.Location = new Point(327, 23);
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
            label19.Location = new Point(208, 23);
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
            lblBeCo.Location = new Point(241, 88);
            lblBeCo.Name = "lblBeCo";
            lblBeCo.Size = new Size(16, 20);
            lblBeCo.TabIndex = 3;
            lblBeCo.Text = "x";
            // 
            // lblBeBe
            // 
            lblBeBe.AutoSize = true;
            lblBeBe.FlatStyle = FlatStyle.Popup;
            lblBeBe.Location = new Point(353, 88);
            lblBeBe.Name = "lblBeBe";
            lblBeBe.Size = new Size(16, 20);
            lblBeBe.TabIndex = 3;
            lblBeBe.Text = "x";
            // 
            // lblCoBe
            // 
            lblCoBe.AutoSize = true;
            lblCoBe.FlatStyle = FlatStyle.Popup;
            lblCoBe.Location = new Point(353, 55);
            lblCoBe.Name = "lblCoBe";
            lblCoBe.Size = new Size(16, 20);
            lblCoBe.TabIndex = 3;
            lblCoBe.Text = "x";
            // 
            // lblCoCo
            // 
            lblCoCo.AutoSize = true;
            lblCoCo.FlatStyle = FlatStyle.Popup;
            lblCoCo.Location = new Point(241, 55);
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
            btnCreateMatrix.Size = new Size(142, 29);
            btnCreateMatrix.TabIndex = 4;
            btnCreateMatrix.Text = "Create Matrix";
            btnCreateMatrix.UseVisualStyleBackColor = true;
            btnCreateMatrix.Click += btnCreateMatrix_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lsbCompanyB);
            groupBox4.Controls.Add(lsbCompanyA);
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(label16);
            groupBox4.Controls.Add(lblDominantB);
            groupBox4.Controls.Add(lblDominantA);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(label23);
            groupBox4.Controls.Add(lblDominanceReport);
            groupBox4.Controls.Add(lblSuggestion);
            groupBox4.Controls.Add(lblDominantType);
            groupBox4.Controls.Add(label24);
            groupBox4.Controls.Add(label11);
            groupBox4.Controls.Add(lblMaxWelfare);
            groupBox4.Controls.Add(label10);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(lblParetoAnalyzeResult);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(label9);
            groupBox4.FlatStyle = FlatStyle.Popup;
            groupBox4.Location = new Point(652, 492);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(762, 269);
            groupBox4.TabIndex = 16;
            groupBox4.TabStop = false;
            groupBox4.Text = "Analyze Results";
            // 
            // lsbCompanyB
            // 
            lsbCompanyB.FormattingEnabled = true;
            lsbCompanyB.Location = new Point(240, 198);
            lsbCompanyB.Name = "lsbCompanyB";
            lsbCompanyB.Size = new Size(232, 64);
            lsbCompanyB.TabIndex = 4;
            // 
            // lsbCompanyA
            // 
            lsbCompanyA.FormattingEnabled = true;
            lsbCompanyA.Location = new Point(6, 198);
            lsbCompanyA.Name = "lsbCompanyA";
            lsbCompanyA.Size = new Size(228, 64);
            lsbCompanyA.TabIndex = 4;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.FlatStyle = FlatStyle.Popup;
            label15.Location = new Point(485, 229);
            label15.Name = "label15";
            label15.Size = new Size(86, 20);
            label15.TabIndex = 3;
            label15.Text = "Suggestion:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.FlatStyle = FlatStyle.Popup;
            label16.Location = new Point(485, 173);
            label16.Name = "label16";
            label16.Size = new Size(52, 20);
            label16.TabIndex = 3;
            label16.Text = "Result:";
            // 
            // lblDominantB
            // 
            lblDominantB.AutoSize = true;
            lblDominantB.FlatStyle = FlatStyle.Popup;
            lblDominantB.Location = new Point(478, 52);
            lblDominantB.Name = "lblDominantB";
            lblDominantB.Size = new Size(16, 20);
            lblDominantB.TabIndex = 3;
            lblDominantB.Text = "x";
            // 
            // lblDominantA
            // 
            lblDominantA.AutoSize = true;
            lblDominantA.FlatStyle = FlatStyle.Popup;
            lblDominantA.Location = new Point(163, 52);
            lblDominantA.Name = "lblDominantA";
            lblDominantA.Size = new Size(16, 20);
            lblDominantA.TabIndex = 3;
            lblDominantA.Text = "x";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.FlatStyle = FlatStyle.Popup;
            label14.Location = new Point(485, 199);
            label14.Name = "label14";
            label14.Size = new Size(95, 20);
            label14.TabIndex = 3;
            label14.Text = "Max Welfare:";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.FlatStyle = FlatStyle.Popup;
            label23.Location = new Point(102, 145);
            label23.Name = "label23";
            label23.Size = new Size(246, 20);
            label23.TabIndex = 3;
            label23.Text = "IESDS Result (Iterative Elemination):";
            // 
            // lblDominanceReport
            // 
            lblDominanceReport.AutoSize = true;
            lblDominanceReport.FlatStyle = FlatStyle.Popup;
            lblDominanceReport.Location = new Point(135, 114);
            lblDominanceReport.Name = "lblDominanceReport";
            lblDominanceReport.Size = new Size(16, 20);
            lblDominanceReport.TabIndex = 3;
            lblDominanceReport.Text = "x";
            // 
            // lblSuggestion
            // 
            lblSuggestion.AutoSize = true;
            lblSuggestion.FlatStyle = FlatStyle.Popup;
            lblSuggestion.Location = new Point(581, 229);
            lblSuggestion.Name = "lblSuggestion";
            lblSuggestion.Size = new Size(16, 20);
            lblSuggestion.TabIndex = 3;
            lblSuggestion.Text = "x";
            // 
            // lblDominantType
            // 
            lblDominantType.AutoSize = true;
            lblDominantType.FlatStyle = FlatStyle.Popup;
            lblDominantType.Location = new Point(135, 82);
            lblDominantType.Name = "lblDominantType";
            lblDominantType.Size = new Size(16, 20);
            lblDominantType.TabIndex = 3;
            lblDominantType.Text = "x";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.FlatStyle = FlatStyle.Popup;
            label24.Location = new Point(7, 114);
            label24.Name = "label24";
            label24.Size = new Size(127, 20);
            label24.TabIndex = 3;
            label24.Text = "Dominant Report:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.FlatStyle = FlatStyle.Popup;
            label11.Location = new Point(322, 52);
            label11.Name = "label11";
            label11.Size = new Size(150, 20);
            label11.TabIndex = 3;
            label11.Text = "Dominant Strategy B:";
            // 
            // lblMaxWelfare
            // 
            lblMaxWelfare.AutoSize = true;
            lblMaxWelfare.FlatStyle = FlatStyle.Popup;
            lblMaxWelfare.Location = new Point(581, 199);
            lblMaxWelfare.Name = "lblMaxWelfare";
            lblMaxWelfare.Size = new Size(16, 20);
            lblMaxWelfare.TabIndex = 3;
            lblMaxWelfare.Text = "x";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.FlatStyle = FlatStyle.Popup;
            label10.Location = new Point(6, 52);
            label10.Name = "label10";
            label10.Size = new Size(151, 20);
            label10.TabIndex = 3;
            label10.Text = "Dominant Strategy A:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.FlatStyle = FlatStyle.Popup;
            label13.Location = new Point(485, 141);
            label13.Name = "label13";
            label13.Size = new Size(149, 20);
            label13.TabIndex = 3;
            label13.Text = "Preto Analyze Report";
            // 
            // lblParetoAnalyzeResult
            // 
            lblParetoAnalyzeResult.AutoSize = true;
            lblParetoAnalyzeResult.FlatStyle = FlatStyle.Popup;
            lblParetoAnalyzeResult.Location = new Point(581, 173);
            lblParetoAnalyzeResult.Name = "lblParetoAnalyzeResult";
            lblParetoAnalyzeResult.Size = new Size(16, 20);
            lblParetoAnalyzeResult.TabIndex = 3;
            lblParetoAnalyzeResult.Text = "x";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.FlatStyle = FlatStyle.Popup;
            label12.Location = new Point(102, 23);
            label12.Name = "label12";
            label12.Size = new Size(235, 20);
            label12.TabIndex = 3;
            label12.Text = "Dominant Strategy Analysis Result";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.FlatStyle = FlatStyle.Popup;
            label9.Location = new Point(6, 82);
            label9.Name = "label9";
            label9.Size = new Size(123, 20);
            label9.TabIndex = 3;
            label9.Text = "Dominance Type:";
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
            // groupBox1
            // 
            groupBox1.Controls.Add(txtGamerB);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtGamerA);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtDesc);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtGameName);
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
            // txtDesc
            // 
            txtDesc.Location = new Point(6, 105);
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(311, 27);
            txtDesc.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Popup;
            label2.Location = new Point(6, 82);
            label2.Name = "label2";
            label2.Size = new Size(85, 20);
            label2.TabIndex = 3;
            label2.Text = "Description";
            // 
            // txtGameName
            // 
            txtGameName.Location = new Point(6, 46);
            txtGameName.Name = "txtGameName";
            txtGameName.Size = new Size(311, 27);
            txtGameName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Location = new Point(6, 23);
            label1.Name = "label1";
            label1.Size = new Size(92, 20);
            label1.TabIndex = 3;
            label1.Text = "Game Name";
            // 
            // btnPdf
            // 
            btnPdf.FlatStyle = FlatStyle.Popup;
            btnPdf.Location = new Point(545, 417);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new Size(142, 29);
            btnPdf.TabIndex = 6;
            btnPdf.Text = "Pdf Export";
            btnPdf.UseVisualStyleBackColor = true;
            btnPdf.Click += btnPdf_Click;
            // 
            // btnClear
            // 
            btnClear.FlatStyle = FlatStyle.Popup;
            btnClear.Location = new Point(545, 452);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(142, 29);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear Form";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnStart
            // 
            btnStart.FlatStyle = FlatStyle.Popup;
            btnStart.Location = new Point(545, 382);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(142, 29);
            btnStart.TabIndex = 5;
            btnStart.Text = "Start Analyze";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // DominantStrategyAnalysisForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1431, 770);
            Controls.Add(groupBox8);
            Controls.Add(groupBox7);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(btnCreateMatrix);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnPdf);
            Controls.Add(btnClear);
            Controls.Add(btnStart);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "DominantStrategyAnalysisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dominant Strategy Analysis Form";
            Load += DominantStrategyAnalysisForm_Load;
            groupBox8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtGridDominantHistory).EndInit();
            groupBox7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtGridDominant).EndInit();
            groupBox6.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDownBStrategyQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numUpDownAStrategyQuantity).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox8;
        private DataGridView dtGridDominantHistory;
        private GroupBox groupBox7;
        private DataGridView dtGridDominant;
        private GroupBox groupBox6;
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
        private Label lblDominantB;
        private Label lblDominantA;
        private Label label15;
        private Label label16;
        private Label label14;
        private Label lblSuggestion;
        private Label lblMaxWelfare;
        private Label lblParetoAnalyzeResult;
        private Label lblDominantType;
        private Label label11;
        private Label label10;
        private Label label13;
        private Label label12;
        private Label label9;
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
        private GroupBox groupBox1;
        private TextBox txtGamerB;
        private Label label4;
        private TextBox txtGamerA;
        private Label label3;
        private TextBox txtDesc;
        private Label label2;
        private TextBox txtGameName;
        private Label label1;
        private Button btnPdf;
        private Button btnClear;
        private Button btnStart;
        private ListBox lsbCompanyB;
        private ListBox lsbCompanyA;
        private Label label23;
        private Label lblDominanceReport;
        private Label label24;
    }
}