namespace LendingSystem.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.Panel workspacePanel;
        private System.Windows.Forms.Label brandLabel;
        private System.Windows.Forms.Label brandCaptionLabel;
        private System.Windows.Forms.Label userLabel;
        private System.Windows.Forms.Button manageUsersButton;
        private System.Windows.Forms.Button manageBorrowersButton;
        private System.Windows.Forms.Button signOutButton;
        private System.Windows.Forms.Label greetingLabel;
        private System.Windows.Forms.Label introLabel;
        private System.Windows.Forms.Panel welcomeCard;
        private System.Windows.Forms.Label roleTitleLabel;
        private System.Windows.Forms.Label roleDescriptionLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.sidebarPanel = new System.Windows.Forms.Panel();
            this.workspacePanel = new System.Windows.Forms.Panel();
            this.brandLabel = new System.Windows.Forms.Label();
            this.brandCaptionLabel = new System.Windows.Forms.Label();
            this.userLabel = new System.Windows.Forms.Label();
            this.manageUsersButton = new System.Windows.Forms.Button();
            this.manageBorrowersButton = new System.Windows.Forms.Button();
            this.signOutButton = new System.Windows.Forms.Button();
            this.greetingLabel = new System.Windows.Forms.Label();
            this.introLabel = new System.Windows.Forms.Label();
            this.welcomeCard = new System.Windows.Forms.Panel();
            this.roleTitleLabel = new System.Windows.Forms.Label();
            this.roleDescriptionLabel = new System.Windows.Forms.Label();
            this.sidebarPanel.SuspendLayout();
            this.workspacePanel.SuspendLayout();
            this.welcomeCard.SuspendLayout();
            this.SuspendLayout();
            // sidebarPanel
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(20, 42, 61);
            this.sidebarPanel.Controls.Add(this.brandLabel);
            this.sidebarPanel.Controls.Add(this.brandCaptionLabel);
            this.sidebarPanel.Controls.Add(this.userLabel);
            this.sidebarPanel.Controls.Add(this.manageUsersButton);
            this.sidebarPanel.Controls.Add(this.manageBorrowersButton);
            this.sidebarPanel.Controls.Add(this.signOutButton);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new System.Drawing.Size(238, 700);
            this.sidebarPanel.TabIndex = 0;
            // workspacePanel
            this.workspacePanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);
            this.workspacePanel.Controls.Add(this.greetingLabel);
            this.workspacePanel.Controls.Add(this.introLabel);
            this.workspacePanel.Controls.Add(this.welcomeCard);
            this.workspacePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.workspacePanel.Location = new System.Drawing.Point(238, 0);
            this.workspacePanel.Name = "workspacePanel";
            this.workspacePanel.Padding = new System.Windows.Forms.Padding(48, 42, 48, 36);
            this.workspacePanel.Size = new System.Drawing.Size(862, 700);
            this.workspacePanel.TabIndex = 1;
            // brandLabel
            this.brandLabel.AutoSize = true;
            this.brandLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.brandLabel.ForeColor = System.Drawing.Color.White;
            this.brandLabel.Location = new System.Drawing.Point(20, 27);
            this.brandLabel.Name = "brandLabel";
            this.brandLabel.Size = new System.Drawing.Size(154, 32);
            this.brandLabel.TabIndex = 0;
            this.brandLabel.Text = "CASH-A-BAY";
            // brandCaptionLabel
            this.brandCaptionLabel.AutoSize = true;
            this.brandCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.brandCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(172, 196, 210);
            this.brandCaptionLabel.Location = new System.Drawing.Point(22, 62);
            this.brandCaptionLabel.Name = "brandCaptionLabel";
            this.brandCaptionLabel.Size = new System.Drawing.Size(100, 15);
            this.brandCaptionLabel.TabIndex = 1;
            this.brandCaptionLabel.Text = "LENDING SYSTEM";
            // userLabel
            this.userLabel.ForeColor = System.Drawing.Color.White;
            this.userLabel.Location = new System.Drawing.Point(20, 125);
            this.userLabel.Name = "userLabel";
            this.userLabel.Size = new System.Drawing.Size(190, 50);
            this.userLabel.TabIndex = 2;
            this.userLabel.Text = "Administrator\r\nAdmin";
            // manageUsersButton
            this.manageUsersButton.BackColor = System.Drawing.Color.FromArgb(20, 132, 113);
            this.manageUsersButton.FlatAppearance.BorderSize = 0;
            this.manageUsersButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.manageUsersButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.manageUsersButton.ForeColor = System.Drawing.Color.White;
            this.manageUsersButton.Location = new System.Drawing.Point(15, 205);
            this.manageUsersButton.Name = "manageUsersButton";
            this.manageUsersButton.Size = new System.Drawing.Size(190, 44);
            this.manageUsersButton.TabIndex = 3;
            this.manageUsersButton.Text = "User management";
            this.manageUsersButton.UseVisualStyleBackColor = false;
            this.manageUsersButton.Click += new System.EventHandler(this.ManageUsersButton_Click);
            // manageBorrowersButton
            this.manageBorrowersButton.BackColor = System.Drawing.Color.FromArgb(20, 132, 113);
            this.manageBorrowersButton.FlatAppearance.BorderSize = 0;
            this.manageBorrowersButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.manageBorrowersButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.manageBorrowersButton.ForeColor = System.Drawing.Color.White;
            this.manageBorrowersButton.Location = new System.Drawing.Point(15, 262);
            this.manageBorrowersButton.Name = "manageBorrowersButton";
            this.manageBorrowersButton.Size = new System.Drawing.Size(190, 44);
            this.manageBorrowersButton.TabIndex = 4;
            this.manageBorrowersButton.Text = "Customers";
            this.manageBorrowersButton.UseVisualStyleBackColor = false;
            this.manageBorrowersButton.Click += new System.EventHandler(this.ManageBorrowersButton_Click);
            // signOutButton
            this.signOutButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.signOutButton.BackColor = System.Drawing.Color.White;
            this.signOutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.signOutButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.signOutButton.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.signOutButton.Location = new System.Drawing.Point(15, 640);
            this.signOutButton.Name = "signOutButton";
            this.signOutButton.Size = new System.Drawing.Size(190, 42);
            this.signOutButton.TabIndex = 4;
            this.signOutButton.Text = "Sign out";
            this.signOutButton.UseVisualStyleBackColor = false;
            this.signOutButton.Click += new System.EventHandler(this.SignOutButton_Click);
            // greetingLabel
            this.greetingLabel.AutoSize = true;
            this.greetingLabel.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.greetingLabel.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.greetingLabel.Location = new System.Drawing.Point(48, 42);
            this.greetingLabel.Name = "greetingLabel";
            this.greetingLabel.Size = new System.Drawing.Size(313, 42);
            this.greetingLabel.TabIndex = 0;
            this.greetingLabel.Text = "Good day, Administrator";
            // introLabel
            this.introLabel.AutoSize = true;
            this.introLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.introLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.introLabel.Location = new System.Drawing.Point(50, 90);
            this.introLabel.Name = "introLabel";
            this.introLabel.Size = new System.Drawing.Size(314, 19);
            this.introLabel.TabIndex = 1;
            this.introLabel.Text = "You are signed in to Cash-A-Bay Lending System.";
            // welcomeCard
            this.welcomeCard.BackColor = System.Drawing.Color.White;
            this.welcomeCard.Controls.Add(this.roleTitleLabel);
            this.welcomeCard.Controls.Add(this.roleDescriptionLabel);
            this.welcomeCard.Location = new System.Drawing.Point(48, 150);
            this.welcomeCard.Name = "welcomeCard";
            this.welcomeCard.Size = new System.Drawing.Size(650, 175);
            this.welcomeCard.TabIndex = 2;
            // roleTitleLabel
            this.roleTitleLabel.AutoSize = true;
            this.roleTitleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.roleTitleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.roleTitleLabel.Location = new System.Drawing.Point(25, 24);
            this.roleTitleLabel.Name = "roleTitleLabel";
            this.roleTitleLabel.Size = new System.Drawing.Size(147, 30);
            this.roleTitleLabel.TabIndex = 0;
            this.roleTitleLabel.Text = "Admin access";
            // roleDescriptionLabel
            this.roleDescriptionLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.roleDescriptionLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.roleDescriptionLabel.Location = new System.Drawing.Point(27, 65);
            this.roleDescriptionLabel.Name = "roleDescriptionLabel";
            this.roleDescriptionLabel.Size = new System.Drawing.Size(570, 55);
            this.roleDescriptionLabel.TabIndex = 1;
            this.roleDescriptionLabel.Text = "Manage staff and account access from User management.";
            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.workspacePanel);
            this.Controls.Add(this.sidebarPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(920, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cash-A-Bay | Workspace";
            this.sidebarPanel.ResumeLayout(false);
            this.sidebarPanel.PerformLayout();
            this.welcomeCard.ResumeLayout(false);
            this.welcomeCard.PerformLayout();
            this.workspacePanel.ResumeLayout(false);
            this.workspacePanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
