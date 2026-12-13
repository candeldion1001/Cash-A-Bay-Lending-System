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
        private readonly PaymentService payments;
        private List<object[]> sampleRows;

        public ModuleWorkspaceForm() : this("Loan Applications") { }

        internal ModuleWorkspaceForm(string moduleName) : this(moduleName, null, null, null, null, null) { }

        internal ModuleWorkspaceForm(string moduleName, string borrowerName)
            : this(moduleName, borrowerName, null, null, null, null) { }

        internal ModuleWorkspaceForm(string moduleName, string borrowerName, LoanApplicationService applications,
            BorrowerService borrowers, LoanProductService products, UserAccount currentUser)
            : this(moduleName, borrowerName, applications, borrowers, products, currentUser, null) { }

        internal ModuleWorkspaceForm(string moduleName, string borrowerName, LoanApplicationService applications,
            BorrowerService borrowers, LoanProductService products, UserAccount currentUser, PaymentService payments)
        {
            this.moduleName = String.IsNullOrWhiteSpace(moduleName) ? "Workspace" : moduleName;
            this.applications = applications;
            this.borrowers = borrowers;
            this.products = products;
            this.currentUser = currentUser;
            this.payments = payments;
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
                    subtitleLabel.Text = "View the latest saved status of your own loan applications.";
                    primaryButton.Text = "Refresh"; secondaryButton.Text = "View details"; tertiaryButton.Text = "Payment history";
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
            var liveBorrowerLoans = moduleName == "My Loan Status" && applications != null && currentUser != null;
            sampleRows = liveBorrowerLoans
                ? applications.GetForBorrower(currentUser.Id).Select(a => new object[]
                {
                    a.Reference, a.BorrowerName, a.LoanProduct, a.RequestedAmount.ToString("C2"), a.Status, a.SubmittedAt.ToString("g")
                }).ToList()
                : CreateSampleRows(moduleName);
            ApplyFilter();
            statusLabel.Text = liveBorrowerLoans
                ? sampleRows.Count + " of your loan applications. Status is loaded from the database."
                : sampleRows.Count + " sample records. Changes are not saved.";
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
            statusLabel.Text = moduleName == "My Loan Status" && currentUser != null
                ? recordGrid.Rows.Count + " of your loan applications shown. Status is loaded from the database."
                : recordGrid.Rows.Count + " sample records shown. Changes are not saved.";
        }

        private void SearchBox_TextChanged(object sender, EventArgs e) { ApplyFilter(); }
        private void StatusFilterBox_SelectedIndexChanged(object sender, EventArgs e) { ApplyFilter(); }

        private void PrimaryButton_Click(object sender, EventArgs e)
        {
            if (moduleName == "My Loan Status")
            {
                LoadRows();
            }
            else if (moduleName == "Loan Applications")
            {
                using (var form = new LoanApplicationWizardForm(applications, borrowers, products, currentUser)) form.ShowDialog(this);
            }
            else if (moduleName == "Payments and Receipts")
            {
                using (var form = new PaymentEntryForm(payments, applications, currentUser)) form.ShowDialog(this);
            }
            else ShowPlaceholder(primaryButton.Text);
        }

        private void SecondaryButton_Click(object sender, EventArgs e)
        {
            if (moduleName == "My Loan Status") { ShowBorrowerLoanDetails(); return; }
            ShowPlaceholder(secondaryButton.Text);
        }

        private void TertiaryButton_Click(object sender, EventArgs e)
        {
            if (moduleName == "My Loan Status") { ShowBorrowerPaymentHistory(); return; }
            ShowPlaceholder(tertiaryButton.Text);
        }

        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (moduleName == "My Loan Status") ShowBorrowerLoanDetails();
            else ShowPlaceholder("View record");
        }

        private LoanApplication GetSelectedBorrowerApplication()
        {
            if (applications == null || currentUser == null)
            {
                MessageBox.Show(this, "Borrower loan records are not available in this preview.", "Loan details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            var reference = recordGrid.CurrentRow == null ? null : Convert.ToString(recordGrid.CurrentRow.Cells[0].Value);
            if (String.IsNullOrWhiteSpace(reference)) return null;
            // Resolve the selected reference against this signed-in borrower's records, never the full application list.
            return applications.GetForBorrower(currentUser.Id).FirstOrDefault(a => a.Reference == reference);
        }

        private void ShowBorrowerLoanDetails()
        {
            var application = GetSelectedBorrowerApplication();
            if (application == null)
            {
                MessageBox.Show(this, "Select one of your loan applications first.", "Loan details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var details = new System.Text.StringBuilder();
            details.AppendLine("APPLICATION");
            details.AppendLine("Reference: " + application.Reference);
            details.AppendLine("Status: " + application.Status);
            details.AppendLine("Submitted: " + application.SubmittedAt.ToString("f"));
            details.AppendLine("Desired release date: " + application.DesiredReleaseDate.ToString("d"));
            details.AppendLine(); details.AppendLine("LOAN DETAILS");
            details.AppendLine("Product: " + application.LoanProduct);
            details.AppendLine("Requested amount: " + application.RequestedAmount.ToString("C2"));
            details.AppendLine("Repayment term: " + application.TermMonths + " months");
            details.AppendLine("Purpose: " + application.Purpose);
            details.AppendLine("Co-maker: " + (String.IsNullOrWhiteSpace(application.CoMaker) ? "Not provided" : application.CoMaker));
            details.AppendLine("Collateral: " + (String.IsNullOrWhiteSpace(application.CollateralNotes) ? "Not provided" : application.CollateralNotes));
            details.AppendLine(); details.AppendLine("DOCUMENTS YOU SAID YOU CAN PROVIDE");
            var verification = applications.GetDocumentVerification(application.Id);
            if (application.DocumentsProvided == null || application.DocumentsProvided.Count == 0) details.AppendLine("No documents were selected.");
            else foreach (var document in application.DocumentsProvided)
                details.AppendLine("- " + document + " — " + (verification.ContainsKey(document) ? verification[document] : "Pending verification"));
            details.AppendLine(); details.AppendLine("REVIEW NOTES");
            details.AppendLine(String.IsNullOrWhiteSpace(application.ReviewNotes) ? "No review notes." : application.ReviewNotes);
            details.AppendLine(); details.AppendLine("STATUS HISTORY");
            var history = applications.GetStatusHistory(application.Id);
            if (history.Count == 0) details.AppendLine("No status history is available.");
            else foreach (var entry in history) details.AppendLine(entry);
            ShowBorrowerTextDialog("Loan details | " + application.Reference, details.ToString());
        }

        private void ShowBorrowerPaymentHistory()
        {
            var application = GetSelectedBorrowerApplication();
            if (application == null)
            {
                MessageBox.Show(this, "Select one of your loan applications first.", "Payment history", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (payments == null)
            {
                ShowBorrowerTextDialog("Payment history | " + application.Reference, "Payment history is unavailable in this design preview.");
                return;
            }
            var records = payments.GetForApplication(application.Id);
            var history = new System.Text.StringBuilder();
            history.AppendLine("Loan application: " + application.Reference);
            history.AppendLine("Product: " + application.LoanProduct);
            history.AppendLine("Current status: " + application.Status);
            history.AppendLine(); history.AppendLine("POSTED PAYMENTS");
            if (records.Count == 0) history.AppendLine("No payments have been posted to this loan yet.");
            else foreach (var payment in records)
                history.AppendLine(payment.PaidAt.ToString("g") + "  " + payment.Reference + "  " + payment.Amount.ToString("C2") + "  " + payment.Method);
            history.AppendLine(); history.AppendLine("Total paid: " + records.Sum(p => p.Amount).ToString("C2"));
            if (application.Status == "Active") history.AppendLine("Remaining balance: " + payments.GetOutstandingBalance(application).ToString("C2"));
            ShowBorrowerTextDialog("Payment history | " + application.Reference, history.ToString());
        }

        private void ShowBorrowerTextDialog(string title, string content)
        {
            using (var dialog = new Form { Text = title, StartPosition = FormStartPosition.CenterParent, MinimumSize = new System.Drawing.Size(560, 420), Size = new System.Drawing.Size(720, 620), BackColor = System.Drawing.Color.FromArgb(245, 247, 249) })
            using (var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(18) })
            using (var text = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, WordWrap = true, Font = new System.Drawing.Font("Segoe UI", 10F), BackColor = System.Drawing.Color.White, Text = content })
            using (var close = new Button { Text = "Close", Dock = DockStyle.Right, Width = 110, Height = 36, FlatStyle = FlatStyle.Flat, BackColor = System.Drawing.Color.FromArgb(20, 137, 119), ForeColor = System.Drawing.Color.White })
            {
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
                var footer = new Panel { Dock = DockStyle.Fill }; footer.Controls.Add(close);
                close.Click += (s, e) => dialog.Close();
                layout.Controls.Add(text, 0, 0); layout.Controls.Add(footer, 0, 1); dialog.Controls.Add(layout); dialog.ShowDialog(this);
            }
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
