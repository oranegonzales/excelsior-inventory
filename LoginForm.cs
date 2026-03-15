using System;
using System.Windows.Forms;

namespace excelsiorinventory
{
    public partial class LoginForm : Form
    {
        private DBHelper db = new DBHelper();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both a username and a password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string role = db.LoginUser(username, password);
            if (role != null)
            {
                MessageBox.Show($"Login successful! Role: {role}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Open InventoryForm and pass username and role
                InventoryForm inventoryForm = new InventoryForm(username, role);
                this.Hide();
                inventoryForm.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm();
            regForm.ShowDialog();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
