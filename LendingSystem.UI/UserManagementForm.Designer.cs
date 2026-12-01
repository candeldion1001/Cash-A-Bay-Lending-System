namespace LendingSystem.UI
{
    partial class UserManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Panel toolbarPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.Button statusUserButton;
        private System.Windows.Forms.Button deleteUserButton;
        private System.Windows.Forms.Button addStaffButton;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn usernameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn displayNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roleColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn activeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn createdColumn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.toolbarPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.statusUserButton = new System.Windows.Forms.Button();
            this.deleteUserButton = new System.Windows.Forms.Button();
            this.addStaffButton = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.usernameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.displayNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.activeColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.createdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.headerPanel.SuspendLayout();
            this.toolbarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Controls.Add(this.subtitleLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(980, 110);
            this.headerPanel.TabIndex = 0;
            // toolbarPanel
            this.toolbarPanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);
            this.toolbarPanel.Controls.Add(this.searchBox);
            this.toolbarPanel.Controls.Add(this.deleteUserButton);
            this.toolbarPanel.Controls.Add(this.statusUserButton);
            this.toolbarPanel.Controls.Add(this.addStaffButton);
            this.toolbarPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbarPanel.Location = new System.Drawing.Point(0, 110);
            this.toolbarPanel.Name = "toolbarPanel";
            this.toolbarPanel.Size = new System.Drawing.Size(980, 64);
            this.toolbarPanel.TabIndex = 1;
            this.toolbarPanel.Resize += new System.EventHandler(this.Toolbar_Resize);
            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.titleLabel.Location = new System.Drawing.Point(24, 16);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(233, 36);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "User management";
            // subtitleLabel
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.subtitleLabel.Location = new System.Drawing.Point(27, 58);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(227, 15);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Review registrations and manage account access.";
            // searchBox
            this.searchBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.searchBox.Location = new System.Drawing.Point(24, 16);
            this.searchBox.Name = "searchBox";
            this.searchBox.Size = new System.Drawing.Size(290, 25);
            this.searchBox.TabIndex = 0;
            this.searchBox.TextChanged += new System.EventHandler(this.SearchBox_TextChanged);
            // deleteUserButton
            this.deleteUserButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.deleteUserButton.BackColor = System.Drawing.Color.White;
            this.deleteUserButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteUserButton.ForeColor = System.Drawing.Color.FromArgb(178, 55, 55);
            this.deleteUserButton.Location = new System.Drawing.Point(850, 10);
            this.deleteUserButton.Name = "deleteUserButton";
            this.deleteUserButton.Size = new System.Drawing.Size(86, 36);
            this.deleteUserButton.TabIndex = 1;
            this.deleteUserButton.Text = "Delete";
            this.deleteUserButton.UseVisualStyleBackColor = false;
            this.deleteUserButton.Click += new System.EventHandler(this.DeleteUserButton_Click);
            // addStaffButton
            this.addStaffButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.addStaffButton.BackColor = System.Drawing.Color.FromArgb(20, 132, 113);
            this.addStaffButton.FlatAppearance.BorderSize = 0;
            this.addStaffButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addStaffButton.ForeColor = System.Drawing.Color.White;
            this.addStaffButton.Location = new System.Drawing.Point(602, 10);
            this.addStaffButton.Name = "addStaffButton";
            this.addStaffButton.Size = new System.Drawing.Size(112, 36);
            this.addStaffButton.TabIndex = 3;
            this.addStaffButton.Text = "Add staff";
            this.addStaffButton.UseVisualStyleBackColor = false;
            this.addStaffButton.Click += new System.EventHandler(this.AddStaffButton_Click);
            // statusUserButton
            this.statusUserButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.statusUserButton.BackColor = System.Drawing.Color.White;
            this.statusUserButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.statusUserButton.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.statusUserButton.Location = new System.Drawing.Point(726, 10);
            this.statusUserButton.Name = "statusUserButton";
            this.statusUserButton.Size = new System.Drawing.Size(112, 36);
            this.statusUserButton.TabIndex = 2;
            this.statusUserButton.Text = "Activate";
            this.statusUserButton.UseVisualStyleBackColor = false;
            this.statusUserButton.Click += new System.EventHandler(this.StatusUserButton_Click);
            // grid
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AutoGenerateColumns = false;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.ColumnHeadersHeight = 42;
            this.usernameColumn.DataPropertyName = "Username";
            this.usernameColumn.HeaderText = "USERNAME";
            this.usernameColumn.Width = 170;
            this.displayNameColumn.DataPropertyName = "DisplayName";
            this.displayNameColumn.HeaderText = "NAME";
            this.displayNameColumn.Width = 220;
            this.roleColumn.DataPropertyName = "Role";
            this.roleColumn.HeaderText = "ROLE";
            this.roleColumn.Width = 160;
            this.activeColumn.DataPropertyName = "IsActive";
            this.activeColumn.HeaderText = "ACTIVE";
            this.activeColumn.Width = 90;
            this.createdColumn.DataPropertyName = "CreatedAt";
            this.createdColumn.HeaderText = "CREATED";
            this.createdColumn.Width = 160;
            this.createdColumn.DefaultCellStyle.Format = "MMM d, yyyy";
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.usernameColumn,
                this.displayNameColumn,
                this.roleColumn,
                this.activeColumn,
                this.createdColumn});
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.GridColor = System.Drawing.Color.FromArgb(232, 237, 240);
            this.grid.Location = new System.Drawing.Point(0, 174);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 40;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(980, 466);
            this.grid.TabIndex = 2;
            this.grid.SelectionChanged += new System.EventHandler(this.Grid_SelectionChanged);
            this.grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 244, 246);
            this.grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grid.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grid.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.grid.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(222, 241, 236);
            this.grid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            // UserManagementForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);
            this.ClientSize = new System.Drawing.Size(980, 640);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.toolbarPanel);
            this.Controls.Add(this.headerPanel);
            this.MinimumSize = new System.Drawing.Size(820, 520);
            this.Name = "UserManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cash-A-Bay | User management";
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.toolbarPanel.ResumeLayout(false);
            this.toolbarPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
