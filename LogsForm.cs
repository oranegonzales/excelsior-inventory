using System;
using System.Data;
using System.Windows.Forms;

namespace excelsiorinventory
{
    public partial class LogsForm : Form
    {
        private DBHelper db = new DBHelper();
        private string _role;

        public LogsForm(string role)
        {
            InitializeComponent();
            _role = role;
            LoadLogs();

            // Only admins/superadmins can clear logs
            btnClearLogs.Visible = (_role.ToLower() == "admin" || _role.ToLower() == "superadmin");
        }

        private void LoadLogs()
        {
            try
            {
                DataTable dt = db.GetLogs();
                dgvLogs.DataSource = dt;
                dgvLogs.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading logs: " + ex.Message);
            }
        }

        private void btnClearLogs_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to clear all logs? This cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.ClearAllLogs();
                LoadLogs();
                MessageBox.Show("All logs cleared!");
            }
        }
    }
}
