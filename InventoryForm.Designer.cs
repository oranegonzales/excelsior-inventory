namespace excelsiorinventory
{
    partial class InventoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuAdminTools;
        private System.Windows.Forms.ToolStripMenuItem menuManageUsers;
        private System.Windows.Forms.ToolStripMenuItem menuDefaultRole;
        private System.Windows.Forms.ToolStripMenuItem menuDefaultRoleUser;
        private System.Windows.Forms.ToolStripMenuItem menuDefaultRoleAdmin;
        private System.Windows.Forms.ToolStripMenuItem menuToggleLogging;
        private System.Windows.Forms.ToolStripMenuItem menuLoggingOn;
        private System.Windows.Forms.ToolStripMenuItem menuLoggingOff;
        private System.Windows.Forms.ToolStripMenuItem menuExportLogs;
        private System.Windows.Forms.ToolStripMenuItem menuExportInventory;
        private System.Windows.Forms.ToolStripMenuItem menuViewLogs;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvInventory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuAdminTools = new System.Windows.Forms.ToolStripMenuItem();
            this.menuManageUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDefaultRole = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDefaultRoleUser = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDefaultRoleAdmin = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToggleLogging = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLoggingOn = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLoggingOff = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExportLogs = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExportInventory = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewLogs = new System.Windows.Forms.ToolStripMenuItem();

            this.lblProductName = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvInventory = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.SuspendLayout();

            // MenuStrip
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuAdminTools,
                this.menuViewLogs
            });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;

            // Admin Tools (Dropdown order)
            this.menuAdminTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuManageUsers,
                this.menuDefaultRole,
                this.menuToggleLogging,
                this.menuExportLogs,
                this.menuExportInventory
            });
            this.menuAdminTools.Name = "menuAdminTools";
            this.menuAdminTools.Size = new System.Drawing.Size(108, 24);
            this.menuAdminTools.Text = "Admin Tools";

            // Manage Users
            this.menuManageUsers.Name = "menuManageUsers";
            this.menuManageUsers.Size = new System.Drawing.Size(240, 26);
            this.menuManageUsers.Text = "Manage Users";
            this.menuManageUsers.Click += new System.EventHandler(this.menuManageUsers_Click);

            // Default Role
            this.menuDefaultRole.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuDefaultRoleUser,
                this.menuDefaultRoleAdmin
            });
            this.menuDefaultRole.Name = "menuDefaultRole";
            this.menuDefaultRole.Size = new System.Drawing.Size(240, 26);
            this.menuDefaultRole.Text = "Set Default Role";

            this.menuDefaultRoleUser.Name = "menuDefaultRoleUser";
            this.menuDefaultRoleUser.Size = new System.Drawing.Size(130, 26);
            this.menuDefaultRoleUser.Text = "User";
            this.menuDefaultRoleUser.Click += new System.EventHandler(this.menuDefaultRoleUser_Click);

            this.menuDefaultRoleAdmin.Name = "menuDefaultRoleAdmin";
            this.menuDefaultRoleAdmin.Size = new System.Drawing.Size(130, 26);
            this.menuDefaultRoleAdmin.Text = "Admin";
            this.menuDefaultRoleAdmin.Click += new System.EventHandler(this.menuDefaultRoleAdmin_Click);

            // Toggle Logging (On/Off)
            this.menuToggleLogging.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuLoggingOn,
                this.menuLoggingOff
            });
            this.menuToggleLogging.Name = "menuToggleLogging";
            this.menuToggleLogging.Size = new System.Drawing.Size(240, 26);
            this.menuToggleLogging.Text = "Toggle Logging";

            this.menuLoggingOn.Name = "menuLoggingOn";
            this.menuLoggingOn.Size = new System.Drawing.Size(116, 26);
            this.menuLoggingOn.Text = "On";
            this.menuLoggingOn.Click += new System.EventHandler(this.menuLoggingOn_Click);

            this.menuLoggingOff.Name = "menuLoggingOff";
            this.menuLoggingOff.Size = new System.Drawing.Size(116, 26);
            this.menuLoggingOff.Text = "Off";
            this.menuLoggingOff.Click += new System.EventHandler(this.menuLoggingOff_Click);

            // Export Logs
            this.menuExportLogs.Name = "menuExportLogs";
            this.menuExportLogs.Size = new System.Drawing.Size(240, 26);
            this.menuExportLogs.Text = "Export Logs";
            this.menuExportLogs.Click += new System.EventHandler(this.menuExportLogs_Click);

            // Export Inventory
            this.menuExportInventory.Name = "menuExportInventory";
            this.menuExportInventory.Size = new System.Drawing.Size(240, 26);
            this.menuExportInventory.Text = "Export Inventory";
            this.menuExportInventory.Click += new System.EventHandler(this.menuExportInventory_Click);

            // View Logs (beside admin tools)
            this.menuViewLogs.Name = "menuViewLogs";
            this.menuViewLogs.Size = new System.Drawing.Size(85, 24);
            this.menuViewLogs.Text = "View Logs";
            this.menuViewLogs.Click += new System.EventHandler(this.menuViewLogs_Click);

            // Product Name
            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new System.Drawing.Point(30, 50);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(110, 20);
            this.lblProductName.Text = "Product Name:";

            this.txtProductName.Location = new System.Drawing.Point(140, 47);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(120, 27);

            // Quantity
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(280, 50);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(65, 20);
            this.lblQuantity.Text = "Quantity:";

            this.txtQuantity.Location = new System.Drawing.Point(350, 47);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(80, 27);

            // Price
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(450, 50);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(44, 20);
            this.lblPrice.Text = "Price:";

            this.txtPrice.Location = new System.Drawing.Point(500, 47);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(80, 27);

            // Add Button
            this.btnAdd.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(610, 44);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 30);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // Edit Button
            this.btnEdit.BackColor = System.Drawing.Color.Gold;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEdit.Location = new System.Drawing.Point(610, 79);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(80, 30);
            this.btnEdit.TabIndex = 7;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // Delete Button
            this.btnDelete.BackColor = System.Drawing.Color.LimeGreen;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Location = new System.Drawing.Point(610, 114);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 30);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // DataGridView
            this.dgvInventory.AllowUserToAddRows = false;
            this.dgvInventory.AllowUserToDeleteRows = false;
            this.dgvInventory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventory.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgvInventory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventory.Location = new System.Drawing.Point(30, 170);
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.ReadOnly = true;
            this.dgvInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventory.Size = new System.Drawing.Size(740, 330);
            this.dgvInventory.TabIndex = 9;
            this.dgvInventory.SelectionChanged += new System.EventHandler(this.dgvInventory_SelectionChanged);

            // Add controls to form
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.txtProductName);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgvInventory);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(800, 550);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "InventoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
