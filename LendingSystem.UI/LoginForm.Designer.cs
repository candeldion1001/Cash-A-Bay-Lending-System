namespace LendingSystem.UI
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel brandPanel;
        private System.Windows.Forms.Panel signInPanel;
        private System.Windows.Forms.Label brandNameLabel;
        private System.Windows.Forms.Label brandCaptionLabel;
        private System.Windows.Forms.Label brandDescriptionLabel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.CheckBox showPasswordCheckBox;
        private System.Windows.Forms.Label messageLabel;
        private System.Windows.Forms.Button signInButton;
        private System.Windows.Forms.LinkLabel registerLink;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.brandPanel = new System.Windows.Forms.Panel();
            this.signInPanel = new System.Windows.Forms.Panel();
            this.brandNameLabel = new System.Windows.Forms.Label();
            this.brandCaptionLabel = new System.Windows.Forms.Label();
            this.brandDescriptionLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.usernameTextBox = new System.Windows.Forms.TextBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.showPasswordCheckBox = new System.Windows.Forms.CheckBox();
            this.messageLabel = new System.Windows.Forms.Label();
            this.signInButton = new System.Windows.Forms.Button();
            this.registerLink = new System.Windows.Forms.LinkLabel();
            this.brandPanel.SuspendLayout();
            this.signInPanel.SuspendLayout();
            this.SuspendLayout();
            // brandPanel
            this.brandPanel.BackColor = System.Drawing.Color.FromArgb(20, 42, 61);
            this.brandPanel.Controls.Add(this.brandNameLabel);
            this.brandPanel.Controls.Add(this.brandCaptionLabel);
            this.brandPanel.Controls.Add(this.brandDescriptionLabel);
            this.brandPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.brandPanel.Location = new System.Drawing.Point(0, 0);
            this.brandPanel.Name = "brandPanel";
            this.brandPanel.Size = new System.Drawing.Size(340, 610);
            this.brandPanel.TabIndex = 0;
            // signInPanel
            this.signInPanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);
            this.signInPanel.Controls.Add(this.titleLabel);
            this.signInPanel.Controls.Add(this.subtitleLabel);
            this.signInPanel.Controls.Add(this.usernameLabel);
            this.signInPanel.Controls.Add(this.usernameTextBox);
            this.signInPanel.Controls.Add(this.passwordLabel);
            this.signInPanel.Controls.Add(this.passwordTextBox);
            this.signInPanel.Controls.Add(this.showPasswordCheckBox);
            this.signInPanel.Controls.Add(this.messageLabel);
            this.signInPanel.Controls.Add(this.signInButton);
            this.signInPanel.Controls.Add(this.registerLink);
            this.signInPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.signInPanel.Location = new System.Drawing.Point(340, 0);
            this.signInPanel.Name = "signInPanel";
            this.signInPanel.Padding = new System.Windows.Forms.Padding(64, 70, 52, 40);
            this.signInPanel.Size = new System.Drawing.Size(640, 610);
            this.signInPanel.TabIndex = 1;
            // brandNameLabel
            this.brandNameLabel.AutoSize = true;
            this.brandNameLabel.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.brandNameLabel.ForeColor = System.Drawing.Color.White;
            this.brandNameLabel.Location = new System.Drawing.Point(40, 130);
            this.brandNameLabel.Name = "brandNameLabel";
            this.brandNameLabel.Size = new System.Drawing.Size(200, 42);
            this.brandNameLabel.TabIndex = 0;
            this.brandNameLabel.Text = "CASH-A-BAY";
            // brandCaptionLabel
            this.brandCaptionLabel.AutoSize = true;
            this.brandCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.brandCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(190, 210, 223);
            this.brandCaptionLabel.Location = new System.Drawing.Point(42, 182);
            this.brandCaptionLabel.Name = "brandCaptionLabel";
            this.brandCaptionLabel.Size = new System.Drawing.Size(190, 50);
            this.brandCaptionLabel.TabIndex = 1;
            this.brandCaptionLabel.Text = "LENDING\r\nMANAGEMENT";
            // brandDescriptionLabel
            this.brandDescriptionLabel.AutoSize = true;
            this.brandDescriptionLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.brandDescriptionLabel.ForeColor = System.Drawing.Color.FromArgb(205, 220, 231);
            this.brandDescriptionLabel.Location = new System.Drawing.Point(42, 270);
            this.brandDescriptionLabel.Name = "brandDescriptionLabel";
            this.brandDescriptionLabel.Size = new System.Drawing.Size(227, 40);
            this.brandDescriptionLabel.TabIndex = 2;
            this.brandDescriptionLabel.Text = "A clear view of every\r\ncustomer, loan, and payment.";
            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.titleLabel.Location = new System.Drawing.Point(61, 82);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(235, 45);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Welcome back";
            // subtitleLabel
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.subtitleLabel.Location = new System.Drawing.Point(64, 137);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(253, 19);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Sign in to continue to Cash-A-Bay.";
            // usernameLabel
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.usernameLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.usernameLabel.Location = new System.Drawing.Point(65, 203);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Size = new System.Drawing.Size(67, 15);
            this.usernameLabel.TabIndex = 2;
            this.usernameLabel.Text = "USERNAME";
            // usernameTextBox
            this.usernameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.usernameTextBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.usernameTextBox.Location = new System.Drawing.Point(64, 229);
            this.usernameTextBox.Name = "usernameTextBox";
            this.usernameTextBox.Size = new System.Drawing.Size(440, 27);
            this.usernameTextBox.TabIndex = 3;
            // passwordLabel
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.passwordLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.passwordLabel.Location = new System.Drawing.Point(65, 283);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(68, 15);
            this.passwordLabel.TabIndex = 4;
            this.passwordLabel.Text = "PASSWORD";
            // passwordTextBox
            this.passwordTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.passwordTextBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.passwordTextBox.Location = new System.Drawing.Point(64, 309);
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.Size = new System.Drawing.Size(440, 27);
            this.passwordTextBox.TabIndex = 5;
            this.passwordTextBox.UseSystemPasswordChar = true;
            // showPasswordCheckBox
            this.showPasswordCheckBox.AutoSize = true;
            this.showPasswordCheckBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.showPasswordCheckBox.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.showPasswordCheckBox.Location = new System.Drawing.Point(64, 342);
            this.showPasswordCheckBox.Name = "showPasswordCheckBox";
            this.showPasswordCheckBox.Size = new System.Drawing.Size(102, 19);
            this.showPasswordCheckBox.TabIndex = 6;
            this.showPasswordCheckBox.Text = "Show password";
            this.showPasswordCheckBox.UseVisualStyleBackColor = true;
            this.showPasswordCheckBox.CheckedChanged += new System.EventHandler(this.ShowPasswordCheckBox_CheckedChanged);
            // messageLabel
            this.messageLabel.ForeColor = System.Drawing.Color.FromArgb(178, 55, 55);
            this.messageLabel.Location = new System.Drawing.Point(65, 376);
            this.messageLabel.Name = "messageLabel";
            this.messageLabel.Size = new System.Drawing.Size(440, 42);
            this.messageLabel.TabIndex = 7;
            // signInButton
            this.signInButton.BackColor = System.Drawing.Color.FromArgb(20, 132, 113);
            this.signInButton.FlatAppearance.BorderSize = 0;
            this.signInButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.signInButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.signInButton.ForeColor = System.Drawing.Color.White;
            this.signInButton.Location = new System.Drawing.Point(64, 434);
            this.signInButton.Name = "signInButton";
            this.signInButton.Size = new System.Drawing.Size(440, 48);
            this.signInButton.TabIndex = 8;
            this.signInButton.Text = "Sign in";
            this.signInButton.UseVisualStyleBackColor = false;
            this.signInButton.Click += new System.EventHandler(this.SignInButton_Click);
            // registerLink
            this.registerLink.AutoSize = true;
            this.registerLink.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.registerLink.LinkColor = System.Drawing.Color.FromArgb(20, 132, 113);
            this.registerLink.Location = new System.Drawing.Point(64, 496);
            this.registerLink.Name = "registerLink";
            this.registerLink.Size = new System.Drawing.Size(149, 15);
            this.registerLink.TabIndex = 9;
            this.registerLink.TabStop = true;
            this.registerLink.Text = "Register as a borrower";
            this.registerLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.RegisterLink_LinkClicked);
            // LoginForm
            this.AcceptButton = this.signInButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);
            this.ClientSize = new System.Drawing.Size(980, 610);
            this.Controls.Add(this.signInPanel);
            this.Controls.Add(this.brandPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cash-A-Bay | Sign in";
            this.brandPanel.ResumeLayout(false);
            this.brandPanel.PerformLayout();
            this.signInPanel.ResumeLayout(false);
            this.signInPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
