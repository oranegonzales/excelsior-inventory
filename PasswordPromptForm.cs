using System;
using System.Windows.Forms;

namespace excelsiorinventory
{
    public partial class PasswordPromptForm : Form
    {
        public string NewPassword { get; private set; }

        public PasswordPromptForm()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Password cannot be empty.");
                return;
            }
            NewPassword = txtPassword.Text;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
