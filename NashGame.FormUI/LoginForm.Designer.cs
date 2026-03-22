namespace NashGame.FormUI
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            groupBox1 = new GroupBox();
            btnActivate = new Button();
            btnCopy = new Button();
            txtLicenseKey = new TextBox();
            txtMachineId = new TextBox();
            label2 = new Label();
            lblStatus = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ActiveCaptionText;
            groupBox1.Controls.Add(btnActivate);
            groupBox1.Controls.Add(btnCopy);
            groupBox1.Controls.Add(txtLicenseKey);
            groupBox1.Controls.Add(txtMachineId);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(lblStatus);
            groupBox1.Controls.Add(label1);
            groupBox1.FlatStyle = FlatStyle.Popup;
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(486, 243);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // btnActivate
            // 
            btnActivate.FlatStyle = FlatStyle.Flat;
            btnActivate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActivate.ForeColor = Color.White;
            btnActivate.Location = new Point(106, 156);
            btnActivate.Name = "btnActivate";
            btnActivate.Size = new Size(94, 29);
            btnActivate.TabIndex = 1;
            btnActivate.Text = "Activate";
            btnActivate.UseVisualStyleBackColor = true;
            btnActivate.Click += btnActivate_Click;
            // 
            // btnCopy
            // 
            btnCopy.FlatStyle = FlatStyle.Flat;
            btnCopy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCopy.ForeColor = Color.White;
            btnCopy.Location = new Point(349, 60);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(94, 29);
            btnCopy.TabIndex = 1;
            btnCopy.Text = "Copy";
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += btnCopy_Click;
            // 
            // txtLicenseKey
            // 
            txtLicenseKey.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtLicenseKey.ForeColor = Color.White;
            txtLicenseKey.Location = new Point(6, 123);
            txtLicenseKey.Name = "txtLicenseKey";
            txtLicenseKey.Size = new Size(337, 27);
            txtLicenseKey.TabIndex = 1;
            // 
            // txtMachineId
            // 
            txtMachineId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtMachineId.ForeColor = Color.White;
            txtMachineId.Location = new Point(6, 60);
            txtMachineId.Name = "txtMachineId";
            txtMachineId.Size = new Size(337, 27);
            txtMachineId.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Popup;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(6, 100);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 1;
            label2.Text = "License Key";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.DarkRed;
            lblStatus.Location = new Point(6, 197);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(17, 20);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "x";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(6, 37);
            label1.Name = "label1";
            label1.Size = new Size(124, 20);
            label1.TabIndex = 1;
            label1.Text = "Your Machine ID";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.Gray;
            ClientSize = new Size(514, 259);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += LoginForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtMachineId;
        private Label label1;
        private Button btnCopy;
        private TextBox txtLicenseKey;
        private Label label2;
        private Button btnActivate;
        private Label lblStatus;
    }
}