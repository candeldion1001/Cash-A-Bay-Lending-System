namespace LendingSystem.UI
{
    partial class BorrowerRegistrationForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layoutPanel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Label titleLabel, subtitleLabel, firstNameLabel, middleNameLabel, lastNameLabel;
        private System.Windows.Forms.Label usernameLabel, passwordLabel, confirmLabel, statusLabel;
        private System.Windows.Forms.TextBox firstNameBox, middleNameBox, lastNameBox, usernameBox, passwordBox, confirmBox;
        private System.Windows.Forms.CheckBox showPasswordCheckBox;
        private System.Windows.Forms.Button registerButton, cancelButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.layoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.firstNameLabel = new System.Windows.Forms.Label();
            this.middleNameLabel = new System.Windows.Forms.Label();
            this.lastNameLabel = new System.Windows.Forms.Label();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.confirmLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.firstNameBox = new System.Windows.Forms.TextBox();
            this.middleNameBox = new System.Windows.Forms.TextBox();
            this.lastNameBox = new System.Windows.Forms.TextBox();
            this.usernameBox = new System.Windows.Forms.TextBox();
            this.passwordBox = new System.Windows.Forms.TextBox();
            this.confirmBox = new System.Windows.Forms.TextBox();
            this.showPasswordCheckBox = new System.Windows.Forms.CheckBox();
            this.registerButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.Text = "Cash-A-Bay | Borrower registration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ClientSize = new System.Drawing.Size(520, 680);
            this.MinimumSize = new System.Drawing.Size(480, 620);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutPanel.Padding = new System.Windows.Forms.Padding(20);
            this.layoutPanel.ColumnCount = 1;
            this.layoutPanel.RowCount = 2;
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));

            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.AutoScroll = true;
            this.contentPanel.Padding = new System.Windows.Forms.Padding(8);

            this.titleLabel.Text = "Borrower account";
            this.titleLabel.Location = new System.Drawing.Point(8, 18);
            this.titleLabel.Size = new System.Drawing.Size(430, 38);
            this.titleLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.contentPanel.Controls.Add(this.titleLabel);

            this.subtitleLabel.Text = "Register to use Cash-A-Bay. Admin approval is required.";
            this.subtitleLabel.Location = new System.Drawing.Point(10, 60);
            this.subtitleLabel.Size = new System.Drawing.Size(428, 32);
            this.subtitleLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.contentPanel.Controls.Add(this.subtitleLabel);

            AddField(this.firstNameLabel, this.firstNameBox, "FIRST NAME *", 105, 0);
            AddField(this.middleNameLabel, this.middleNameBox, "MIDDLE NAME (OPTIONAL)", 170, 1);
            AddField(this.lastNameLabel, this.lastNameBox, "LAST NAME *", 235, 2);
            AddField(this.usernameLabel, this.usernameBox, "USERNAME *", 300, 3);
            AddField(this.passwordLabel, this.passwordBox, "PASSWORD (MIN. 10 CHARACTERS) *", 365, 4);
            this.passwordBox.UseSystemPasswordChar = true;
            this.showPasswordCheckBox.Text = "Show password";
            this.showPasswordCheckBox.AutoSize = true;
            this.showPasswordCheckBox.Location = new System.Drawing.Point(10, 417);
            this.showPasswordCheckBox.TabIndex = 5;
            this.showPasswordCheckBox.CheckedChanged += new System.EventHandler(this.ShowPasswordCheckBox_CheckedChanged);
            this.contentPanel.Controls.Add(this.showPasswordCheckBox);
            AddField(this.confirmLabel, this.confirmBox, "CONFIRM PASSWORD *", 450, 6);
            this.confirmBox.UseSystemPasswordChar = true;
            this.statusLabel.Location = new System.Drawing.Point(10, 520);
            this.statusLabel.Size = new System.Drawing.Size(428, 46);
            this.statusLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(178, 55, 55);
            this.contentPanel.Controls.Add(this.statusLabel);

            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.buttonPanel.WrapContents = false;
            this.buttonPanel.Margin = new System.Windows.Forms.Padding(0);
            SetupButton(this.cancelButton, "Cancel", false);
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            SetupButton(this.registerButton, "Create borrower account", true);
            this.registerButton.Click += new System.EventHandler(this.RegisterButton_Click);
            this.registerButton.TabIndex = 7;
            this.buttonPanel.Controls.Add(this.registerButton);
            this.cancelButton.TabIndex = 8;
            this.buttonPanel.Controls.Add(this.cancelButton);

            this.layoutPanel.Controls.Add(this.contentPanel, 0, 0);
            this.layoutPanel.Controls.Add(this.buttonPanel, 0, 1);
            this.Controls.Add(this.layoutPanel);
            this.AcceptButton = this.registerButton;
            this.CancelButton = this.cancelButton;
            this.ResumeLayout(false);
        }

        private void AddField(System.Windows.Forms.Label label, System.Windows.Forms.TextBox textBox,
            string labelText, int top, int tabIndex)
        {
            label.Text = labelText;
            label.Location = new System.Drawing.Point(10, top);
            label.Size = new System.Drawing.Size(428, 18);
            label.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            label.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            label.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.contentPanel.Controls.Add(label);

            textBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            textBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            textBox.Location = new System.Drawing.Point(8, top + 22);
            textBox.Size = new System.Drawing.Size(430, 27);
            textBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox.TabIndex = tabIndex;
            this.contentPanel.Controls.Add(textBox);
        }

        private void SetupButton(System.Windows.Forms.Button button, string text, bool primary)
        {
            button.Text = text;
            button.Size = new System.Drawing.Size(primary ? 230 : 100, 40);
            button.Margin = new System.Windows.Forms.Padding(8, 4, 0, 4);
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.BackColor = primary ? System.Drawing.Color.FromArgb(20, 132, 113) : System.Drawing.Color.White;
            button.ForeColor = primary ? System.Drawing.Color.White : System.Drawing.Color.FromArgb(35, 48, 60);
            if (primary) button.FlatAppearance.BorderSize = 0;
        }
    }
}
