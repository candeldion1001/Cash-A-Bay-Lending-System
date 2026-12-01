namespace LendingSystem.UI
{
    partial class UserEditorForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label headingLabel;
        private System.Windows.Forms.Label usernameCaptionLabel;
        private System.Windows.Forms.TextBox usernameBox;
        private System.Windows.Forms.Label nameCaptionLabel;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.Label roleCaptionLabel;
        private System.Windows.Forms.ComboBox roleBox;
        private System.Windows.Forms.Label passwordCaptionLabel;
        private System.Windows.Forms.TextBox passwordBox;
        private System.Windows.Forms.CheckBox showPasswordCheckBox;
        private System.Windows.Forms.Label confirmCaptionLabel;
        private System.Windows.Forms.TextBox confirmBox;
        private System.Windows.Forms.CheckBox activeBox;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button saveButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.headingLabel = new System.Windows.Forms.Label();
            this.usernameCaptionLabel = new System.Windows.Forms.Label();
            this.usernameBox = new System.Windows.Forms.TextBox();
            this.nameCaptionLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.roleCaptionLabel = new System.Windows.Forms.Label();
            this.roleBox = new System.Windows.Forms.ComboBox();
            this.passwordCaptionLabel = new System.Windows.Forms.Label();
            this.passwordBox = new System.Windows.Forms.TextBox();
            this.showPasswordCheckBox = new System.Windows.Forms.CheckBox();
            this.confirmCaptionLabel = new System.Windows.Forms.Label();
            this.confirmBox = new System.Windows.Forms.TextBox();
            this.activeBox = new System.Windows.Forms.CheckBox();
            this.cancelButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // headingLabel
            this.headingLabel.AutoSize = true;
            this.headingLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.headingLabel.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.headingLabel.Location = new System.Drawing.Point(28, 24);
            this.headingLabel.Name = "headingLabel";
            this.headingLabel.Size = new System.Drawing.Size(186, 32);
            this.headingLabel.TabIndex = 0;
            this.headingLabel.Text = "Update account";
            // usernameCaptionLabel
            this.usernameCaptionLabel.AutoSize = true;
            this.usernameCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.usernameCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.usernameCaptionLabel.Location = new System.Drawing.Point(30, 62);
            this.usernameCaptionLabel.Name = "usernameCaptionLabel";
            this.usernameCaptionLabel.Size = new System.Drawing.Size(67, 15);
            this.usernameCaptionLabel.TabIndex = 1;
            this.usernameCaptionLabel.Text = "USERNAME";
            // usernameBox
            this.usernameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.usernameBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.usernameBox.Location = new System.Drawing.Point(28, 85);
            this.usernameBox.Name = "usernameBox";
            this.usernameBox.Size = new System.Drawing.Size(410, 25);
            this.usernameBox.TabIndex = 2;
            // nameCaptionLabel
            this.nameCaptionLabel.AutoSize = true;
            this.nameCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.nameCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.nameCaptionLabel.Location = new System.Drawing.Point(30, 132);
            this.nameCaptionLabel.Name = "nameCaptionLabel";
            this.nameCaptionLabel.Size = new System.Drawing.Size(88, 15);
            this.nameCaptionLabel.TabIndex = 3;
            this.nameCaptionLabel.Text = "DISPLAY NAME";
            // nameBox
            this.nameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nameBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nameBox.Location = new System.Drawing.Point(28, 155);
            this.nameBox.Name = "nameBox";
            this.nameBox.Size = new System.Drawing.Size(410, 25);
            this.nameBox.TabIndex = 4;
            // roleCaptionLabel
            this.roleCaptionLabel.AutoSize = true;
            this.roleCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.roleCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.roleCaptionLabel.Location = new System.Drawing.Point(30, 202);
            this.roleCaptionLabel.Name = "roleCaptionLabel";
            this.roleCaptionLabel.Size = new System.Drawing.Size(33, 15);
            this.roleCaptionLabel.TabIndex = 5;
            this.roleCaptionLabel.Text = "ROLE";
            // roleBox
            this.roleBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.roleBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.roleBox.FormattingEnabled = true;
            this.roleBox.Items.AddRange(new object[] { "Admin", "Loan Officer", "Cashier", "Borrower" });
            this.roleBox.Location = new System.Drawing.Point(28, 225);
            this.roleBox.Name = "roleBox";
            this.roleBox.Size = new System.Drawing.Size(410, 25);
            this.roleBox.TabIndex = 6;
            // passwordCaptionLabel
            this.passwordCaptionLabel.AutoSize = true;
            this.passwordCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.passwordCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.passwordCaptionLabel.Location = new System.Drawing.Point(30, 272);
            this.passwordCaptionLabel.Name = "passwordCaptionLabel";
            this.passwordCaptionLabel.Size = new System.Drawing.Size(166, 15);
            this.passwordCaptionLabel.TabIndex = 7;
            this.passwordCaptionLabel.Text = "NEW PASSWORD (OPTIONAL)";
            // passwordBox
            this.passwordBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.passwordBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.passwordBox.Location = new System.Drawing.Point(28, 295);
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.Size = new System.Drawing.Size(410, 25);
            this.passwordBox.TabIndex = 8;
            this.passwordBox.UseSystemPasswordChar = true;
            // confirmCaptionLabel
            this.confirmCaptionLabel.AutoSize = true;
            this.confirmCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.confirmCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.confirmCaptionLabel.Location = new System.Drawing.Point(30, 360);
            this.confirmCaptionLabel.Name = "confirmCaptionLabel";
            this.confirmCaptionLabel.Size = new System.Drawing.Size(120, 15);
            this.confirmCaptionLabel.TabIndex = 10;
            this.confirmCaptionLabel.Text = "CONFIRM PASSWORD";
            // confirmBox
            this.confirmBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.confirmBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.confirmBox.Location = new System.Drawing.Point(28, 383);
            this.confirmBox.Name = "confirmBox";
            this.confirmBox.Size = new System.Drawing.Size(410, 25);
            this.confirmBox.TabIndex = 11;
            this.confirmBox.UseSystemPasswordChar = true;
            // showPasswordCheckBox
            this.showPasswordCheckBox.AutoSize = true;
            this.showPasswordCheckBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.showPasswordCheckBox.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.showPasswordCheckBox.Location = new System.Drawing.Point(28, 329);
            this.showPasswordCheckBox.Name = "showPasswordCheckBox";
            this.showPasswordCheckBox.Size = new System.Drawing.Size(102, 19);
            this.showPasswordCheckBox.TabIndex = 9;
            this.showPasswordCheckBox.Text = "Show password";
            this.showPasswordCheckBox.UseVisualStyleBackColor = true;
            this.showPasswordCheckBox.CheckedChanged += new System.EventHandler(this.ShowPasswordCheckBox_CheckedChanged);
            // activeBox
            this.activeBox.AutoSize = true;
            this.activeBox.Checked = true;
            this.activeBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.activeBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.activeBox.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.activeBox.Location = new System.Drawing.Point(29, 420);
            this.activeBox.Name = "activeBox";
            this.activeBox.Size = new System.Drawing.Size(119, 21);
            this.activeBox.TabIndex = 12;
            this.activeBox.Text = "Account is active";
            this.activeBox.UseVisualStyleBackColor = true;
            // cancelButton
            this.cancelButton.BackColor = System.Drawing.Color.White;
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelButton.Location = new System.Drawing.Point(248, 448);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(90, 38);
            this.cancelButton.TabIndex = 13;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = false;
            // saveButton
            this.saveButton.BackColor = System.Drawing.Color.FromArgb(20, 132, 113);
            this.saveButton.FlatAppearance.BorderSize = 0;
            this.saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveButton.ForeColor = System.Drawing.Color.White;
            this.saveButton.Location = new System.Drawing.Point(346, 448);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(92, 38);
            this.saveButton.TabIndex = 14;
            this.saveButton.Text = "Save changes";
            this.saveButton.UseVisualStyleBackColor = false;
            this.saveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // UserEditorForm
            this.AcceptButton = this.saveButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(470, 510);
            this.Controls.Add(this.headingLabel);
            this.Controls.Add(this.usernameCaptionLabel);
            this.Controls.Add(this.usernameBox);
            this.Controls.Add(this.nameCaptionLabel);
            this.Controls.Add(this.nameBox);
            this.Controls.Add(this.roleCaptionLabel);
            this.Controls.Add(this.roleBox);
            this.Controls.Add(this.passwordCaptionLabel);
            this.Controls.Add(this.passwordBox);
            this.Controls.Add(this.showPasswordCheckBox);
            this.Controls.Add(this.confirmCaptionLabel);
            this.Controls.Add(this.confirmBox);
            this.Controls.Add(this.activeBox);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.saveButton);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UserEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit user";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
