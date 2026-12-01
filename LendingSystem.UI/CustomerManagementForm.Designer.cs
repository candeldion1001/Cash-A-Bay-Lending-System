namespace LendingSystem.UI
{
    partial class CustomerManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Panel toolbarPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.CheckBox includeArchivedCheckBox;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button editButton;
        private System.Windows.Forms.Button archiveButton;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn phoneColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idTypeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idNumberColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn accountColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn archivedColumn;
        private System.Windows.Forms.Label countLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.toolbarPanel = new System.Windows.Forms.Panel();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.includeArchivedCheckBox = new System.Windows.Forms.CheckBox();
            this.addButton = new System.Windows.Forms.Button();
            this.editButton = new System.Windows.Forms.Button();
            this.archiveButton = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phoneColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idTypeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idNumberColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.accountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.archivedColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.countLabel = new System.Windows.Forms.Label();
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
            this.headerPanel.Size = new System.Drawing.Size(1120, 110);
            this.headerPanel.TabIndex = 0;
            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.titleLabel.Location = new System.Drawing.Point(24, 16);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(245, 36);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Customer management";
            // subtitleLabel
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.subtitleLabel.Location = new System.Drawing.Point(27, 58);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(316, 15);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Create, search, update, and archive borrower records.";
            // toolbarPanel
            this.toolbarPanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);
            this.toolbarPanel.Controls.Add(this.searchBox);
            this.toolbarPanel.Controls.Add(this.includeArchivedCheckBox);
            this.toolbarPanel.Controls.Add(this.addButton);
            this.toolbarPanel.Controls.Add(this.editButton);
            this.toolbarPanel.Controls.Add(this.archiveButton);
            this.toolbarPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbarPanel.Location = new System.Drawing.Point(0, 110);
            this.toolbarPanel.Name = "toolbarPanel";
            this.toolbarPanel.Size = new System.Drawing.Size(1120, 64);
            this.toolbarPanel.TabIndex = 1;
            // searchBox
            this.searchBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.searchBox.Location = new System.Drawing.Point(24, 17);
            this.searchBox.Name = "searchBox";
            this.searchBox.Size = new System.Drawing.Size(260, 25);
            this.searchBox.TabIndex = 0;
            this.searchBox.TextChanged += new System.EventHandler(this.SearchBox_TextChanged);
            // includeArchivedCheckBox
            this.includeArchivedCheckBox.AutoSize = true;
            this.includeArchivedCheckBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.includeArchivedCheckBox.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.includeArchivedCheckBox.Location = new System.Drawing.Point(302, 20);
            this.includeArchivedCheckBox.Name = "includeArchivedCheckBox";
            this.includeArchivedCheckBox.Size = new System.Drawing.Size(107, 19);
            this.includeArchivedCheckBox.TabIndex = 1;
            this.includeArchivedCheckBox.Text = "Include archived";
            this.includeArchivedCheckBox.UseVisualStyleBackColor = true;
            this.includeArchivedCheckBox.CheckedChanged += new System.EventHandler(this.IncludeArchived_CheckedChanged);
            // addButton
            this.addButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.addButton.BackColor = System.Drawing.Color.FromArgb(20, 132, 113);
            this.addButton.FlatAppearance.BorderSize = 0;
            this.addButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addButton.ForeColor = System.Drawing.Color.White;
            this.addButton.Location = new System.Drawing.Point(798, 10);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(90, 38);
            this.addButton.TabIndex = 2;
            this.addButton.Text = "Add record";
            this.addButton.UseVisualStyleBackColor = false;
            this.addButton.Click += new System.EventHandler(this.AddButton_Click);
            // editButton
            this.editButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.editButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editButton.Location = new System.Drawing.Point(899, 10);
            this.editButton.Name = "editButton";
            this.editButton.Size = new System.Drawing.Size(96, 38);
            this.editButton.TabIndex = 3;
            this.editButton.Text = "View / edit";
            this.editButton.UseVisualStyleBackColor = true;
            this.editButton.Click += new System.EventHandler(this.EditButton_Click);
            // archiveButton
            this.archiveButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.archiveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.archiveButton.Location = new System.Drawing.Point(1006, 10);
            this.archiveButton.Name = "archiveButton";
            this.archiveButton.Size = new System.Drawing.Size(90, 38);
            this.archiveButton.TabIndex = 4;
            this.archiveButton.Text = "Archive";
            this.archiveButton.UseVisualStyleBackColor = true;
            this.archiveButton.Click += new System.EventHandler(this.ArchiveButton_Click);
            // grid
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AutoGenerateColumns = false;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.ColumnHeadersHeight = 42;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.nameColumn, this.phoneColumn, this.emailColumn, this.idTypeColumn,
                this.idNumberColumn, this.accountColumn, this.archivedColumn});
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
            this.grid.Size = new System.Drawing.Size(1120, 406);
            this.grid.TabIndex = 2;
            this.grid.SelectionChanged += new System.EventHandler(this.Grid_SelectionChanged);
            this.grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 244, 246);
            this.grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grid.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grid.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.grid.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(222, 241, 236);
            this.grid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            // columns
            this.nameColumn.DataPropertyName = "FullName";
            this.nameColumn.HeaderText = "BORROWER";
            this.nameColumn.Width = 185;
            this.phoneColumn.DataPropertyName = "Phone";
            this.phoneColumn.HeaderText = "PHONE";
            this.phoneColumn.Width = 125;
            this.emailColumn.DataPropertyName = "Email";
            this.emailColumn.HeaderText = "EMAIL";
            this.emailColumn.Width = 185;
            this.idTypeColumn.DataPropertyName = "IdentificationType";
            this.idTypeColumn.HeaderText = "ID TYPE";
            this.idTypeColumn.Width = 150;
            this.idNumberColumn.DataPropertyName = "IdentificationNumber";
            this.idNumberColumn.HeaderText = "ID NUMBER";
            this.idNumberColumn.Width = 145;
            this.accountColumn.DataPropertyName = "AccountUsername";
            this.accountColumn.HeaderText = "LOGIN";
            this.accountColumn.Width = 130;
            this.archivedColumn.DataPropertyName = "IsArchived";
            this.archivedColumn.HeaderText = "ARCHIVED";
            this.archivedColumn.Width = 80;
            // countLabel
            this.countLabel.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);
            this.countLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.countLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.countLabel.Location = new System.Drawing.Point(0, 580);
            this.countLabel.Name = "countLabel";
            this.countLabel.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.countLabel.Size = new System.Drawing.Size(1120, 34);
            this.countLabel.TabIndex = 3;
            this.countLabel.Text = "0 borrower records";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // CustomerManagementForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);
            this.ClientSize = new System.Drawing.Size(1120, 614);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.countLabel);
            this.Controls.Add(this.toolbarPanel);
            this.Controls.Add(this.headerPanel);
            this.MinimumSize = new System.Drawing.Size(980, 520);
            this.Name = "CustomerManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cash-A-Bay | Customer management";
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.toolbarPanel.ResumeLayout(false);
            this.toolbarPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
