using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public sealed class LoanDisbursementForm : Form
    {
        private readonly LoanApplicationService service;
        private readonly UserAccount currentUser;
        private readonly LendingGrid grid = new LendingGrid();
        private readonly Label message = new Label();
        private readonly Button prepareButton = new Button();
        private readonly Button printButton = new Button();
        private readonly Button recordButton = new Button();
        private LoanDisbursement prepared;

        public LoanDisbursementForm() : this(null, null) { }

        internal LoanDisbursementForm(LoanApplicationService service, UserAccount currentUser)
        {
            this.service = service;
            this.currentUser = currentUser;
            InitializeComponent();
            LoadRows();
        }

        private void InitializeComponent()
        {
            Text = "Cash-A-Bay | Loan Disbursements";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(900, 570);
            Size = new Size(1180, 700);
            BackColor = Color.FromArgb(245, 247, 249);
            Font = new Font("Segoe UI", 9F);

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(0, 24, 0, 12) };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            Controls.Add(root);

            var heading = new Panel { Dock = DockStyle.Fill, Margin = new Padding(24, 0, 24, 0) };
            var title = new Label { Text = "Loan disbursements", AutoSize = true, Location = new Point(0, 0), Font = new Font("Segoe UI", 21F, FontStyle.Bold), ForeColor = Color.FromArgb(35, 48, 60) };
            var subtitle = new Label { Text = "Prepare the release, preview and print the contract, then record the transaction.", AutoSize = true, Location = new Point(3, 48), ForeColor = Color.FromArgb(100, 116, 130) };
            heading.Controls.Add(new Label { Text = "Search", Left = 3, Top = 70, AutoSize = true });
            heading.Controls.Add(search);
            search.TextChanged += (s,e) => LoadRows();
            heading.Controls.Add(title); heading.Controls.Add(subtitle); root.Controls.Add(heading, 0, 0);

            grid.Dock = DockStyle.Fill;
            grid.Margin = Padding.Empty;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.Columns.Add("ApplicationId", "ApplicationId"); grid.Columns[0].Visible = false;
            grid.Columns.Add("Reference", "Application reference");
            grid.Columns.Add("Borrower", "Borrower");
            grid.Columns.Add("Product", "Loan product");
            grid.Columns.Add("Principal", "Principal");
            grid.Columns.Add("Term", "Term");
            grid.Columns.Add("Status", "Status");
            grid.Columns.Add("Disbursement", "Disbursement reference / date");
            grid.Columns["Reference"].FillWeight = 169F;
            grid.Columns["Borrower"].FillWeight = 115F;
            grid.Columns["Product"].FillWeight = 106F;
            grid.Columns["Principal"].FillWeight = 95F;
            grid.Columns["Term"].FillWeight = 75F;
            grid.Columns["Status"].FillWeight = 132F;
            grid.Columns["Disbursement"].FillWeight = 175F;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.Columns["Disbursement"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.SelectionChanged += SelectionChanged;
            root.Controls.Add(grid, 0, 1);

            var footer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(24, 12, 24, 0) };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            message.Dock = DockStyle.Fill; message.ForeColor = Color.FromArgb(75, 91, 105); message.TextAlign = ContentAlignment.MiddleLeft;
            footer.Controls.Add(message, 0, 0);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, AutoSize = true };
            ConfigureButton(recordButton, "Record disbursement", true); recordButton.Click += Record_Click;
            ConfigureButton(printButton, "Preview / print contract", false); printButton.Click += Print_Click;
            ConfigureButton(prepareButton, "Prepare release", true); prepareButton.Click += Prepare_Click;
            actions.Controls.Add(recordButton); actions.Controls.Add(printButton); actions.Controls.Add(prepareButton);
            footer.Controls.Add(actions, 1, 0); root.Controls.Add(footer, 0, 2);
            recordButton.Enabled = false; printButton.Enabled = false;
        }

        private static void ConfigureButton(Button button, string text, bool primary)
        {
            button.Text = text; button.Width = 174; button.Height = 40; button.Margin = new Padding(8, 12, 0, 0);
            button.FlatStyle = FlatStyle.Flat; button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.BackColor = primary ? Color.FromArgb(20, 137, 119) : Color.White;
            button.ForeColor = primary ? Color.White : Color.FromArgb(35, 48, 60);
        }

        private readonly TextBox search = new TextBox { Left = 76, Top = 68, Width = 320 };
        private void LoadRows()
        {
            grid.Rows.Clear(); prepared = null; recordButton.Enabled = false; printButton.Enabled = false;
            if (service == null) { message.Text = "Database-backed disbursement service is unavailable."; return; }
            var disbursements = service.GetDisbursements();
            foreach (var app in service.GetAll().Where(a => a.Status == "Approved" || a.Status == "Approved with Conditions" || a.Status == "Active"))
            {
                var saved = disbursements.FirstOrDefault(d => d.ApplicationId == app.Id);
                if ((app.Reference + " " + app.BorrowerName + " " + app.LoanProduct + " " + (saved == null ? "" : saved.Reference))
                    .IndexOf(search.Text.Trim(), StringComparison.OrdinalIgnoreCase) < 0) continue;
                grid.Rows.Add(app.Id, app.Reference, app.BorrowerName, app.LoanProduct, app.RequestedAmount.ToString("C2"),
                    app.TermMonths + " months", saved == null ? app.Status : "Active", saved == null ? "Not yet disbursed" : saved.Reference + " — " + saved.DisbursedAt.ToString("g"));
            }
            message.Text = "Approved and active loans. Verify all required documents before preparing a release.";
        }

        private string SelectedApplicationId()
        { return grid.CurrentRow == null ? null : Convert.ToString(grid.CurrentRow.Cells[0].Value); }

        private void SelectionChanged(object sender, EventArgs e)
        {
            prepared = null; recordButton.Enabled = false;
            var id = SelectedApplicationId();
            printButton.Enabled = id != null && service != null && service.GetDisbursements().Any(d => d.ApplicationId == id);
        }

        private void Prepare_Click(object sender, EventArgs e)
        {
            var id = SelectedApplicationId();
            if (String.IsNullOrEmpty(id)) { MessageBox.Show(this, "Select an approved application first."); return; }
            var app = service.GetAll().FirstOrDefault(a => a.Id == id);
            var conditionsConfirmed = app != null && app.Status == "Approved with Conditions" &&
                MessageBox.Show(this, "Approval conditions:\r\n\r\n" + app.ReviewNotes + "\r\n\r\nConfirm that these conditions have been completed.", "Confirm release conditions", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            try
            {
                prepared = service.PrepareDisbursement(id, currentUser == null ? "Staff" : currentUser.DisplayName, conditionsConfirmed);
                recordButton.Enabled = true; printButton.Enabled = true;
                message.Text = "Release prepared: " + prepared.Reference + " | Monthly installment " + prepared.MonthlyInstallment.ToString("C2") + " | Preview the contract before recording.";
            }
            catch (Exception ex)
            {
                prepared = null; recordButton.Enabled = false;
                MessageBox.Show(this, ex.Message, "Release not ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private LoanDisbursement SelectedDisbursement()
        {
            var id = SelectedApplicationId();
            if (prepared != null && prepared.ApplicationId == id) return prepared;
            return service.GetDisbursements().FirstOrDefault(d => d.ApplicationId == id);
        }

        private void Print_Click(object sender, EventArgs e)
        {
            var record = SelectedDisbursement();
            if (record == null) { MessageBox.Show(this, "Prepare this release first."); return; }
            var contract = BuildContract(record);
            using (var document = new PrintDocument())
            using (var preview = new PrintPreviewDialog())
            {
                document.DocumentName = "Loan Contract - " + record.Reference;
                document.DefaultPageSettings.Margins = new Margins(60, 60, 60, 60);
                document.PrintPage += (s, args) =>
                {
                    using (var font = new Font("Segoe UI", 10F))
                    using (var headingFont = new Font("Segoe UI", 16F, FontStyle.Bold))
                    using (var brush = new SolidBrush(Color.Black))
                    {
                        var area = args.MarginBounds;
                        args.Graphics.DrawString("CASH-A-BAY LENDING SYSTEM", headingFont, brush, area.Left, area.Top);
                        args.Graphics.DrawString(contract, font, brush, new RectangleF(area.Left, area.Top + 44, area.Width, area.Height - 44));
                    }
                };
                preview.Document = document; preview.Width = 1000; preview.Height = 750; preview.ShowDialog(this);
            }
        }

        private static string BuildContract(LoanDisbursement d)
        {
            var text = new StringBuilder();
            text.AppendLine("LOAN CONTRACT AND DISCLOSURE"); text.AppendLine();
            text.AppendLine("Disbursement reference: " + d.Reference);
            text.AppendLine("Loan application: " + d.ApplicationReference);
            text.AppendLine("Date prepared: " + d.DisbursedAt.ToString("MMMM d, yyyy")); text.AppendLine();
            text.AppendLine("BORROWER: " + d.BorrowerName);
            text.AppendLine("LOAN PRODUCT: " + d.LoanProduct); text.AppendLine();
            text.AppendLine("Principal amount: " + d.Principal.ToString("C2"));
            text.AppendLine("Calculation method: " + d.CalculationMethod);
            text.AppendLine("Interest type / annual rate: " + d.InterestType + " — " + d.AnnualInterestRate.ToString("N2") + "%");
            text.AppendLine("Service / processing charge: " + d.ServiceCharge.ToString("C2"));
            text.AppendLine("Repayment term: " + d.TermMonths + " months");
            text.AppendLine("Estimated monthly installment: " + d.MonthlyInstallment.ToString("C2"));
            text.AppendLine("Estimated total payable: " + d.TotalPayable.ToString("C2")); text.AppendLine();
            text.AppendLine("The borrower acknowledges the loan details above and agrees to repay according to the schedule and terms approved by Cash-A-Bay. The figures shown are based on the configured product rate and fee; the lender should provide the final repayment schedule with this contract.");
            text.AppendLine(); text.AppendLine(); text.AppendLine("______________________________                         ______________________________");
            text.AppendLine("Borrower signature / date                                      Authorized staff / date");
            return text.ToString();
        }

        private void Record_Click(object sender, EventArgs e)
        {
            if (prepared == null) { MessageBox.Show(this, "Prepare a release first."); return; }
            if (MessageBox.Show(this, "Record " + prepared.Reference + " and activate the loan for " + prepared.BorrowerName + "?", "Confirm disbursement", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                service.SaveDisbursement(prepared);
                MessageBox.Show(this, "Disbursement saved. Loan status is now Active.", "Release recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRows();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not record release", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
