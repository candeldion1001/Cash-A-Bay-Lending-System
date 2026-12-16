namespace LendingSystem.UI
{
    partial class BorrowerEditorForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layoutPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label accountLabel;
        private System.Windows.Forms.Label firstNameLabel;
        private System.Windows.Forms.TextBox firstNameBox;
        private System.Windows.Forms.Label middleNameLabel;
        private System.Windows.Forms.TextBox middleNameBox;
        private System.Windows.Forms.Label lastNameLabel;
        private System.Windows.Forms.TextBox lastNameBox;
        private System.Windows.Forms.Label phoneLabel;
        private System.Windows.Forms.TextBox phoneBox;
        private System.Windows.Forms.Label emailLabel;
        private System.Windows.Forms.TextBox emailBox;
        private System.Windows.Forms.Label addressLabel;
        private System.Windows.Forms.TextBox addressBox;
        private System.Windows.Forms.Label idTypeLabel;
        private System.Windows.Forms.ComboBox idTypeBox;
        private System.Windows.Forms.Label idNumberLabel;
        private System.Windows.Forms.TextBox idNumberBox;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.layoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.accountLabel = new System.Windows.Forms.Label();
            this.firstNameLabel = new System.Windows.Forms.Label();
            this.firstNameBox = new System.Windows.Forms.TextBox();
            this.middleNameLabel = new System.Windows.Forms.Label();
            this.middleNameBox = new System.Windows.Forms.TextBox();
            this.lastNameLabel = new System.Windows.Forms.Label();
            this.lastNameBox = new System.Windows.Forms.TextBox();
            this.phoneLabel = new System.Windows.Forms.Label();
            this.phoneBox = new System.Windows.Forms.TextBox();
            this.emailLabel = new System.Windows.Forms.Label();
            this.emailBox = new System.Windows.Forms.TextBox();
            this.addressLabel = new System.Windows.Forms.Label();
            this.addressBox = new System.Windows.Forms.TextBox();
            this.idTypeLabel = new System.Windows.Forms.Label();
            this.idTypeBox = new System.Windows.Forms.ComboBox();
            this.idNumberLabel = new System.Windows.Forms.Label();
            this.idNumberBox = new System.Windows.Forms.TextBox();
            this.statusLabel = new System.Windows.Forms.Label();
            this.buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.saveButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.layoutPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.SuspendLayout();
            // layoutPanel
            this.layoutPanel.ColumnCount = 6;
            this.layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutPanel.Name = "layoutPanel";
            this.layoutPanel.Padding = new System.Windows.Forms.Padding(20, 18, 20, 20);
            this.layoutPanel.RowCount = 11;
            this.layoutPanel.TabIndex = 0;
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(6, 0, 8, 2);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Add borrower";
            this.layoutPanel.Controls.Add(this.titleLabel, 0, 0);
            this.layoutPanel.SetColumnSpan(this.titleLabel, 6);
            // accountLabel
            this.accountLabel.AutoSize = true;
            this.accountLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.accountLabel.Margin = new System.Windows.Forms.Padding(8, 0, 8, 6);
            this.accountLabel.Name = "accountLabel";
            this.accountLabel.TabIndex = 1;
            this.accountLabel.Text = "Fields marked * are required.";
            this.accountLabel.ForeColor = System.Drawing.Color.FromArgb(83, 102, 119);
            this.layoutPanel.Controls.Add(this.accountLabel, 0, 1);
            this.layoutPanel.SetColumnSpan(this.accountLabel, 6);
            // firstNameLabel
            this.firstNameLabel.AutoSize = true;
            this.firstNameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.firstNameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.firstNameLabel.Margin = new System.Windows.Forms.Padding(8, 14, 8, 5);
            this.firstNameLabel.Name = "firstNameLabel";
            this.firstNameLabel.TabIndex = 2;
            this.firstNameLabel.Text = "First name *";
            this.layoutPanel.Controls.Add(this.firstNameLabel, 0, 2);
            this.layoutPanel.SetColumnSpan(this.firstNameLabel, 2);
            // firstNameBox
            this.firstNameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.firstNameBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.firstNameBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.firstNameBox.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.firstNameBox.MaxLength = 100;
            this.firstNameBox.Name = "firstNameBox";
            this.firstNameBox.TabIndex = 3;
            this.layoutPanel.Controls.Add(this.firstNameBox, 0, 3);
            this.layoutPanel.SetColumnSpan(this.firstNameBox, 2);
            // middleNameLabel
            this.middleNameLabel.AutoSize = true;
            this.middleNameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.middleNameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.middleNameLabel.Margin = new System.Windows.Forms.Padding(8, 14, 8, 5);
            this.middleNameLabel.Name = "middleNameLabel";
            this.middleNameLabel.TabIndex = 4;
            this.middleNameLabel.Text = "Middle name (optional)";
            this.layoutPanel.Controls.Add(this.middleNameLabel, 2, 2);
            this.layoutPanel.SetColumnSpan(this.middleNameLabel, 2);
            // middleNameBox
            this.middleNameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.middleNameBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.middleNameBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.middleNameBox.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.middleNameBox.MaxLength = 100;
            this.middleNameBox.Name = "middleNameBox";
            this.middleNameBox.TabIndex = 5;
            this.layoutPanel.Controls.Add(this.middleNameBox, 2, 3);
            this.layoutPanel.SetColumnSpan(this.middleNameBox, 2);
            // lastNameLabel
            this.lastNameLabel.AutoSize = true;
            this.lastNameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lastNameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lastNameLabel.Margin = new System.Windows.Forms.Padding(8, 14, 8, 5);
            this.lastNameLabel.Name = "lastNameLabel";
            this.lastNameLabel.TabIndex = 6;
            this.lastNameLabel.Text = "Last name *";
            this.layoutPanel.Controls.Add(this.lastNameLabel, 4, 2);
            this.layoutPanel.SetColumnSpan(this.lastNameLabel, 2);
            // lastNameBox
            this.lastNameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lastNameBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.lastNameBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lastNameBox.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lastNameBox.MaxLength = 100;
            this.lastNameBox.Name = "lastNameBox";
            this.lastNameBox.TabIndex = 7;
            this.layoutPanel.Controls.Add(this.lastNameBox, 4, 3);
            this.layoutPanel.SetColumnSpan(this.lastNameBox, 2);
            // phoneLabel
            this.phoneLabel.AutoSize = true;
            this.phoneLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.phoneLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.phoneLabel.Margin = new System.Windows.Forms.Padding(8, 14, 8, 5);
            this.phoneLabel.Name = "phoneLabel";
            this.phoneLabel.TabIndex = 8;
            this.phoneLabel.Text = "Phone";
            this.layoutPanel.Controls.Add(this.phoneLabel, 0, 4);
            this.layoutPanel.SetColumnSpan(this.phoneLabel, 3);
            // phoneBox
            this.phoneBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.phoneBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.phoneBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.phoneBox.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.phoneBox.MaxLength = 30;
            this.phoneBox.Name = "phoneBox";
            this.phoneBox.TabIndex = 9;
            this.layoutPanel.Controls.Add(this.phoneBox, 0, 5);
            this.layoutPanel.SetColumnSpan(this.phoneBox, 3);
            // emailLabel
            this.emailLabel.AutoSize = true;
            this.emailLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.emailLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.emailLabel.Margin = new System.Windows.Forms.Padding(8, 14, 8, 5);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.TabIndex = 10;
            this.emailLabel.Text = "Email";
            this.layoutPanel.Controls.Add(this.emailLabel, 3, 4);
            this.layoutPanel.SetColumnSpan(this.emailLabel, 3);
            // emailBox
            this.emailBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.emailBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.emailBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.emailBox.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.emailBox.MaxLength = 150;
            this.emailBox.Name = "emailBox";
            this.emailBox.TabIndex = 11;
            this.layoutPanel.Controls.Add(this.emailBox, 3, 5);
            this.layoutPanel.SetColumnSpan(this.emailBox, 3);
            // addressLabel
            this.addressLabel.AutoSize = true;
            this.addressLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addressLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.addressLabel.Margin = new System.Windows.Forms.Padding(8, 14, 8, 5);
            this.addressLabel.Name = "addressLabel";
            this.addressLabel.TabIndex = 12;
            this.addressLabel.Text = "Address";
            this.layoutPanel.Controls.Add(this.addressLabel, 0, 6);
            this.layoutPanel.SetColumnSpan(this.addressLabel, 6);
            // addressBox
            this.addressBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.addressBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addressBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.addressBox.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.addressBox.Multiline = true;
            this.addressBox.Name = "addressBox";
            this.addressBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.addressBox.TabIndex = 13;
            this.layoutPanel.Controls.Add(this.addressBox, 0, 7);
            this.layoutPanel.SetColumnSpan(this.addressBox, 6);
            // idTypeLabel
            this.idTypeLabel.AutoSize = true;
            this.idTypeLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.idTypeLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.idTypeLabel.Margin = new System.Windows.Forms.Padding(8, 14, 8, 5);
            this.idTypeLabel.Name = "idTypeLabel";
            this.idTypeLabel.TabIndex = 14;
            this.idTypeLabel.Text = "Identification type *";
            this.layoutPanel.Controls.Add(this.idTypeLabel, 0, 8);
            this.layoutPanel.SetColumnSpan(this.idTypeLabel, 3);
            // idTypeBox
            this.idTypeBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.idTypeBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.idTypeBox.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.idTypeBox.MaxLength = 50;
            this.idTypeBox.Name = "idTypeBox";
            this.idTypeBox.TabIndex = 15;
            this.idTypeBox.Items.AddRange(new object[] { "Philippine National ID", "Passport", "Driver's License", "UMID", "Voter's ID", "Other" });
            this.layoutPanel.Controls.Add(this.idTypeBox, 0, 9);
            this.layoutPanel.SetColumnSpan(this.idTypeBox, 3);
            // idNumberLabel
            this.idNumberLabel.AutoSize = true;
            this.idNumberLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.idNumberLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.idNumberLabel.Margin = new System.Windows.Forms.Padding(8, 14, 8, 5);
            this.idNumberLabel.Name = "idNumberLabel";
            this.idNumberLabel.TabIndex = 16;
            this.idNumberLabel.Text = "Identification number *";
            this.layoutPanel.Controls.Add(this.idNumberLabel, 3, 8);
            this.layoutPanel.SetColumnSpan(this.idNumberLabel, 3);
            // idNumberBox
            this.idNumberBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.idNumberBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.idNumberBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.idNumberBox.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.idNumberBox.MaxLength = 50;
            this.idNumberBox.Name = "idNumberBox";
            this.idNumberBox.TabIndex = 17;
            this.layoutPanel.Controls.Add(this.idNumberBox, 3, 9);
            this.layoutPanel.SetColumnSpan(this.idNumberBox, 3);
            // statusLabel
            this.statusLabel.AutoSize = true;
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(169, 43, 43);
            this.statusLabel.Margin = new System.Windows.Forms.Padding(8, 16, 8, 0);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.TabIndex = 18;
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.layoutPanel.Controls.Add(this.statusLabel, 0, 10);
            this.layoutPanel.SetColumnSpan(this.statusLabel, 3);
            // buttonPanel
            this.buttonPanel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.buttonPanel.AutoSize = true;
            this.buttonPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonPanel.Margin = new System.Windows.Forms.Padding(0, 20, 8, 0);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.TabIndex = 19;
            this.buttonPanel.WrapContents = false;
            this.layoutPanel.Controls.Add(this.buttonPanel, 3, 10);
            this.layoutPanel.SetColumnSpan(this.buttonPanel, 3);
            // saveButton
            this.saveButton.BackColor = System.Drawing.Color.FromArgb(20, 132, 113);
            this.saveButton.FlatAppearance.BorderSize = 0;
            this.saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.saveButton.ForeColor = System.Drawing.Color.White;
            this.saveButton.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(138, 40);
            this.saveButton.TabIndex = 0;
            this.saveButton.Text = "Add borrower";
            this.saveButton.UseVisualStyleBackColor = false;
            this.saveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // cancelButton
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelButton.Margin = new System.Windows.Forms.Padding(0);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(92, 40);
            this.cancelButton.TabIndex = 1;
            this.cancelButton.Text = "Cancel";
            this.buttonPanel.Controls.Add(this.saveButton);
            this.buttonPanel.Controls.Add(this.cancelButton);
            // BorrowerEditorForm
            this.AcceptButton = this.saveButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(692, 498);
            this.Controls.Add(this.layoutPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(630, 520);
            this.Name = "BorrowerEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cash-A-Bay | Add Borrower";
            this.layoutPanel.ResumeLayout(false);
            this.layoutPanel.PerformLayout();
            this.buttonPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
