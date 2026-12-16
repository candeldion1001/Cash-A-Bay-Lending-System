namespace LendingSystem.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.Panel workspacePanel;
        private BrandLogo brandLogo;
        private System.Windows.Forms.Label brandLabel;
        private System.Windows.Forms.Label brandCaptionLabel;
        private System.Windows.Forms.Label userLabel;
        private System.Windows.Forms.FlowLayoutPanel navigationPanel;
        private System.Windows.Forms.Button dashboardButton;
        private System.Windows.Forms.Button manageUsersButton;
        private System.Windows.Forms.Button customersButton;
        private System.Windows.Forms.Button loanProductsButton;
        private System.Windows.Forms.Button applicationsButton;
        private System.Windows.Forms.Button creditReviewButton;
        private System.Windows.Forms.Button disbursementsButton;
        private System.Windows.Forms.Button paymentsButton;
        private System.Windows.Forms.Button collectionsButton;
        private System.Windows.Forms.Button reportsButton;
        private System.Windows.Forms.Button calculatorButton;
        private System.Windows.Forms.Button settingsButton;
        private System.Windows.Forms.Button borrowerApplyButton;
        private System.Windows.Forms.Button borrowerLoansButton;
        private System.Windows.Forms.Button borrowerHistoryButton;
        private System.Windows.Forms.Button signOutButton;
        private System.Windows.Forms.Label greetingLabel;
        private System.Windows.Forms.Panel chartPanel;
        private System.Windows.Forms.Label dashboardTitleLabel;
        private System.Windows.Forms.Label dashboardSubtitleLabel;
        private System.Windows.Forms.TableLayoutPanel metricsPanel;
        private System.Windows.Forms.Panel metricOnePanel;
        private System.Windows.Forms.Panel metricTwoPanel;
        private System.Windows.Forms.Panel metricThreePanel;
        private System.Windows.Forms.Panel metricFourPanel;
        private System.Windows.Forms.Label metricOneCaptionLabel;
        private System.Windows.Forms.Label metricTwoCaptionLabel;
        private System.Windows.Forms.Label metricThreeCaptionLabel;
        private System.Windows.Forms.Label metricFourCaptionLabel;
        private System.Windows.Forms.Label metricOneValueLabel;
        private System.Windows.Forms.Label metricTwoValueLabel;
        private System.Windows.Forms.Label metricThreeValueLabel;
        private System.Windows.Forms.Label metricFourValueLabel;
        private System.Windows.Forms.Label recentTitleLabel;
        private LendingGrid recentGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn referenceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn typeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn updatedColumn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.sidebarPanel = new System.Windows.Forms.Panel();
            this.brandLogo = new BrandLogo();
            this.brandLabel = new System.Windows.Forms.Label();
            this.brandCaptionLabel = new System.Windows.Forms.Label();
            this.userLabel = new System.Windows.Forms.Label();
            this.navigationPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.dashboardButton = new System.Windows.Forms.Button();
            this.manageUsersButton = new System.Windows.Forms.Button();
            this.customersButton = new System.Windows.Forms.Button();
            this.loanProductsButton = new System.Windows.Forms.Button();
            this.applicationsButton = new System.Windows.Forms.Button();
            this.creditReviewButton = new System.Windows.Forms.Button();
            this.disbursementsButton = new System.Windows.Forms.Button();
            this.paymentsButton = new System.Windows.Forms.Button();
            this.collectionsButton = new System.Windows.Forms.Button();
            this.reportsButton = new System.Windows.Forms.Button();
            this.calculatorButton = new System.Windows.Forms.Button();
            this.settingsButton = new System.Windows.Forms.Button();
            this.borrowerApplyButton = new System.Windows.Forms.Button();
            this.borrowerLoansButton = new System.Windows.Forms.Button();
            this.borrowerHistoryButton = new System.Windows.Forms.Button();
            this.signOutButton = new System.Windows.Forms.Button();
            this.workspacePanel = new System.Windows.Forms.Panel();
            this.greetingLabel = new System.Windows.Forms.Label();
            this.chartPanel = new System.Windows.Forms.Panel();
            this.dashboardTitleLabel = new System.Windows.Forms.Label();
            this.dashboardSubtitleLabel = new System.Windows.Forms.Label();
            this.metricsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.metricOnePanel = new System.Windows.Forms.Panel();
            this.metricOneCaptionLabel = new System.Windows.Forms.Label();
            this.metricOneValueLabel = new System.Windows.Forms.Label();
            this.metricTwoPanel = new System.Windows.Forms.Panel();
            this.metricTwoCaptionLabel = new System.Windows.Forms.Label();
            this.metricTwoValueLabel = new System.Windows.Forms.Label();
            this.metricThreePanel = new System.Windows.Forms.Panel();
            this.metricThreeCaptionLabel = new System.Windows.Forms.Label();
            this.metricThreeValueLabel = new System.Windows.Forms.Label();
            this.metricFourPanel = new System.Windows.Forms.Panel();
            this.metricFourCaptionLabel = new System.Windows.Forms.Label();
            this.metricFourValueLabel = new System.Windows.Forms.Label();
            this.recentTitleLabel = new System.Windows.Forms.Label();
            this.recentGrid = new LendingGrid();
            this.referenceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.updatedColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sidebarPanel.SuspendLayout();
            this.navigationPanel.SuspendLayout();
            this.workspacePanel.SuspendLayout();
            this.metricsPanel.SuspendLayout();
            this.metricOnePanel.SuspendLayout();
            this.metricTwoPanel.SuspendLayout();
            this.metricThreePanel.SuspendLayout();
            this.metricFourPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.recentGrid)).BeginInit();
            this.SuspendLayout();
            // sidebarPanel
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(20, 42, 61);
            this.sidebarPanel.Controls.Add(this.brandLogo);
            this.sidebarPanel.Controls.Add(this.brandLabel);
            this.sidebarPanel.Controls.Add(this.brandCaptionLabel);
            this.sidebarPanel.Controls.Add(this.userLabel);
            this.sidebarPanel.Controls.Add(this.navigationPanel);
            this.sidebarPanel.Controls.Add(this.signOutButton);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new System.Drawing.Size(245, 740);
            this.sidebarPanel.TabIndex = 0;
            // brandLogo
            this.brandLogo.Location = new System.Drawing.Point(15, 12);
            this.brandLogo.Name = "brandLogo";
            this.brandLogo.Size = new System.Drawing.Size(78, 78);
            // brandLabel
            this.brandLabel.AutoSize = true;
            this.brandLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.brandLabel.ForeColor = System.Drawing.Color.White;
            this.brandLabel.Location = new System.Drawing.Point(100, 28);
            this.brandLabel.Name = "brandLabel";
            this.brandLabel.Size = new System.Drawing.Size(154, 32);
            this.brandLabel.TabIndex = 0;
            this.brandLabel.Text = "CASH-A-BAY";
            // brandCaptionLabel
            this.brandCaptionLabel.AutoSize = true;
            this.brandCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.brandCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(172, 196, 210);
            this.brandCaptionLabel.Location = new System.Drawing.Point(102, 56);
            this.brandCaptionLabel.Name = "brandCaptionLabel";
            this.brandCaptionLabel.Size = new System.Drawing.Size(100, 15);
            this.brandCaptionLabel.TabIndex = 1;
            this.brandCaptionLabel.Text = "LENDING SYSTEM";
            // userLabel
            this.userLabel.ForeColor = System.Drawing.Color.White;
            this.userLabel.Location = new System.Drawing.Point(20, 100);
            this.userLabel.Name = "userLabel";
            this.userLabel.Size = new System.Drawing.Size(205, 44);
            this.userLabel.TabIndex = 2;
            this.userLabel.Text = "Administrator\r\nAdmin";
            // navigationPanel
            this.navigationPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.navigationPanel.AutoScroll = true;
            this.navigationPanel.Controls.Add(this.dashboardButton);
            this.navigationPanel.Controls.Add(this.manageUsersButton);
            this.navigationPanel.Controls.Add(this.customersButton);
            this.navigationPanel.Controls.Add(this.loanProductsButton);
            this.navigationPanel.Controls.Add(this.applicationsButton);
            this.navigationPanel.Controls.Add(this.creditReviewButton);
            this.navigationPanel.Controls.Add(this.disbursementsButton);
            this.navigationPanel.Controls.Add(this.paymentsButton);
            this.navigationPanel.Controls.Add(this.collectionsButton);
            this.navigationPanel.Controls.Add(this.reportsButton);
            this.navigationPanel.Controls.Add(this.calculatorButton);
            this.navigationPanel.Controls.Add(this.settingsButton);
            this.navigationPanel.Controls.Add(this.borrowerApplyButton);
            this.navigationPanel.Controls.Add(this.borrowerLoansButton);
            this.navigationPanel.Controls.Add(this.borrowerHistoryButton);
            this.navigationPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.navigationPanel.Location = new System.Drawing.Point(15, 157);
            this.navigationPanel.Name = "navigationPanel";
            this.navigationPanel.Size = new System.Drawing.Size(224, 515);
            this.navigationPanel.TabIndex = 3;
            this.navigationPanel.WrapContents = false;
            // nav buttons
            ConfigureNavigationButton(this.dashboardButton, "Dashboard", 0, this.DashboardButton_Click);
            ConfigureNavigationButton(this.manageUsersButton, "User management", 1, this.ManageUsersButton_Click);
            ConfigureNavigationButton(this.customersButton, "Customers", 2, this.CustomersButton_Click);
            ConfigureNavigationButton(this.loanProductsButton, "Loan products", 3, this.LoanProductsButton_Click);
            ConfigureNavigationButton(this.applicationsButton, "Loan applications", 4, this.ApplicationsButton_Click);
            ConfigureNavigationButton(this.creditReviewButton, "Credit review", 5, this.CreditReviewButton_Click);
            ConfigureNavigationButton(this.disbursementsButton, "Disbursements", 7, this.DisbursementsButton_Click);
            ConfigureNavigationButton(this.paymentsButton, "Payments and receipts", 8, this.PaymentsButton_Click);
            ConfigureNavigationButton(this.collectionsButton, "Collections", 9, this.CollectionsButton_Click);
            ConfigureNavigationButton(this.reportsButton, "Reports and analytics", 10, this.ReportsButton_Click);
            ConfigureNavigationButton(this.calculatorButton, "Loan calculator", 11, this.CalculatorButton_Click);
            ConfigureNavigationButton(this.settingsButton, "System configuration", 12, this.SettingsButton_Click);
            ConfigureNavigationButton(this.borrowerApplyButton, "Apply for a loan", 13, this.BorrowerApplyButton_Click);
            ConfigureNavigationButton(this.borrowerLoansButton, "My loan status", 14, this.BorrowerLoansButton_Click);
            ConfigureNavigationButton(this.borrowerHistoryButton, "Payment history", 15, this.BorrowerHistoryButton_Click);
            // signOutButton
            this.signOutButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.signOutButton.BackColor = System.Drawing.Color.White;
            this.signOutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.signOutButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.signOutButton.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.signOutButton.Location = new System.Drawing.Point(15, 688);
            this.signOutButton.Name = "signOutButton";
            this.signOutButton.Size = new System.Drawing.Size(210, 38);
            this.signOutButton.TabIndex = 4;
            this.signOutButton.Text = "Sign out";
            this.signOutButton.UseVisualStyleBackColor = false;
            this.signOutButton.Click += new System.EventHandler(this.SignOutButton_Click);
            // workspacePanel
            this.workspacePanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);
            this.workspacePanel.Controls.Add(this.greetingLabel);
            this.workspacePanel.Controls.Add(this.chartPanel);
            this.workspacePanel.Controls.Add(this.dashboardTitleLabel);
            this.workspacePanel.Controls.Add(this.dashboardSubtitleLabel);
            this.workspacePanel.Controls.Add(this.metricsPanel);
            this.workspacePanel.Controls.Add(this.recentTitleLabel);
            this.workspacePanel.Controls.Add(this.recentGrid);
            this.workspacePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.workspacePanel.Location = new System.Drawing.Point(245, 0);
            this.workspacePanel.Name = "workspacePanel";
            this.workspacePanel.Padding = System.Windows.Forms.Padding.Empty;
            this.workspacePanel.Size = new System.Drawing.Size(955, 740);
            this.workspacePanel.TabIndex = 1;
            // greetingLabel
            this.greetingLabel.AutoSize = true;
            this.greetingLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.greetingLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.greetingLabel.Location = new System.Drawing.Point(32, 22);
            this.greetingLabel.Name = "greetingLabel";
            this.greetingLabel.Size = new System.Drawing.Size(129, 19);
            this.greetingLabel.TabIndex = 0;
            this.greetingLabel.Text = "Good day, Administrator";
            // dashboardTitleLabel
            this.dashboardTitleLabel.AutoSize = true;
            this.dashboardTitleLabel.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.dashboardTitleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.dashboardTitleLabel.Location = new System.Drawing.Point(28, 45);
            this.dashboardTitleLabel.Name = "dashboardTitleLabel";
            this.dashboardTitleLabel.Size = new System.Drawing.Size(275, 42);
            this.dashboardTitleLabel.TabIndex = 1;
            this.dashboardTitleLabel.Text = "Admin dashboard";
            // dashboardSubtitleLabel
            this.dashboardSubtitleLabel.AutoSize = true;
            this.dashboardSubtitleLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dashboardSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.dashboardSubtitleLabel.Location = new System.Drawing.Point(32, 91);
            this.dashboardSubtitleLabel.Name = "dashboardSubtitleLabel";
            this.dashboardSubtitleLabel.Size = new System.Drawing.Size(384, 15);
            this.dashboardSubtitleLabel.TabIndex = 2;
            this.dashboardSubtitleLabel.Text = "Loading dashboard…";
            // metricsPanel
            this.metricsPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.metricsPanel.ColumnCount = 4;
            this.metricsPanel.RowCount = 1;
            this.metricsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metricsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metricsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metricsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metricsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.metricsPanel.Controls.Add(this.metricOnePanel);
            this.metricsPanel.Controls.Add(this.metricTwoPanel);
            this.metricsPanel.Controls.Add(this.metricThreePanel);
            this.metricsPanel.Controls.Add(this.metricFourPanel);
            this.metricsPanel.Location = new System.Drawing.Point(0, 128);
            this.metricsPanel.Name = "metricsPanel";
            this.metricsPanel.Size = new System.Drawing.Size(955, 94);
            this.metricsPanel.TabIndex = 3;
            ConfigureMetricPanel(this.metricOnePanel, this.metricOneCaptionLabel, this.metricOneValueLabel, "ACTIVE LOANS", "—", 0);
            ConfigureMetricPanel(this.metricTwoPanel, this.metricTwoCaptionLabel, this.metricTwoValueLabel, "PENDING APPROVALS", "—", 1);
            ConfigureMetricPanel(this.metricThreePanel, this.metricThreeCaptionLabel, this.metricThreeValueLabel, "TODAY'S COLLECTIONS", "—", 2);
            ConfigureMetricPanel(this.metricFourPanel, this.metricFourCaptionLabel, this.metricFourValueLabel, "OVERDUE ACCOUNTS", "—", 3);
            this.chartPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.chartPanel.Name = "chartPanel";
            this.chartPanel.Location = new System.Drawing.Point(0, 234);
            this.chartPanel.Size = new System.Drawing.Size(955, 132);
            this.chartPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.DrawDashboard);
            // recentTitleLabel
            this.recentTitleLabel.AutoSize = true;
            this.recentTitleLabel.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.recentTitleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.recentTitleLabel.Location = new System.Drawing.Point(32, 378);
            this.recentTitleLabel.Name = "recentTitleLabel";
            this.recentTitleLabel.Size = new System.Drawing.Size(202, 28);
            this.recentTitleLabel.TabIndex = 4;
            this.recentTitleLabel.Text = "Recent applications";
            // recentGrid
            this.recentGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.recentGrid.AllowUserToAddRows = false;
            this.recentGrid.AllowUserToDeleteRows = false;
            this.recentGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.referenceColumn, this.customerColumn, this.typeColumn, this.statusColumn, this.updatedColumn});
            this.recentGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.recentGrid.Location = new System.Drawing.Point(0, 418);
            this.recentGrid.MultiSelect = false;
            this.recentGrid.Name = "recentGrid";
            this.recentGrid.ReadOnly = true;
            this.recentGrid.RowHeadersVisible = false;
            this.recentGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.recentGrid.Size = new System.Drawing.Size(955, 322);
            this.recentGrid.TabIndex = 5;
            // recentGrid columns
            this.referenceColumn.HeaderText = "REFERENCE";
            this.referenceColumn.FillWeight = 175F;
            this.customerColumn.HeaderText = "CUSTOMER";
            this.customerColumn.FillWeight = 174F;
            this.typeColumn.HeaderText = "PRODUCT / AMOUNT";
            this.typeColumn.FillWeight = 145F;
            this.statusColumn.HeaderText = "STATUS";
            this.statusColumn.FillWeight = 177F;
            this.updatedColumn.HeaderText = "UPDATED";
            this.updatedColumn.FillWeight = 136F;
            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);
            this.ClientSize = new System.Drawing.Size(1200, 740);
            this.Controls.Add(this.workspacePanel);
            this.Controls.Add(this.sidebarPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 680);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cash-A-Bay | Workspace";
            this.sidebarPanel.ResumeLayout(false);
            this.sidebarPanel.PerformLayout();
            this.navigationPanel.ResumeLayout(false);
            this.workspacePanel.ResumeLayout(false);
            this.workspacePanel.PerformLayout();
            this.metricsPanel.ResumeLayout(true);
            this.metricOnePanel.ResumeLayout(false);
            this.metricOnePanel.PerformLayout();
            this.metricTwoPanel.ResumeLayout(false);
            this.metricTwoPanel.PerformLayout();
            this.metricThreePanel.ResumeLayout(false);
            this.metricThreePanel.PerformLayout();
            this.metricFourPanel.ResumeLayout(false);
            this.metricFourPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.recentGrid)).EndInit();
            this.ResumeLayout(false);
        }

        private void ConfigureNavigationButton(System.Windows.Forms.Button button, string text, int tabIndex, System.EventHandler click)
        {
            button.BackColor = System.Drawing.Color.FromArgb(30, 56, 76);
            button.FlatAppearance.BorderSize = 0;
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            button.ForeColor = System.Drawing.Color.White;
            button.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            button.Name = text.Replace(" ", "") + "Button";
            button.Size = new System.Drawing.Size(205, 31);
            button.TabIndex = tabIndex;
            button.Text = text;
            button.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button.UseVisualStyleBackColor = false;
            button.Click += click;
        }

        private void ConfigureMetricPanel(System.Windows.Forms.Panel panel, System.Windows.Forms.Label caption, System.Windows.Forms.Label value, string captionText, string valueText, int index)
        {
            panel.BackColor = System.Drawing.Color.White;
            panel.Controls.Add(caption);
            panel.Controls.Add(value);
            panel.Dock = System.Windows.Forms.DockStyle.Fill;
            panel.Margin = new System.Windows.Forms.Padding(index * 3, 0, (3 - index) * 3, 0);
            panel.Name = "metricPanel" + index;
            panel.Size = new System.Drawing.Size(205, 90);
            panel.TabIndex = index;
            caption.AutoSize = true;
            caption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            caption.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            caption.Location = new System.Drawing.Point(14, 12);
            caption.Name = "metricCaptionLabel" + index;
            caption.Size = new System.Drawing.Size(90, 15);
            caption.TabIndex = 0;
            caption.Text = captionText;
            value.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            value.AutoSize = false;
            value.AutoEllipsis = true;
            value.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            value.ForeColor = System.Drawing.Color.FromArgb(20, 132, 113);
            value.Location = new System.Drawing.Point(12, 35);
            value.Name = "metricValueLabel" + index;
            value.Size = new System.Drawing.Size(188, 44);
            value.TabIndex = 1;
            value.Text = valueText;
        }
    }
}
