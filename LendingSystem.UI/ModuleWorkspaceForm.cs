using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class ModuleWorkspaceForm : Form
    {
        private readonly string moduleName;
        private readonly LoanApplicationService applications;
        private readonly BorrowerService borrowers;
        private readonly LoanProductService products;
        private readonly UserAccount currentUser;
        private List<object[]> sampleRows;

        public ModuleWorkspaceForm() : this("Loan Applications") { }

        internal ModuleWorkspaceForm(string moduleName) : this(moduleName, null, null, null, null, null) { }

        internal ModuleWorkspaceForm(string moduleName, string borrowerName)
            : this(moduleName, borrowerName, null, null, null, null) { }

        internal ModuleWorkspaceForm(string moduleName, string borrowerName, LoanApplicationService applications,
            BorrowerService borrowers, LoanProductService products, UserAccount currentUser)
        {
            this.moduleName = String.IsNullOrWhiteSpace(moduleName) ? "Workspace" : moduleName;
            this.applications = applications;
            this.borrowers = borrowers;
            this.products = products;
            this.currentUser = currentUser;
            InitializeComponent();
            ConfigureModule();
            LoadRows();
            if (!String.IsNullOrWhiteSpace(borrowerName)
                && (this.moduleName == "My Loan Status" || this.moduleName == "Payment History"))
            {
                foreach (var row in sampleRows) row[1] = borrowerName;
                ApplyFilter();
            }
        }

        private void ConfigureModule()
        {
            Text = "Cash-A-Bay | " + moduleName;
            titleLabel.Text = moduleName;
            searchBox.Text = "";
            switch (moduleName)
            {
                case "Loan Products":
                    subtitleLabel.Text = "Configure loan types, terms, rates, fees, collateral, and requirements. Sample UI data only.";
                    primaryButton.Text = "Add product"; secondaryButton.Text = "Edit product"; tertiaryButton.Text = "Configure rules";
                    break;
                case "Loan Applications":
                    subtitleLabel.Text = "Review new requests and move each application through the lending workflow. Sample UI data only.";
                    primaryButton.Text = "New application"; secondaryButton.Text = "View details"; tertiaryButton.Text = "Start review";
                    break;
                case "Credit Review":
                    subtitleLabel.Text = "Review borrower information, existing obligations, documents, and credit assessment. Sample UI data only.";
                    primaryButton.Text = "Open assessment"; secondaryButton.Text = "Record decision"; tertiaryButton.Text = "View history";
                    break;
                case "Loan Portfolio":
                    subtitleLabel.Text = "Monitor assigned loans, payment progress, and overdue accounts. Sample UI data only.";
                    primaryButton.Text = "View loan"; secondaryButton.Text = "Assign loan"; tertiaryButton.Text = "View payments";
                    break;
                case "Disbursements":
                    subtitleLabel.Text = "Prepare approved loans for release and track disbursement records. Sample UI data only.";
                    primaryButton.Text = "Prepare release"; secondaryButton.Text = "Preview contract"; tertiaryButton.Text = "Record release";
                    break;
                case "Payments and Receipts":
                    subtitleLabel.Text = "Enter a payment, review its allocation, and preview a receipt. Sample UI data only.";
                    primaryButton.Text = "Enter payment"; secondaryButton.Text = "Preview receipt"; tertiaryButton.Text = "Process payment";
                    break;
                case "Collections":
                    subtitleLabel.Text = "Track overdue accounts, follow-up activity, and restructuring. Sample UI data only.";
                    primaryButton.Text = "Log follow-up"; secondaryButton.Text = "Restructure"; tertiaryButton.Text = "Preview reminder";
                    break;
                case "Reports and Analytics":
                    subtitleLabel.Text = "Review loan, payment, financial, and customer reports. Sample UI data only.";
                    primaryButton.Text = "Generate report"; secondaryButton.Text = "View report"; tertiaryButton.Text = "Export preview";
                    break;
                case "System Configuration":
                    subtitleLabel.Text = "Maintain system options and view administrative activity. Sample UI data only.";
                    primaryButton.Text = "Edit settings"; secondaryButton.Text = "Manage products"; tertiaryButton.Text = "View audit log";
                    break;
                case "My Loan Status":
                    subtitleLabel.Text = "View your application and loan status. Sample UI data only.";
                    primaryButton.Text = "Apply for a loan"; secondaryButton.Text = "View details"; tertiaryButton.Text = "Payment history";
                    break;
                case "Payment History":
                    subtitleLabel.Text = "Review posted payments and receipt references. Sample UI data only.";
                    primaryButton.Text = "View receipt"; secondaryButton.Text = "Filter history"; tertiaryButton.Text = "Print preview";
                    break;
                default:
                    subtitleLabel.Text = "This workspace is a UI preview. Sample data is not saved.";
                    primaryButton.Text = "Open"; secondaryButton.Text = "View details"; tertiaryButton.Text = "More actions";
                    break;
            }
        }

        private void LoadRows()
        {
            sampleRows = CreateSampleRows(moduleName);
            ApplyFilter();
            statusLabel.Text = sampleRows.Count + " sample records. Changes are not saved.";
        }

        private static List<object[]> CreateSampleRows(string module)
        {
            switch (module)
            {
                case "Loan Products":
                    return new List<object[]> {
                        new object[] { "LP-001", "Personal Loan", "Personal", "₱ 5,000–₱ 100,000", "Active", "Nov 28, 2026" },
                        new object[] { "LP-002", "Emergency Loan", "Emergency", "₱ 2,000–₱ 30,000", "Active", "Nov 28, 2026" },
                        new object[] { "LP-003", "Salary Loan", "Salary", "₱ 10,000–₱ 250,000", "Draft", "Nov 29, 2026" }
                    };
                case "Credit Review":
                    return new List<object[]> {
                        new object[] { "APP-0042", "Jamie Rivera", "Personal Loan", "₱ 25,000.00", "For assessment", "Dec 1, 2026" },
                        new object[] { "APP-0041", "Maria Santos", "Emergency Loan", "₱ 12,000.00", "Under review", "Nov 30, 2026" },
                        new object[] { "APP-0039", "Daniel Reyes", "Salary Loan", "₱ 80,000.00", "Awaiting documents", "Nov 29, 2026" }
                    };
                case "Loan Portfolio":
                    return new List<object[]> {
                        new object[] { "LN-0021", "Maria Santos", "Personal Loan", "₱ 18,250.00", "Current", "Nov 30, 2026" },
                        new object[] { "LN-0018", "Daniel Reyes", "Salary Loan", "₱ 42,800.00", "Overdue", "Nov 27, 2026" },
                        new object[] { "LN-0016", "Jamie Rivera", "Emergency Loan", "₱ 9,600.00", "Current", "Nov 25, 2026" }
                    };
                case "Disbursements":
                    return new List<object[]> {
                        new object[] { "APP-0040", "Carlo Dizon", "Emergency Loan", "₱ 15,000.00", "Ready for release", "Nov 30, 2026" },
                        new object[] { "APP-0038", "Ava Cruz", "Salary Loan", "₱ 65,000.00", "Contract pending", "Nov 29, 2026" }
                    };
                case "Payments and Receipts":
                    return new List<object[]> {
                        new object[] { "PAY-1042", "Maria Santos", "LN-0021", "₱ 2,500.00", "Posted", "Dec 1, 2026" },
                        new object[] { "PAY-1041", "Carlo Dizon", "LN-0020", "₱ 1,200.00", "Posted", "Dec 1, 2026" }
                    };
                case "Collections":
                    return new List<object[]> {
                        new object[] { "LN-0018", "Daniel Reyes", "Salary Loan", "₱ 3,600.00", "3 days overdue", "Nov 27, 2026" },
                        new object[] { "LN-0012", "Paolo Lim", "Personal Loan", "₱ 1,850.00", "Follow-up due", "Nov 26, 2026" }
                    };
                case "Reports and Analytics":
                    return new List<object[]> {
                        new object[] { "RPT-01", "Active Loans", "Loan report", "—", "Available", "Dec 1, 2026" },
                        new object[] { "RPT-02", "Daily Collections", "Payment report", "—", "Available", "Dec 1, 2026" },
                        new object[] { "RPT-03", "Overdue Accounts", "Collections report", "—", "Preview", "Dec 1, 2026" }
                    };
                case "System Configuration":
                    return new List<object[]> {
                        new object[] { "CFG-01", "Default currency", "Display", "PHP", "Configured", "Nov 28, 2026" },
                        new object[] { "CFG-02", "Receipt prefix", "Payments", "CB-", "Configured", "Nov 28, 2026" },
                        new object[] { "AUD-00", "Administrative activity", "Audit", "—", "Preview", "Nov 30, 2026" }
                    };
                case "My Loan Status":
                    return new List<object[]> {
                        new object[] { "APP-0042", "Jamie Rivera", "Personal Loan", "₱ 25,000.00", "Under review", "Dec 1, 2026" }
                    };
                case "Payment History":
                    return new List<object[]> {
                        new object[] { "PAY-0000", "Jamie Rivera", "LN-0000", "₱ 0.00", "No payments recorded", "—" }
                    };
                default:
                    return new List<object[]> {
                        new object[] { "APP-0042", "Jamie Rivera", "Personal Loan", "₱ 25,000.00", "Pending review", "Dec 1, 2026" },
                        new object[] { "APP-0041", "Maria Santos", "Emergency Loan", "₱ 12,000.00", "Under review", "Nov 30, 2026" },
                        new object[] { "APP-0039", "Daniel Reyes", "Salary Loan", "₱ 80,000.00", "For documents", "Nov 29, 2026" }
                    };
            }
        }

        private void ApplyFilter()
        {
            if (recordGrid == null || sampleRows == null) return;
            var query = searchBox.Text.Trim();
            var status = statusFilterBox.SelectedItem == null ? "All statuses" : statusFilterBox.SelectedItem.ToString();
            recordGrid.Rows.Clear();
            foreach (var row in sampleRows.Where(r =>
                (String.IsNullOrEmpty(query) || String.Join(" ", r).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                && (status == "All statuses" || String.Equals(Convert.ToString(r[4]), status, StringComparison.OrdinalIgnoreCase))))
                recordGrid.Rows.Add(row);
            statusLabel.Text = recordGrid.Rows.Count + " sample records shown. Changes are not saved.";
        }

        private void SearchBox_TextChanged(object sender, EventArgs e) { ApplyFilter(); }
        private void StatusFilterBox_SelectedIndexChanged(object sender, EventArgs e) { ApplyFilter(); }

        private void PrimaryButton_Click(object sender, EventArgs e)
        {
            if (moduleName == "Loan Applications" || moduleName == "My Loan Status")
            {
                using (var form = new LoanApplicationWizardForm(applications, borrowers, products, currentUser)) form.ShowDialog(this);
            }
            else if (moduleName == "Payments and Receipts")
            {
                using (var form = new PaymentEntryForm()) form.ShowDialog(this);
            }
            else ShowPlaceholder(primaryButton.Text);
        }

        private void SecondaryButton_Click(object sender, EventArgs e) { ShowPlaceholder(secondaryButton.Text); }
        private void TertiaryButton_Click(object sender, EventArgs e) { ShowPlaceholder(tertiaryButton.Text); }

        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ShowPlaceholder("View record");
        }

        private void ShowPlaceholder(string action)
        {
            var reference = recordGrid.CurrentRow == null ? "" : Convert.ToString(recordGrid.CurrentRow.Cells[0].Value);
            MessageBox.Show(this,
                action + (String.IsNullOrEmpty(reference) ? "" : " for " + reference)
                + " is a UI placeholder. No data was changed or saved.",
                moduleName + " preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
