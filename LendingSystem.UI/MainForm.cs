using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LendingSystem.Core;
using LendingSystem.Data;

namespace LendingSystem.UI
{
    public partial class MainForm : Form
    {
        private readonly UserService users;
        private readonly BorrowerService borrowers;
        private readonly UserAccount currentUser;
        private readonly LoanProductService products = new LoanProductService(new MySqlLoanProductRepository());
        private readonly LoanApplicationService applications;

        public MainForm() : this(new UserService(new DesignUserRepository()), new UserAccount
        {
            Username = "admin", DisplayName = "Administrator", Role = "Admin", IsActive = true
        }) { }

        internal MainForm(UserService users, UserAccount currentUser)
            : this(users, new BorrowerService(new MySqlBorrowerRepository()), currentUser) { }

        internal MainForm(UserService users, BorrowerService borrowers, UserAccount currentUser)
        {
            this.users = users ?? throw new ArgumentNullException("users");
            this.borrowers = borrowers ?? throw new ArgumentNullException("borrowers");
            this.currentUser = currentUser ?? throw new ArgumentNullException("currentUser");
            applications = new LoanApplicationService(new MySqlLoanApplicationRepository(), products);
            InitializeComponent();
            ConfigureForCurrentUser();
        }

        private void ConfigureForCurrentUser()
        {
            Text = "Cash-A-Bay | " + currentUser.Role + " Workspace";
            userLabel.Text = currentUser.DisplayName + Environment.NewLine + currentUser.Role;
            greetingLabel.Text = "Good day, " + currentUser.DisplayName;

            var isAdmin = HasRole("Admin");
            var isOfficer = HasRole("Loan Officer");
            var isCashier = HasRole("Cashier");
            var isBorrower = HasRole("Borrower");

            manageUsersButton.Visible = isAdmin;
            customersButton.Visible = isAdmin || isOfficer;
            loanProductsButton.Visible = isAdmin;
            applicationsButton.Visible = isAdmin || isOfficer;
            creditReviewButton.Visible = isAdmin || isOfficer;
            portfolioButton.Visible = isAdmin || isOfficer;
            disbursementsButton.Visible = isAdmin || isCashier;
            paymentsButton.Visible = isAdmin || isCashier;
            collectionsButton.Visible = isAdmin || isOfficer || isCashier;
            reportsButton.Visible = isAdmin || isOfficer || isCashier;
            calculatorButton.Visible = !isCashier;
            settingsButton.Visible = isAdmin;
            borrowerApplyButton.Visible = isBorrower;
            borrowerLoansButton.Visible = isBorrower;
            borrowerHistoryButton.Visible = isBorrower;

            dashboardTitleLabel.Text = currentUser.Role + " dashboard";
            dashboardSubtitleLabel.Text = "Sample UI data for demonstration. Actions are placeholders and are not saved.";
            ConfigureDashboardCards(isAdmin, isOfficer, isCashier, isBorrower);
            PopulateRecentItems(isBorrower);
        }

        private bool HasRole(string role)
        {
            return String.Equals(currentUser.Role, role, StringComparison.OrdinalIgnoreCase);
        }

        private void ConfigureDashboardCards(bool isAdmin, bool isOfficer, bool isCashier, bool isBorrower)
        {
            if (isBorrower)
            {
                metricOneCaptionLabel.Text = "MY LOAN STATUS";
                metricOneValueLabel.Text = "Under review";
                metricTwoCaptionLabel.Text = "NEXT PAYMENT";
                metricTwoValueLabel.Text = "Not available";
                metricThreeCaptionLabel.Text = "PAYMENTS MADE";
                metricThreeValueLabel.Text = "0";
                metricFourCaptionLabel.Text = "ACCOUNT STATUS";
                metricFourValueLabel.Text = currentUser.IsActive ? "Active" : "Pending";
                recentTitleLabel.Text = "My loan activity";
            }
            else if (isCashier)
            {
                metricOneCaptionLabel.Text = "TODAY'S PAYMENTS";
                metricOneValueLabel.Text = "0";
                metricTwoCaptionLabel.Text = "RELEASES TO PREPARE";
                metricTwoValueLabel.Text = "0";
                metricThreeCaptionLabel.Text = "RECEIPTS";
                metricThreeValueLabel.Text = "0";
                metricFourCaptionLabel.Text = "OVERDUE ITEMS";
                metricFourValueLabel.Text = "0";
                recentTitleLabel.Text = "Recent teller activity";
            }
            else if (isOfficer)
            {
                metricOneCaptionLabel.Text = "PENDING APPLICATIONS";
                metricOneValueLabel.Text = "8";
                metricTwoCaptionLabel.Text = "UNDER REVIEW";
                metricTwoValueLabel.Text = "3";
                metricThreeCaptionLabel.Text = "ASSIGNED LOANS";
                metricThreeValueLabel.Text = "24";
                metricFourCaptionLabel.Text = "OVERDUE ACCOUNTS";
                metricFourValueLabel.Text = "2";
                recentTitleLabel.Text = "Recent applications";
            }
            else
            {
                metricOneCaptionLabel.Text = "ACTIVE LOANS";
                metricOneValueLabel.Text = "32";
                metricTwoCaptionLabel.Text = "PENDING APPROVALS";
                metricTwoValueLabel.Text = "8";
                metricThreeCaptionLabel.Text = "TODAY'S COLLECTIONS";
                metricThreeValueLabel.Text = "₱ 0.00";
                metricFourCaptionLabel.Text = "OVERDUE ACCOUNTS";
                metricFourValueLabel.Text = "2";
                recentTitleLabel.Text = "Recent system activity";
            }
        }

        private void PopulateRecentItems(bool isBorrower)
        {
            recentGrid.Rows.Clear();
            if (isBorrower)
            {
                recentGrid.Rows.Add("APP-2026-0042", "Personal Loan", "₱ 25,000.00", "Under review", "Dec 1, 2026");
                recentGrid.Rows.Add("PAY-2026-0000", "Payment history", "—", "No payments yet", "—");
                return;
            }

            recentGrid.Rows.Add("APP-2026-0042", "Jamie Rivera", "Personal Loan", "Pending review", "Dec 1, 2026");
            recentGrid.Rows.Add("APP-2026-0041", "Maria Santos", "Emergency Loan", "Under review", "Nov 30, 2026");
            recentGrid.Rows.Add("APP-2026-0039", "Daniel Reyes", "Salary Loan", "For documents", "Nov 29, 2026");
        }

        private void ManageUsersButton_Click(object sender, EventArgs e)
        {
            using (var form = new UserManagementForm(users)) form.ShowDialog(this);
        }

        private void CustomersButton_Click(object sender, EventArgs e)
        {
            using (var form = new CustomerManagementForm(borrowers, users)) form.ShowDialog(this);
        }

        private void ApplicationsButton_Click(object sender, EventArgs e)
        {
            using (var form = new LoanApplicationManagementForm(applications, borrowers, products, currentUser)) form.ShowDialog(this);
        }
        private void LoanProductsButton_Click(object sender, EventArgs e)
        {
            using (var form = new LoanProductManagementForm(products)) form.ShowDialog(this);
        }
        private void CreditReviewButton_Click(object sender, EventArgs e)
        {
            using (var form = new LoanApplicationManagementForm(applications, borrowers, products, currentUser, true))
                form.ShowDialog(this);
        }
        private void PortfolioButton_Click(object sender, EventArgs e) { OpenModule("Loan Portfolio"); }
        private void DisbursementsButton_Click(object sender, EventArgs e) { OpenModule("Disbursements"); }
        private void PaymentsButton_Click(object sender, EventArgs e) { OpenModule("Payments and Receipts"); }
        private void CollectionsButton_Click(object sender, EventArgs e) { OpenModule("Collections"); }
        private void ReportsButton_Click(object sender, EventArgs e) { OpenModule("Reports and Analytics"); }
        private void SettingsButton_Click(object sender, EventArgs e) { OpenModule("System Configuration"); }
        private void BorrowerApplyButton_Click(object sender, EventArgs e)
        {
            using (var form = new LoanApplicationWizardForm(applications, borrowers, products, currentUser)) form.ShowDialog(this);
        }
        private void BorrowerLoansButton_Click(object sender, EventArgs e) { OpenModule("My Loan Status", currentUser.DisplayName); }
        private void BorrowerHistoryButton_Click(object sender, EventArgs e) { OpenModule("Payment History", currentUser.DisplayName); }

        private void CalculatorButton_Click(object sender, EventArgs e)
        {
            using (var form = new LoanCalculatorForm(products)) form.ShowDialog(this);
        }

        private void OpenModule(string moduleName)
        {
            using (var form = new ModuleWorkspaceForm(moduleName, null, applications, borrowers, products, currentUser)) form.ShowDialog(this);
        }

        private void OpenModule(string moduleName, string borrowerName)
        {
            using (var form = new ModuleWorkspaceForm(moduleName, borrowerName, applications, borrowers, products, currentUser)) form.ShowDialog(this);
        }

        private void DashboardButton_Click(object sender, EventArgs e)
        {
            // The main workspace is the dashboard; clicking this button returns focus to it.
            Activate();
        }

        private void SignOutButton_Click(object sender, EventArgs e) { Close(); }

        private sealed class DesignUserRepository : IUserRepository
        {
            public IList<UserAccount> LoadAll() { return new List<UserAccount>(); }
            public void SaveAll(IList<UserAccount> accounts) { }
        }
    }
}
