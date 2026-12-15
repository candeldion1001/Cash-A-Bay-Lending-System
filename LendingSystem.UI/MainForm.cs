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

            var permissions = User.From(currentUser.Role);
            var isAdmin = permissions.CanManage;
            var isOfficer = HasRole("Loan Officer");
            var isCashier = HasRole("Cashier");
            var isBorrower = HasRole("Borrower");

            manageUsersButton.Visible = isAdmin;
            customersButton.Visible = isAdmin || isOfficer;
            loanProductsButton.Visible = isAdmin;
            applicationsButton.Visible = isAdmin || isOfficer;
            creditReviewButton.Visible = isAdmin || isOfficer;
            disbursementsButton.Visible = permissions.CanCollect;
            paymentsButton.Visible = permissions.CanCollect;
            collectionsButton.Visible = isAdmin || isOfficer || isCashier;
            reportsButton.Visible = isAdmin || isOfficer || isCashier;
            calculatorButton.Visible = !isCashier;
            settingsButton.Visible = isAdmin;
            borrowerApplyButton.Visible = isBorrower;
            borrowerLoansButton.Visible = isBorrower;
            borrowerHistoryButton.Visible = isBorrower;

            dashboardTitleLabel.Text = currentUser.Role + " dashboard";
            recentTitleLabel.Text = isCashier ? "Recent payments and releases" :
                isBorrower ? "My applications" : "Recent applications";
            var captions = isBorrower ? new[] { "MY ACTIVE LOANS", "NEXT UNPAID DUE DATE", "TOTAL PAID", "IN REVIEW QUEUE" }
                : isCashier ? new[] { "COLLECTED TODAY", "APPROVED LOANS", "ACTIVE LOANS", "OVERDUE LOANS" }
                : isOfficer ? new[] { "ACTIVE LOANS", "UNDER REVIEW", "AWAITING LEVEL 2", "OVERDUE LOANS" }
                : new[] { "ACTIVE LOANS", "IN REVIEW QUEUE", "COLLECTED TODAY", "OVERDUE LOANS" };
            var labels = new[] { metricOneCaptionLabel, metricTwoCaptionLabel, metricThreeCaptionLabel, metricFourCaptionLabel };
            for (int i = 0; i < labels.Length; i++) labels[i].Text = captions[i];
            customerColumn.HeaderText = isBorrower ? "PRODUCT" : "CUSTOMER";
            typeColumn.HeaderText = isBorrower || isCashier ? "AMOUNT" : "PRODUCT";
            statusColumn.HeaderText = isCashier ? "TRANSACTION" : "STATUS";
            updatedColumn.HeaderText = isCashier ? "DATE" : "SUBMITTED";
            recentGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            recentGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            workspacePanel.AutoScroll = true;
            Activated += delegate { if (!DesignMode) RefreshDashboard(); };
        }

        private bool HasRole(string role)
        {
            return String.Equals(currentUser.Role, role, StringComparison.OrdinalIgnoreCase);
        }

        private Dashboard snapshot;

        private void DrawDashboard(object sender, PaintEventArgs e)
        {
            if (snapshot == null) return;
            bool personal = HasRole("Borrower");
            bool teller = HasRole("Cashier");
            int half = chartPanel.ClientSize.Width / 2;
            string heading = personal ? "My overdue loans" :
                "Overdue accounts (" + snapshot.AffectedAccounts + ")";
            DrawBars(e.Graphics, 0, half - 6, heading + "  •  Loans by days past grace",
                new[] { "1–30 days", "31–60 days", "61+ days" }, snapshot.Aging, System.Drawing.Brushes.DarkOrange);
            DrawBars(e.Graphics, half + 6, half - 6, teller ? "Today's transactions" :
                personal ? "My pending applications" : "Pending approvals and reviews",
                teller ? new[] { "Receipts", "Releases", "Advance receipts" } :
                new[] { "Submitted", "Under review", "Awaiting admin" },
                snapshot.ActivityCounts, System.Drawing.Brushes.Teal);
        }

        private void DrawBars(System.Drawing.Graphics graphics, int left, int width, string title,
            string[] names, int[] counts, System.Drawing.Brush brush)
        {
            int height = chartPanel.ClientSize.Height;
            int row = height / 4;
            int start = left + width * 42 / 100;
            int span = width * 42 / 100;
            int max = Math.Max(1, counts.Max());
            graphics.FillRectangle(System.Drawing.Brushes.White, left, 0, width, height);
            using (var bold = new System.Drawing.Font(Font, System.Drawing.FontStyle.Bold))
            {
                var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
                TextRenderer.DrawText(graphics, title, bold, new System.Drawing.Rectangle(left + 12, 0, width - 20, row),
                    System.Drawing.Color.FromArgb(23, 50, 74), flags);
                for (int i = 0; i < counts.Length; i++)
                {
                    int y = row * (i + 1);
                    TextRenderer.DrawText(graphics, names[i], Font, new System.Drawing.Rectangle(left + 12, y, start - left - 14, row), ForeColor, flags);
                    graphics.FillRectangle(System.Drawing.Brushes.WhiteSmoke, start, y + row / 3, span, row / 3);
                    graphics.FillRectangle(brush, start, y + row / 3, (int)((double)span * counts[i] / max), row / 3);
                    TextRenderer.DrawText(graphics, counts[i].ToString("N0"), bold,
                        new System.Drawing.Rectangle(start + span, y, width - (start - left) - span - 8, row),
                        ForeColor, flags | TextFormatFlags.Right);
                }
            }
        }

        private void RefreshDashboard()
        {
            snapshot = null;
            chartPanel.Invalidate();
            var values = new[] { metricOneValueLabel, metricTwoValueLabel, metricThreeValueLabel, metricFourValueLabel };
            recentGrid.Rows.Clear();
            foreach (var label in values) label.Text = "—";
            try
            {
                var data = Dashboard.Load(currentUser);
                for (int i = 0; i < values.Length; i++)
                {
                    var value = data.Metrics[i];
                    bool money = i == 0 && HasRole("Cashier") || i == 2 && (HasRole("Admin") || HasRole("Borrower"));
                    values[i].Text = value == DBNull.Value ? "None" : value is DateTime ?
                        ((DateTime)value).ToString("dd MMM yyyy") : money ?
                        "₱" + Convert.ToDecimal(value).ToString("N2") : Convert.ToString(value);
                }
                foreach (System.Data.DataRow row in data.Activity.Rows)
                {
                    string detail = HasRole("Cashier") || HasRole("Borrower") ?
                        "₱" + Convert.ToDecimal(row[2]).ToString("N2") : Convert.ToString(row[2]);
                    recentGrid.Rows.Add(row[0], row[1], detail, row[3], Convert.ToDateTime(row[4]).ToString("dd MMM yyyy"));
                }
                snapshot = data;
                chartPanel.Invalidate();
                dashboardSubtitleLabel.Text = (HasRole("Borrower") ? "Your account" : "All accounts") +
                    "   •   Updated " + DateTime.Now.ToString("dd MMM yyyy, h:mm tt") +
                    (recentGrid.Rows.Count == 0 ? "   •   No activity yet" : "   •   Click Dashboard to refresh");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                recentGrid.Rows.Clear();
                foreach (var label in values) label.Text = "—";
                dashboardSubtitleLabel.Text = "Dashboard unavailable. Check the database connection and payment tables, then click Dashboard to retry.";
            }
        }

        private void ManageUsersButton_Click(object sender, EventArgs e)
        {
            using (var form = new UserManagementForm(users)) form.ShowDialog(this);
        }

        private void CustomersButton_Click(object sender, EventArgs e)
        {
            using (var form = new CustomerManagementForm(borrowers, users, currentUser)) form.ShowDialog(this);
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
        private void ReportsButton_Click(object sender, EventArgs e) { if (HasRole("Admin") || HasRole("Loan Officer") || HasRole("Cashier")) using (var form = new ReportsForm(currentUser)) form.ShowDialog(this); }
        private void SettingsButton_Click(object sender, EventArgs e) { StaffDialogs.Settings(this, currentUser); }
        private void BorrowerApplyButton_Click(object sender, EventArgs e)
        {
            using (var form = new LoanApplicationWizardForm(applications, borrowers, products, currentUser)) form.ShowDialog(this);
        }
        private void BorrowerLoansButton_Click(object sender, EventArgs e)
        {
            OpenModule("My Loan Status", currentUser.DisplayName);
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
            RefreshDashboard();
        }

        private void SignOutButton_Click(object sender, EventArgs e) { Close(); }

        private sealed class DesignUserRepository : IUserRepository
        {
            public IList<UserAccount> LoadAll() { return new List<UserAccount>(); }
            public void SaveAll(IList<UserAccount> accounts) { }
        }
    }
}
