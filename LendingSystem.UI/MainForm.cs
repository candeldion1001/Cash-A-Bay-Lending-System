using System;
using System.Collections.Generic;
using System.Linq;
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
        private readonly PaymentService payments;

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
            payments = new PaymentService(new MySqlPaymentRepository(), applications, products);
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
            dashboardSubtitleLabel.Text = isBorrower
                ? "Your loan status and application activity are loaded from your saved account records."
                : "Sample UI data for demonstration. Actions are placeholders and are not saved.";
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
                var latestApplication = applications.GetForBorrower(currentUser.Id).FirstOrDefault();
                metricOneValueLabel.Text = latestApplication == null ? "No application" : latestApplication.Status;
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
                var myApplications = applications.GetForBorrower(currentUser.Id);
                foreach (var application in myApplications.Take(5))
                    recentGrid.Rows.Add(application.Reference, application.LoanProduct, application.RequestedAmount.ToString("C2"), application.Status, application.SubmittedAt.ToString("d"));
                if (myApplications.Count == 0)
                    recentGrid.Rows.Add("—", "No loan applications yet", "—", "—", "—");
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
        private void DisbursementsButton_Click(object sender, EventArgs e)
        {
            using (var form = new LoanDisbursementForm(applications, currentUser)) form.ShowDialog(this);
        }
        private void PaymentsButton_Click(object sender, EventArgs e)
        {
            using (var form = new PaymentEntryForm(payments, applications, currentUser)) form.ShowDialog(this);
        }
        private void CollectionsButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new LoanCollectionManagementForm(applications, payments, currentUser)) form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Collections could not be opened. Check that the payment and collection database migrations have been run (002, 003, and 004), then try again.\r\n\r\nDetails: " + ex.Message,
                    "Could not open collections", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ReportsButton_Click(object sender, EventArgs e) { OpenModule("Reports and Analytics"); }
        private void SettingsButton_Click(object sender, EventArgs e) { OpenModule("System Configuration"); }
        private void BorrowerApplyButton_Click(object sender, EventArgs e)
        {
            using (var form = new LoanApplicationWizardForm(applications, borrowers, products, currentUser)) form.ShowDialog(this);
        }
        private void BorrowerLoansButton_Click(object sender, EventArgs e)
        {
            OpenModule("My Loan Status", currentUser.DisplayName);
            ConfigureDashboardCards(false, false, false, true);
            PopulateRecentItems(true);
        }
        private void BorrowerHistoryButton_Click(object sender, EventArgs e) { OpenModule("Payment History", currentUser.DisplayName); }

        private void CalculatorButton_Click(object sender, EventArgs e)
        {
            using (var form = new LoanCalculatorForm(products)) form.ShowDialog(this);
        }

        private void OpenModule(string moduleName)
        {
            using (var form = new ModuleWorkspaceForm(moduleName, null, applications, borrowers, products, currentUser, payments)) form.ShowDialog(this);
        }

        private void OpenModule(string moduleName, string borrowerName)
        {
            using (var form = new ModuleWorkspaceForm(moduleName, borrowerName, applications, borrowers, products, currentUser, payments)) form.ShowDialog(this);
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
