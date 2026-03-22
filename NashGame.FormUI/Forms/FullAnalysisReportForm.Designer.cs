namespace NashGame.FormUI.Forms
{
    partial class FullAnalysisReportForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FullAnalysisReportForm));
            groupBox1 = new GroupBox();
            dtGridAllAnalysis = new DataGridView();
            groupBox2 = new GroupBox();
            lblSubtitle = new Label();
            lblTitle = new Label();
            numDiscountFactor = new NumericUpDown();
            label1 = new Label();
            groupBox3 = new GroupBox();
            txtUnifiedAnalysisReport = new TextBox();
            btnClear = new Button();
            btnPdfReport = new Button();
            btnGenerateReport = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtGridAllAnalysis).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscountFactor).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtGridAllAnalysis);
            groupBox1.FlatStyle = FlatStyle.Popup;
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(783, 346);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "All Analysis List";
            // 
            // dtGridAllAnalysis
            // 
            dtGridAllAnalysis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtGridAllAnalysis.Location = new Point(6, 26);
            dtGridAllAnalysis.Name = "dtGridAllAnalysis";
            dtGridAllAnalysis.RowHeadersWidth = 51;
            dtGridAllAnalysis.Size = new Size(771, 314);
            dtGridAllAnalysis.TabIndex = 0;
            dtGridAllAnalysis.CellClick += dtGridAllAnalysis_CellClick;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblSubtitle);
            groupBox2.Controls.Add(lblTitle);
            groupBox2.Controls.Add(numDiscountFactor);
            groupBox2.Controls.Add(label1);
            groupBox2.FlatStyle = FlatStyle.Popup;
            groupBox2.Location = new Point(801, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(601, 346);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Discount Factors";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.FlatStyle = FlatStyle.Popup;
            lblSubtitle.Location = new Point(6, 137);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(50, 20);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "label2";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.FlatStyle = FlatStyle.Popup;
            lblTitle.Location = new Point(6, 100);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(50, 20);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "label2";
            // 
            // numDiscountFactor
            // 
            numDiscountFactor.DecimalPlaces = 2;
            numDiscountFactor.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            numDiscountFactor.Location = new Point(17, 58);
            numDiscountFactor.Maximum = new decimal(new int[] { 99, 0, 0, 131072 });
            numDiscountFactor.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            numDiscountFactor.Name = "numDiscountFactor";
            numDiscountFactor.Size = new Size(109, 27);
            numDiscountFactor.TabIndex = 1;
            numDiscountFactor.Value = new decimal(new int[] { 90, 0, 0, 131072 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Location = new Point(6, 35);
            label1.Name = "label1";
            label1.Size = new Size(211, 20);
            label1.TabIndex = 0;
            label1.Text = "Discount Factor (%) [0,90 ▲▼]:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtUnifiedAnalysisReport);
            groupBox3.Location = new Point(5, 402);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1390, 362);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "All Unified Analysis Report";
            // 
            // txtUnifiedAnalysisReport
            // 
            txtUnifiedAnalysisReport.BackColor = Color.Gainsboro;
            txtUnifiedAnalysisReport.Location = new Point(6, 26);
            txtUnifiedAnalysisReport.Multiline = true;
            txtUnifiedAnalysisReport.Name = "txtUnifiedAnalysisReport";
            txtUnifiedAnalysisReport.ScrollBars = ScrollBars.Vertical;
            txtUnifiedAnalysisReport.Size = new Size(1377, 330);
            txtUnifiedAnalysisReport.TabIndex = 0;
            // 
            // btnClear
            // 
            btnClear.FlatStyle = FlatStyle.Popup;
            btnClear.Location = new Point(676, 364);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(326, 32);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear Form";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnPdfReport
            // 
            btnPdfReport.FlatStyle = FlatStyle.Popup;
            btnPdfReport.Location = new Point(344, 364);
            btnPdfReport.Name = "btnPdfReport";
            btnPdfReport.Size = new Size(326, 32);
            btnPdfReport.TabIndex = 4;
            btnPdfReport.Text = "Pdf Report Export";
            btnPdfReport.UseVisualStyleBackColor = true;
            btnPdfReport.Click += btnPdfReport_Click;
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.FlatStyle = FlatStyle.Popup;
            btnGenerateReport.Location = new Point(12, 364);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(326, 32);
            btnGenerateReport.TabIndex = 3;
            btnGenerateReport.Text = "Generate Report";
            btnGenerateReport.UseVisualStyleBackColor = true;
            btnGenerateReport.Click += btnGenerateReport_Click;
            // 
            // FullAnalysisReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1407, 776);
            Controls.Add(btnClear);
            Controls.Add(groupBox3);
            Controls.Add(btnGenerateReport);
            Controls.Add(btnPdfReport);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FullAnalysisReportForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "All Analysis Report Form";
            Load += FullAnalysisReportForm_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtGridAllAnalysis).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscountFactor).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dtGridAllAnalysis;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private TextBox txtUnifiedAnalysisReport;
        private Button btnClear;
        private Button btnPdfReport;
        private Button btnGenerateReport;
        private Label label1;
        private NumericUpDown numDiscountFactor;
        private Label lblSubtitle;
        private Label lblTitle;
    }
}