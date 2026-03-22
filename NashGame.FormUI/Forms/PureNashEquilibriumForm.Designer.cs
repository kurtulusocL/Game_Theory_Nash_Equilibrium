namespace NashGame.FormUI.Forms
{
    partial class PureNashEquilibriumForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PureNashEquilibriumForm));
            dtGridPureNash = new DataGridView();
            btnStart = new Button();
            groupBox1 = new GroupBox();
            txtGamerB = new TextBox();
            label4 = new Label();
            txtGamerA = new TextBox();
            label3 = new Label();
            txtDesc = new TextBox();
            label2 = new Label();
            txtGameName = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            txtSearch = new TextBox();
            btnClear = new Button();
            groupBox3 = new GroupBox();
            numUpDowndBStrategyQuantity = new NumericUpDown();
            label6 = new Label();
            numUpDowndAStrategyQuantity = new NumericUpDown();
            label8 = new Label();
            label7 = new Label();
            label5 = new Label();
            txtBStrategies = new TextBox();
            txtAStrategies = new TextBox();
            btnCreateMatrix = new Button();
            groupBox4 = new GroupBox();
            lblCompanyBGain = new Label();
            lblCompanyAGain = new Label();
            label15 = new Label();
            label16 = new Label();
            label14 = new Label();
            lblSuggestion = new Label();
            lblMaxWelfare = new Label();
            lblParetoAnalyzeResult = new Label();
            lblNashEquilibrium = new Label();
            label11 = new Label();
            label10 = new Label();
            label13 = new Label();
            label12 = new Label();
            label9 = new Label();
            btnPdf = new Button();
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
            groupBox6 = new GroupBox();
            lstHistory = new ListBox();
            groupBox7 = new GroupBox();
            groupBox8 = new GroupBox();
            dtGridPureNashHistory = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dtGridPureNash).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDowndBStrategyQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numUpDowndAStrategyQuantity).BeginInit();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtGridPureNashHistory).BeginInit();
            SuspendLayout();
            // 
            // dtGridPureNash
            // 
            dtGridPureNash.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtGridPureNash.Location = new Point(12, 26);
            dtGridPureNash.Name = "dtGridPureNash";
            dtGridPureNash.RowHeadersWidth = 51;
            dtGridPureNash.Size = new Size(505, 104);
            dtGridPureNash.TabIndex = 0;
            // 
            // btnStart
            // 
            btnStart.FlatStyle = FlatStyle.Popup;
            btnStart.Location = new Point(545, 386);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(142, 29);
            btnStart.TabIndex = 5;
            btnStart.Text = "Start Analyze";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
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
            // btnClear
            // 
            btnClear.FlatStyle = FlatStyle.Popup;
            btnClear.Location = new Point(545, 456);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(142, 29);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear Form";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(numUpDowndBStrategyQuantity);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(numUpDowndAStrategyQuantity);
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
            // numUpDowndBStrategyQuantity
            // 
            numUpDowndBStrategyQuantity.Location = new Point(153, 57);
            numUpDowndBStrategyQuantity.Name = "numUpDowndBStrategyQuantity";
            numUpDowndBStrategyQuantity.Size = new Size(109, 27);
            numUpDowndBStrategyQuantity.TabIndex = 1;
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
            // numUpDowndAStrategyQuantity
            // 
            numUpDowndAStrategyQuantity.Location = new Point(22, 56);
            numUpDowndAStrategyQuantity.Name = "numUpDowndAStrategyQuantity";
            numUpDowndAStrategyQuantity.Size = new Size(109, 27);
            numUpDowndAStrategyQuantity.TabIndex = 0;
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
            // btnCreateMatrix
            // 
            btnCreateMatrix.FlatStyle = FlatStyle.Popup;
            btnCreateMatrix.Location = new Point(545, 351);
            btnCreateMatrix.Name = "btnCreateMatrix";
            btnCreateMatrix.Size = new Size(142, 29);
            btnCreateMatrix.TabIndex = 4;
            btnCreateMatrix.Text = "Create Matrix";
            btnCreateMatrix.UseVisualStyleBackColor = true;
            btnCreateMatrix.Click += btnCreateMatrix_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lblCompanyBGain);
            groupBox4.Controls.Add(lblCompanyAGain);
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(label16);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(lblSuggestion);
            groupBox4.Controls.Add(lblMaxWelfare);
            groupBox4.Controls.Add(lblParetoAnalyzeResult);
            groupBox4.Controls.Add(lblNashEquilibrium);
            groupBox4.Controls.Add(label11);
            groupBox4.Controls.Add(label10);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(label9);
            groupBox4.FlatStyle = FlatStyle.Popup;
            groupBox4.Location = new Point(652, 492);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(482, 269);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            groupBox4.Text = "Analyze Results";
            // 
            // lblCompanyBGain
            // 
            lblCompanyBGain.AutoSize = true;
            lblCompanyBGain.FlatStyle = FlatStyle.Popup;
            lblCompanyBGain.Location = new Point(134, 125);
            lblCompanyBGain.Name = "lblCompanyBGain";
            lblCompanyBGain.Size = new Size(16, 20);
            lblCompanyBGain.TabIndex = 3;
            lblCompanyBGain.Text = "x";
            // 
            // lblCompanyAGain
            // 
            lblCompanyAGain.AutoSize = true;
            lblCompanyAGain.FlatStyle = FlatStyle.Popup;
            lblCompanyAGain.Location = new Point(137, 89);
            lblCompanyAGain.Name = "lblCompanyAGain";
            lblCompanyAGain.Size = new Size(16, 20);
            lblCompanyAGain.TabIndex = 3;
            lblCompanyAGain.Text = "x";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.FlatStyle = FlatStyle.Popup;
            label15.Location = new Point(6, 242);
            label15.Name = "label15";
            label15.Size = new Size(86, 20);
            label15.TabIndex = 3;
            label15.Text = "Suggestion:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.FlatStyle = FlatStyle.Popup;
            label16.Location = new Point(6, 186);
            label16.Name = "label16";
            label16.Size = new Size(52, 20);
            label16.TabIndex = 3;
            label16.Text = "Result:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.FlatStyle = FlatStyle.Popup;
            label14.Location = new Point(6, 212);
            label14.Name = "label14";
            label14.Size = new Size(95, 20);
            label14.TabIndex = 3;
            label14.Text = "Max Welfare:";
            // 
            // lblSuggestion
            // 
            lblSuggestion.AutoSize = true;
            lblSuggestion.FlatStyle = FlatStyle.Popup;
            lblSuggestion.Location = new Point(102, 242);
            lblSuggestion.Name = "lblSuggestion";
            lblSuggestion.Size = new Size(16, 20);
            lblSuggestion.TabIndex = 3;
            lblSuggestion.Text = "x";
            // 
            // lblMaxWelfare
            // 
            lblMaxWelfare.AutoSize = true;
            lblMaxWelfare.FlatStyle = FlatStyle.Popup;
            lblMaxWelfare.Location = new Point(102, 212);
            lblMaxWelfare.Name = "lblMaxWelfare";
            lblMaxWelfare.Size = new Size(16, 20);
            lblMaxWelfare.TabIndex = 3;
            lblMaxWelfare.Text = "x";
            // 
            // lblParetoAnalyzeResult
            // 
            lblParetoAnalyzeResult.AutoSize = true;
            lblParetoAnalyzeResult.FlatStyle = FlatStyle.Popup;
            lblParetoAnalyzeResult.Location = new Point(102, 186);
            lblParetoAnalyzeResult.Name = "lblParetoAnalyzeResult";
            lblParetoAnalyzeResult.Size = new Size(16, 20);
            lblParetoAnalyzeResult.TabIndex = 3;
            lblParetoAnalyzeResult.Text = "x";
            // 
            // lblNashEquilibrium
            // 
            lblNashEquilibrium.AutoSize = true;
            lblNashEquilibrium.FlatStyle = FlatStyle.Popup;
            lblNashEquilibrium.Location = new Point(137, 56);
            lblNashEquilibrium.Name = "lblNashEquilibrium";
            lblNashEquilibrium.Size = new Size(16, 20);
            lblNashEquilibrium.TabIndex = 3;
            lblNashEquilibrium.Text = "x";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.FlatStyle = FlatStyle.Popup;
            label11.Location = new Point(6, 125);
            label11.Name = "label11";
            label11.Size = new Size(122, 20);
            label11.TabIndex = 3;
            label11.Text = "Company B Gain:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.FlatStyle = FlatStyle.Popup;
            label10.Location = new Point(6, 89);
            label10.Name = "label10";
            label10.Size = new Size(123, 20);
            label10.TabIndex = 3;
            label10.Text = "Company A Gain:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.FlatStyle = FlatStyle.Popup;
            label13.Location = new Point(102, 156);
            label13.Name = "label13";
            label13.Size = new Size(151, 20);
            label13.TabIndex = 3;
            label13.Text = "Pareto Analyze Result";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.FlatStyle = FlatStyle.Popup;
            label12.Location = new Point(102, 33);
            label12.Name = "label12";
            label12.Size = new Size(255, 20);
            label12.TabIndex = 3;
            label12.Text = "Pure Nash Equilibrium Analyze Result";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.FlatStyle = FlatStyle.Popup;
            label9.Location = new Point(6, 56);
            label9.Name = "label9";
            label9.Size = new Size(125, 20);
            label9.TabIndex = 3;
            label9.Text = "Nash Equilibrium:";
            // 
            // btnPdf
            // 
            btnPdf.FlatStyle = FlatStyle.Popup;
            btnPdf.Location = new Point(545, 421);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new Size(142, 29);
            btnPdf.TabIndex = 6;
            btnPdf.Text = "Pdf Export";
            btnPdf.UseVisualStyleBackColor = true;
            btnPdf.Click += btnPdf_Click;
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
            groupBox5.Size = new Size(441, 130);
            groupBox5.TabIndex = 5;
            groupBox5.TabStop = false;
            groupBox5.Text = "Achievement Matrix";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.FlatStyle = FlatStyle.Popup;
            label20.Location = new Point(311, 21);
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
            label19.Location = new Point(192, 21);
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
            lblBeCo.Location = new Point(225, 86);
            lblBeCo.Name = "lblBeCo";
            lblBeCo.Size = new Size(16, 20);
            lblBeCo.TabIndex = 3;
            lblBeCo.Text = "x";
            // 
            // lblBeBe
            // 
            lblBeBe.AutoSize = true;
            lblBeBe.FlatStyle = FlatStyle.Popup;
            lblBeBe.Location = new Point(337, 86);
            lblBeBe.Name = "lblBeBe";
            lblBeBe.Size = new Size(16, 20);
            lblBeBe.TabIndex = 3;
            lblBeBe.Text = "x";
            // 
            // lblCoBe
            // 
            lblCoBe.AutoSize = true;
            lblCoBe.FlatStyle = FlatStyle.Popup;
            lblCoBe.Location = new Point(337, 53);
            lblCoBe.Name = "lblCoBe";
            lblCoBe.Size = new Size(16, 20);
            lblCoBe.TabIndex = 3;
            lblCoBe.Text = "x";
            // 
            // lblCoCo
            // 
            lblCoCo.AutoSize = true;
            lblCoCo.FlatStyle = FlatStyle.Popup;
            lblCoCo.Location = new Point(225, 53);
            lblCoCo.Name = "lblCoCo";
            lblCoCo.Size = new Size(16, 20);
            lblCoCo.TabIndex = 3;
            lblCoCo.Text = "x";
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(lstHistory);
            groupBox6.Location = new Point(698, 12);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(436, 329);
            groupBox6.TabIndex = 6;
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
            // groupBox7
            // 
            groupBox7.Controls.Add(dtGridPureNash);
            groupBox7.FlatStyle = FlatStyle.Popup;
            groupBox7.Location = new Point(12, 347);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(527, 138);
            groupBox7.TabIndex = 3;
            groupBox7.TabStop = false;
            groupBox7.Text = "ReSet Matrix";
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(dtGridPureNashHistory);
            groupBox8.Location = new Point(12, 12);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(680, 329);
            groupBox8.TabIndex = 8;
            groupBox8.TabStop = false;
            groupBox8.Text = "All Analyze List";
            // 
            // dtGridPureNashHistory
            // 
            dtGridPureNashHistory.CellBorderStyle = DataGridViewCellBorderStyle.Raised;
            dtGridPureNashHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtGridPureNashHistory.Location = new Point(6, 26);
            dtGridPureNashHistory.Name = "dtGridPureNashHistory";
            dtGridPureNashHistory.RowHeadersWidth = 51;
            dtGridPureNashHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtGridPureNashHistory.Size = new Size(660, 297);
            dtGridPureNashHistory.TabIndex = 0;
            dtGridPureNashHistory.CellClick += dtGridPureNashHistory_CellClick;
            // 
            // PureNashEquilibriumForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1151, 771);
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
            Name = "PureNashEquilibriumForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pure Nash Equilibrium Analyze Form";
            Load += PureNashEquilibriumForm_Load;
            ((System.ComponentModel.ISupportInitialize)dtGridPureNash).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDowndBStrategyQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numUpDowndAStrategyQuantity).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox7.ResumeLayout(false);
            groupBox8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtGridPureNashHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dtGridPureNash;
        private Button btnStart;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnClear;
        private TextBox txtSearch;
        private TextBox txtGameName;
        private Label label1;
        private TextBox txtDesc;
        private Label label2;
        private TextBox txtGamerB;
        private Label label4;
        private TextBox txtGamerA;
        private Label label3;
        private GroupBox groupBox3;
        private NumericUpDown numUpDowndAStrategyQuantity;
        private Label label5;
        private NumericUpDown numUpDowndBStrategyQuantity;
        private Label label6;
        private Label label7;
        private TextBox txtAStrategies;
        private Label label8;
        private TextBox txtBStrategies;
        private Button btnCreateMatrix;
        private GroupBox groupBox4;
        private Label lblNashEquilibrium;
        private Label label9;
        private Label label11;
        private Label label10;
        private Label lblCompanyBGain;
        private Label lblCompanyAGain;
        private Label label12;
        private Label label13;
        private Label lblParetoAnalyzeResult;
        private Label label14;
        private Label lblMaxWelfare;
        private Label label15;
        private Label lblSuggestion;
        private Button btnPdf;
        private Label label16;
        private GroupBox groupBox5;
        private Label label18;
        private Label label17;
        private Label label20;
        private Label label19;
        private Label label21;
        private Label lblBeCo;
        private Label lblBeBe;
        private Label lblCoBe;
        private Label lblCoCo;
        private GroupBox groupBox6;
        private ListBox lstHistory;
        private GroupBox groupBox7;
        private GroupBox groupBox8;
        private DataGridView dtGridPureNashHistory;
    }
}