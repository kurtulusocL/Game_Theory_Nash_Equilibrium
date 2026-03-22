using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NashGame.Shared.Validator.KeyValidator;

namespace NashGame.FormUI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtMachineId.Text = LicenseValidator.GetMachineId();
            txtMachineId.ReadOnly = true;
            lblStatus.Visible = false;
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(txtMachineId.Text);
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            string machineId = txtMachineId.Text.Trim();
            string licenseKey = txtLicenseKey.Text.Trim();

            if (string.IsNullOrWhiteSpace(licenseKey))
            {
                lblStatus.Text = "Please enter your license key.";
                lblStatus.Visible = true;
                return;
            }

            if (LicenseValidator.ValidateLicense(machineId, licenseKey))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lblStatus.Text = "Invalid license key. Please check and try again.";
                lblStatus.Visible = true;
                txtLicenseKey.Focus();
            }
        }
    }
}
