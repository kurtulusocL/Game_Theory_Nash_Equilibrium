namespace NashGame.FormUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnFullAnalysisReport = new Button();
            btnRepeatedGameAnalysis = new Button();
            btnParetoWelfareAnalysis = new Button();
            btnMixedStrategyBalance = new Button();
            btnDominantStrategyAnalysis = new Button();
            btnPureNashEquilibriumForm = new Button();
            SuspendLayout();
            // 
            // btnFullAnalysisReport
            // 
            btnFullAnalysisReport.FlatStyle = FlatStyle.Popup;
            btnFullAnalysisReport.Location = new Point(12, 108);
            btnFullAnalysisReport.Name = "btnFullAnalysisReport";
            btnFullAnalysisReport.Size = new Size(610, 42);
            btnFullAnalysisReport.TabIndex = 6;
            btnFullAnalysisReport.Text = "Full Analysis Report - PDF Export";
            btnFullAnalysisReport.UseVisualStyleBackColor = true;
            btnFullAnalysisReport.Click += btnFullAnalysisReport_Click;
            // 
            // btnRepeatedGameAnalysis
            // 
            btnRepeatedGameAnalysis.FlatStyle = FlatStyle.Popup;
            btnRepeatedGameAnalysis.Location = new Point(315, 60);
            btnRepeatedGameAnalysis.Name = "btnRepeatedGameAnalysis";
            btnRepeatedGameAnalysis.Size = new Size(307, 42);
            btnRepeatedGameAnalysis.TabIndex = 5;
            btnRepeatedGameAnalysis.Text = "Repeated Game Analysis";
            btnRepeatedGameAnalysis.UseVisualStyleBackColor = true;
            btnRepeatedGameAnalysis.Click += btnRepeatedGameAnalysis_Click;
            // 
            // btnParetoWelfareAnalysis
            // 
            btnParetoWelfareAnalysis.FlatStyle = FlatStyle.Popup;
            btnParetoWelfareAnalysis.Location = new Point(12, 60);
            btnParetoWelfareAnalysis.Name = "btnParetoWelfareAnalysis";
            btnParetoWelfareAnalysis.Size = new Size(297, 42);
            btnParetoWelfareAnalysis.TabIndex = 4;
            btnParetoWelfareAnalysis.Text = "Pareto - Welfare Analysis";
            btnParetoWelfareAnalysis.UseVisualStyleBackColor = true;
            btnParetoWelfareAnalysis.Click += btnParetoWelfareAnalysis_Click;
            // 
            // btnMixedStrategyBalance
            // 
            btnMixedStrategyBalance.FlatStyle = FlatStyle.Popup;
            btnMixedStrategyBalance.Location = new Point(413, 12);
            btnMixedStrategyBalance.Name = "btnMixedStrategyBalance";
            btnMixedStrategyBalance.Size = new Size(209, 42);
            btnMixedStrategyBalance.TabIndex = 3;
            btnMixedStrategyBalance.Text = "Mixed Strategy Balance";
            btnMixedStrategyBalance.UseVisualStyleBackColor = true;
            btnMixedStrategyBalance.Click += btnMixedStrategyBalance_Click;
            // 
            // btnDominantStrategyAnalysis
            // 
            btnDominantStrategyAnalysis.FlatStyle = FlatStyle.Popup;
            btnDominantStrategyAnalysis.Location = new Point(195, 12);
            btnDominantStrategyAnalysis.Name = "btnDominantStrategyAnalysis";
            btnDominantStrategyAnalysis.Size = new Size(212, 42);
            btnDominantStrategyAnalysis.TabIndex = 2;
            btnDominantStrategyAnalysis.Text = "Dominant Strategy Analysis";
            btnDominantStrategyAnalysis.UseVisualStyleBackColor = true;
            btnDominantStrategyAnalysis.Click += btnDominantStrategyAnalysis_Click;
            // 
            // btnPureNashEquilibriumForm
            // 
            btnPureNashEquilibriumForm.FlatStyle = FlatStyle.Popup;
            btnPureNashEquilibriumForm.Location = new Point(12, 12);
            btnPureNashEquilibriumForm.Name = "btnPureNashEquilibriumForm";
            btnPureNashEquilibriumForm.Size = new Size(177, 42);
            btnPureNashEquilibriumForm.TabIndex = 1;
            btnPureNashEquilibriumForm.Text = "Pure Nash Equilibrium";
            btnPureNashEquilibriumForm.UseVisualStyleBackColor = true;
            btnPureNashEquilibriumForm.Click += btnPureNashEquilibriumForm_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(634, 159);
            Controls.Add(btnFullAnalysisReport);
            Controls.Add(btnRepeatedGameAnalysis);
            Controls.Add(btnParetoWelfareAnalysis);
            Controls.Add(btnMixedStrategyBalance);
            Controls.Add(btnDominantStrategyAnalysis);
            Controls.Add(btnPureNashEquilibriumForm);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Analysis Type Management";
            ResumeLayout(false);
        }

        #endregion

        private Button btnFullAnalysisReport;
        private Button btnRepeatedGameAnalysis;
        private Button btnParetoWelfareAnalysis;
        private Button btnMixedStrategyBalance;
        private Button btnDominantStrategyAnalysis;
        private Button btnPureNashEquilibriumForm;
    }
}
