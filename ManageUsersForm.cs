using System;
using System.Data;
using System.Windows.Forms;

namespace excelsiorinventory
{
    public partial class ManageUsersForm : Form
    {
        private DBHelper db = new DBHelper();

        public ManageUsersForm()
        {
            InitializeComponent();
            LoadUsers();
            dgvUsers.MouseDown += DgvUsers_MouseDown;
        }

        private void LoadUsers()
        {
            DataTable dt = db.GetAllUsers();
            dgvUsers.DataSource = dt;
            dgvUsers.ClearSelection();
        }

        private void DgvUsers_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hit = dgvUsers.HitTest(e.X, e.Y);
                if (hit.RowIndex >= 0)
                {
                    dgvUsers.ClearSelection();
                    dgvUsers.Rows[hit.RowIndex].Selected = true;

                    ContextMenuStrip menu = new ContextMenuStrip();

                    // Copy User Info
                    var copyItem = new ToolStripMenuItem("Copy User Info");
                    copyItem.Click += (s, ev) => CopyUserInfo();
                    menu.Items.Add(copyItem);

                    // Update Role with submenu
                    var updateRoleItem = new ToolStripMenuItem("Update Role");
                    var adminItem = new ToolStripMenuItem("Admin");
                    var userItem = new ToolStripMenuItem("User");
                    adminItem.MouseUp += (s, ev) => UpdateRole("admin");
                    userItem.MouseUp += (s, ev) => UpdateRole("user");
                    updateRoleItem.DropDownItems.Add(adminItem);
                    updateRoleItem.DropDownItems.Add(userItem);
                    menu.Items.Add(updateRoleItem);

                    // Reset Password
                    var resetPwdItem = new ToolStripMenuItem("Reset Password");
                    resetPwdItem.Click += (s, ev) => ResetPassword();
                    menu.Items.Add(resetPwdItem);

                    // Delete User
                    var deleteItem = new ToolStripMenuItem("Delete User");
                    deleteItem.Click += (s, ev) => DeleteUser();
                    menu.Items.Add(deleteItem);

                    menu.Show(dgvUsers, e.Location);
                }
            }
        }

        private void CopyUserInfo()
        {
            if (dgvUsers.SelectedRows.Count == 1)
            {
                var row = dgvUsers.SelectedRows[0];
                string info = $"UserID: {row.Cells["UserID"].Value}, Username: {row.Cells["Username"].Value}, Role: {row.Cells["Role"].Value}";
                Clipboard.SetText(info);
                MessageBox.Show("User info copied to clipboard.");
            }
        }

        private void UpdateRole(string newRole)
        {
            if (dgvUsers.SelectedRows.Count == 1)
            {
                var row = dgvUsers.SelectedRows[0];
                string username = row.Cells["Username"].Value.ToString();
                string currentRole = row.Cells["Role"].Value.ToString();

                if (currentRole.ToLower() == "superadmin")
                {
                    MessageBox.Show("Cannot change role for superadmin.");
                    return;
                }

                var confirm = MessageBox.Show($"Are you sure you want to change the role for '{username}' to {newRole.ToUpper()}?",
                    "Confirm Role Change", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    db.UpdateUserRole(username, newRole);
                    MessageBox.Show($"Role updated to {newRole}.");
                    LoadUsers();
                }
            }
        }

        private void DeleteUser()
        {
            if (dgvUsers.SelectedRows.Count == 1)
            {
                var row = dgvUsers.SelectedRows[0];
                string username = row.Cells["Username"].Value.ToString();
                string currentRole = row.Cells["Role"].Value.ToString();

                if (currentRole.ToLower() == "superadmin")
                {
                    MessageBox.Show("Cannot delete the superadmin user.");
                    return;
                }

                var confirm = MessageBox.Show($"Are you sure you want to delete user '{username}'?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    db.DeleteUser(username);
                    MessageBox.Show("User deleted.");
                    LoadUsers();
                }
            }
        }

        private void ResetPassword()
        {
            if (dgvUsers.SelectedRows.Count == 1)
            {
                var row = dgvUsers.SelectedRows[0];
                string username = row.Cells["Username"].Value.ToString();
                string currentRole = row.Cells["Role"].Value.ToString();

                if (currentRole.ToLower() == "superadmin")
                {
                    MessageBox.Show("Cannot reset password for superadmin.");
                    return;
                }

                using (var prompt = new PasswordPromptForm())
                {
                    if (prompt.ShowDialog() == DialogResult.OK)
                    {
                        string newPwd = prompt.NewPassword;
                        if (!string.IsNullOrEmpty(newPwd))
                        {
                            var confirm = MessageBox.Show($"Are you sure you want to reset password for '{username}'?",
                                "Confirm Reset Password", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (confirm == DialogResult.Yes)
                            {
                                db.UpdateUserPassword(username, newPwd);
                                MessageBox.Show("Password reset.");
                            }
                        }
                    }
                }
            }
        }
    }
}
