namespace LendingSystem.UI
{
    partial class BorrowerEditorForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label accountLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameBox;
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
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.titleLabel = new System.Windows.Forms.Label();
            this.accountLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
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
            this.saveButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.titleLabel.Location = new System.Drawing.Point(24, 18);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(216, 36);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Borrower details";
            // accountLabel
            this.accountLabel.AutoSize = true;
            this.accountLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.accountLabel.Location = new System.Drawing.Point(28, 61);
            this.accountLabel.Name = "accountLabel";
            this.accountLabel.Size = new System.Drawing.Size(174, 15);
            this.accountLabel.TabIndex = 1;
            this.accountLabel.Text = "No borrower login is linked to this record.";
            // nameLabel
            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.nameLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.nameLabel.Location = new System.Drawing.Point(28, 98);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(73, 15);
            this.nameLabel.TabIndex = 2;
            this.nameLabel.Text = "FULL NAME *";
            // nameBox
            this.nameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nameBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nameBox.Location = new System.Drawing.Point(28, 119);
            this.nameBox.MaxLength = 100;
            this.nameBox.Name = "nameBox";
            this.nameBox.Size = new System.Drawing.Size(474, 25);
            this.nameBox.TabIndex = 3;
            // phoneLabel
            this.phoneLabel.AutoSize = true;
            this.phoneLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.phoneLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.phoneLabel.Location = new System.Drawing.Point(28, 158);
            this.phoneLabel.Name = "phoneLabel";
            this.phoneLabel.Size = new System.Drawing.Size(51, 15);
            this.phoneLabel.TabIndex = 4;
            this.phoneLabel.Text = "PHONE";
            // phoneBox
            this.phoneBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.phoneBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.phoneBox.Location = new System.Drawing.Point(28, 179);
            this.phoneBox.MaxLength = 30;
            this.phoneBox.Name = "phoneBox";
            this.phoneBox.Size = new System.Drawing.Size(224, 25);
            this.phoneBox.TabIndex = 5;
            // emailLabel
            this.emailLabel.AutoSize = true;
            this.emailLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.emailLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.emailLabel.Location = new System.Drawing.Point(278, 158);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Size = new System.Drawing.Size(43, 15);
            this.emailLabel.TabIndex = 6;
            this.emailLabel.Text = "EMAIL";
            // emailBox
            this.emailBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.emailBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.emailBox.Location = new System.Drawing.Point(278, 179);
            this.emailBox.MaxLength = 150;
            this.emailBox.Name = "emailBox";
            this.emailBox.Size = new System.Drawing.Size(224, 25);
            this.emailBox.TabIndex = 7;
            // addressLabel
            this.addressLabel.AutoSize = true;
            this.addressLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.addressLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.addressLabel.Location = new System.Drawing.Point(28, 218);
            this.addressLabel.Name = "addressLabel";
            this.addressLabel.Size = new System.Drawing.Size(58, 15);
            this.addressLabel.TabIndex = 8;
            this.addressLabel.Text = "ADDRESS";
            // addressBox
            this.addressBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.addressBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.addressBox.Location = new System.Drawing.Point(28, 239);
            this.addressBox.Multiline = true;
            this.addressBox.Name = "addressBox";
            this.addressBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.addressBox.Size = new System.Drawing.Size(474, 74);
            this.addressBox.TabIndex = 9;
            // idTypeLabel
            this.idTypeLabel.AutoSize = true;
            this.idTypeLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.idTypeLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.idTypeLabel.Location = new System.Drawing.Point(28, 329);
            this.idTypeLabel.Name = "idTypeLabel";
            this.idTypeLabel.Size = new System.Drawing.Size(113, 15);
            this.idTypeLabel.TabIndex = 10;
            this.idTypeLabel.Text = "IDENTIFICATION TYPE *";
            // idTypeBox
            this.idTypeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.idTypeBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.idTypeBox.FormattingEnabled = true;
            this.idTypeBox.Items.AddRange(new object[] { "Philippine National ID", "Passport", "Driver's License", "UMID", "Voter's ID", "Other" });
            this.idTypeBox.Location = new System.Drawing.Point(28, 350);
            this.idTypeBox.MaxLength = 50;
            this.idTypeBox.Name = "idTypeBox";
            this.idTypeBox.Size = new System.Drawing.Size(224, 25);
            this.idTypeBox.TabIndex = 11;
            // idNumberLabel
            this.idNumberLabel.AutoSize = true;
            this.idNumberLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.idNumberLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.idNumberLabel.Location = new System.Drawing.Point(278, 329);
            this.idNumberLabel.Name = "idNumberLabel";
            this.idNumberLabel.Size = new System.Drawing.Size(132, 15);
            this.idNumberLabel.TabIndex = 12;
            this.idNumberLabel.Text = "IDENTIFICATION NUMBER *";
            // idNumberBox
            this.idNumberBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.idNumberBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.idNumberBox.Location = new System.Drawing.Point(278, 350);
            this.idNumberBox.MaxLength = 50;
            this.idNumberBox.Name = "idNumberBox";
            this.idNumberBox.Size = new System.Drawing.Size(224, 25);
            this.idNumberBox.TabIndex = 13;
            // saveButton
            this.saveButton.BackColor = System.Drawing.Color.FromArgb(20, 132, 113);
            this.saveButton.FlatAppearance.BorderSize = 0;
            this.saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveButton.ForeColor = System.Drawing.Color.White;
            this.saveButton.Location = new System.Drawing.Point(302, 403);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(104, 38);
            this.saveButton.TabIndex = 14;
            this.saveButton.Text = "Save record";
            this.saveButton.UseVisualStyleBackColor = false;
            this.saveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // cancelButton
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelButton.Location = new System.Drawing.Point(418, 403);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(84, 38);
            this.cancelButton.TabIndex = 15;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // BorrowerEditorForm
            this.AcceptButton = this.saveButton;
            this.CancelButton = this.cancelButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(532, 465);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.idNumberBox);
            this.Controls.Add(this.idNumberLabel);
            this.Controls.Add(this.idTypeBox);
            this.Controls.Add(this.idTypeLabel);
            this.Controls.Add(this.addressBox);
            this.Controls.Add(this.addressLabel);
            this.Controls.Add(this.emailBox);
            this.Controls.Add(this.emailLabel);
            this.Controls.Add(this.phoneBox);
            this.Controls.Add(this.phoneLabel);
            this.Controls.Add(this.nameBox);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.accountLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BorrowerEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Borrower record";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
