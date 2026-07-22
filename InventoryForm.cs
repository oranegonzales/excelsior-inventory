using System;
using System.Data;
using System.Windows.Forms;
using System.IO;
using System.Globalization;

namespace excelsiorinventory
{
    public partial class InventoryForm : Form
    {
        private DBHelper db = new DBHelper();
        private string _username;
        private string _role;
        private bool loggingEnabled = true;
        private string defaultRegistrationRole = "user"; // "admin" or "user"

        public InventoryForm(string username, string role)
        {
            InitializeComponent();
            _username = username;
            _role = role;

            // Set the window title
            this.Text = $"Inventory - Logged in as {_username} ({_role})";

            bool isSuperadmin = _role.ToLower() == "superadmin";
            bool isAdmin = _role.ToLower() == "admin" || isSuperadmin;

            menuAdminTools.Visible = isAdmin;
            menuManageUsers.Visible = isSuperadmin;
            menuDefaultRole.Visible = isSuperadmin;
            menuToggleLogging.Enabled = isAdmin;
            menuExportLogs.Enabled = isAdmin;
            menuExportInventory.Enabled = isAdmin;
            menuViewLogs.Enabled = isAdmin;

            btnAdd.Enabled = isAdmin;
            btnEdit.Enabled = isAdmin;
            btnDelete.Enabled = isAdmin;

            UpdateLoggingMenu();
            UpdateDefaultRoleMenu();

            ClearInputFields();
            LoadInventory();
        }

        private void LoadInventory()
        {
            try
            {
                DataTable dt = db.GetInventory();
                dgvInventory.DataSource = dt;
                dgvInventory.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message);
            }
            ClearInputFields();
        }

        private void ClearInputFields()
        {
            txtProductName.Text = "";
            txtQuantity.Text = "";
            txtPrice.Text = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Please enter all product details.");
                return;
            }

            try
            {
                string productName = txtProductName.Text.Trim();
                int quantity;
                decimal price;
                if (!TryReadInventoryValues(productName, out quantity, out price))
                    return;

                db.AddInventoryItem(productName, quantity, price);
                if (loggingEnabled)
                    db.LogAction(_username, "Added product", productName, _role);

                MessageBox.Show("Product added.");
                LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a product to edit.");
                return;
            }

            try
            {
                int itemId = Convert.ToInt32(dgvInventory.SelectedRows[0].Cells["ItemID"].Value);
                string productName = txtProductName.Text.Trim();
                int quantity;
                decimal price;
                if (!TryReadInventoryValues(productName, out quantity, out price))
                    return;

                db.UpdateInventoryItem(itemId, productName, quantity, price);
                if (loggingEnabled)
                    db.LogAction(_username, "Edited product", productName, _role);

                MessageBox.Show("Product updated.");
                LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error editing product: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a product to delete.");
                return;
            }

            try
            {
                int itemId = Convert.ToInt32(dgvInventory.SelectedRows[0].Cells["ItemID"].Value);
                string productName = dgvInventory.SelectedRows[0].Cells["ProductName"].Value.ToString();

                db.DeleteInventoryItem(itemId);
                if (loggingEnabled)
                    db.LogAction(_username, "Deleted product", productName, _role);

                MessageBox.Show("Product deleted.");
                LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting product: " + ex.Message);
            }
        }

        private void dgvInventory_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count > 0)
            {
                txtProductName.Text = dgvInventory.SelectedRows[0].Cells["ProductName"].Value.ToString();
                txtQuantity.Text = dgvInventory.SelectedRows[0].Cells["Quantity"].Value.ToString();
                txtPrice.Text = dgvInventory.SelectedRows[0].Cells["Price"].Value.ToString();
            }
        }

        //  Admin Tools 

        // Manage Users
        private void menuManageUsers_Click(object sender, EventArgs e)
        {
            var usersForm = new ManageUsersForm();
            usersForm.ShowDialog();
        }

        //Set Default Role
        private void menuDefaultRoleUser_Click(object sender, EventArgs e)
        {
            defaultRegistrationRole = "user";
            UpdateDefaultRoleMenu();
            MessageBox.Show("Default registration role set to User.");
            // Save to DB 
        }

        private void menuDefaultRoleAdmin_Click(object sender, EventArgs e)
        {
            defaultRegistrationRole = "admin";
            UpdateDefaultRoleMenu();
            MessageBox.Show("Default registration role set to Admin.");
            // Save to DB 
        }

        private void UpdateDefaultRoleMenu()
        {
            menuDefaultRoleUser.Checked = (defaultRegistrationRole == "user");
            menuDefaultRoleAdmin.Checked = (defaultRegistrationRole == "admin");
        }

        // 3. Toggle Logging
        private void menuLoggingOn_Click(object sender, EventArgs e)
        {
            loggingEnabled = true;
            UpdateLoggingMenu();
            MessageBox.Show("Logging enabled.");
        }

        private void menuLoggingOff_Click(object sender, EventArgs e)
        {
            loggingEnabled = false;
            UpdateLoggingMenu();
            MessageBox.Show("Logging disabled.");
        }

        private void UpdateLoggingMenu()
        {
            menuLoggingOn.Checked = loggingEnabled;
            menuLoggingOff.Checked = !loggingEnabled;
        }

        // 4. Export Logs
        private void menuExportLogs_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "Export Logs";
                dlg.Filter = "CSV files (*.csv)|*.csv|Text files (*.txt)|*.txt";
                dlg.DefaultExt = "csv";
                dlg.FileName = "logs";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    DataTable dt = db.GetLogs();
                    string ext = Path.GetExtension(dlg.FileName).ToLower();
                    if (ext == ".csv")
                        ExportDataTableToCSV(dt, dlg.FileName);
                    else
                        ExportDataTableToTXT(dt, dlg.FileName);

                    MessageBox.Show($"Exported logs to {dlg.FileName} ({ext}).");
                }
            }
        }

        // 5. Export Inventory
        private void menuExportInventory_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "Export Inventory";
                dlg.Filter = "CSV files (*.csv)|*.csv|Text files (*.txt)|*.txt";
                dlg.DefaultExt = "csv";
                dlg.FileName = "inventory";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    DataTable dt = db.GetInventory();
                    string ext = Path.GetExtension(dlg.FileName).ToLower();
                    if (ext == ".csv")
                        ExportDataTableToCSV(dt, dlg.FileName);
                    else
                        ExportDataTableToTXT(dt, dlg.FileName);

                    MessageBox.Show($"Exported inventory to {dlg.FileName} ({ext}).");
                }
            }
        }

        // Export helpers
        private void ExportDataTableToCSV(DataTable dt, string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    writer.Write(dt.Columns[i]);
                    if (i < dt.Columns.Count - 1) writer.Write(",");
                }
                writer.WriteLine();

                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        writer.Write(EscapeCsv(Convert.ToString(row[i], CultureInfo.CurrentCulture)));
                        if (i < dt.Columns.Count - 1) writer.Write(",");
                    }
                    writer.WriteLine();
                }
            }
        }

        private void ExportDataTableToTXT(DataTable dt, string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    writer.Write(dt.Columns[i]);
                    if (i < dt.Columns.Count - 1) writer.Write("\t");
                }
                writer.WriteLine();

                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        writer.Write(row[i].ToString());
                        if (i < dt.Columns.Count - 1) writer.Write("\t");
                    }
                    writer.WriteLine();
                }
            }
        }

        private static string EscapeCsv(string value)
        {
            string text = value ?? string.Empty;
            if (text.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0)
                return text;

            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        private bool TryReadInventoryValues(string productName, out int quantity, out decimal price)
        {
            quantity = 0;
            price = 0m;

            if (string.IsNullOrWhiteSpace(productName) || productName.Length > 200)
            {
                MessageBox.Show("Product name is required and must be 200 characters or fewer.");
                return false;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out quantity)
                || quantity < 0)
            {
                MessageBox.Show("Quantity must be a whole number of zero or greater.");
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price)
                || price < 0m)
            {
                MessageBox.Show("Price must be a number of zero or greater.");
                return false;
            }

            price = Math.Round(price, 2, MidpointRounding.AwayFromZero);
            return true;
        }

        
        private void menuViewLogs_Click(object sender, EventArgs e)
        {
            LogsForm logsForm = new LogsForm(_role);
            logsForm.ShowDialog();
        }
    }
}
