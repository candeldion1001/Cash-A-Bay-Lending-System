using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public sealed class LoanCollectionManagementForm : Form
    {
        private readonly LoanApplicationService applications;
        private readonly PaymentService payments;
        private readonly UserAccount currentUser;
        private readonly DataGridView loansGrid = new DataGridView();
        private readonly DataGridView scheduleGrid = new DataGridView();
        private readonly TextBox searchBox = new TextBox();
        private readonly ComboBox scheduleFilter = new ComboBox();
        private readonly Label summaryLabel = new Label();

        public LoanCollectionManagementForm() : this(null, null, null) { }

        internal LoanCollectionManagementForm(LoanApplicationService applications, PaymentService payments, UserAccount currentUser)
        {
            this.applications = applications; this.payments = payments; this.currentUser = currentUser;
            InitializeComponent();
            LoadLoans();
        }

        private void InitializeComponent()
        {
            Text = "Cash-A-Bay | Payment Schedule and Collections";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(980, 680); Size = new Size(1280, 820);
            BackColor = Color.FromArgb(245, 247, 249); Font = new Font("Segoe UI", 9F);
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(24) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 92)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            Controls.Add(root);
            var header = new Panel { Dock = DockStyle.Fill };
            header.Controls.Add(new Label { Text = "Payment schedule and collections", AutoSize = true, Location = new Point(0, 0), Font = new Font("Segoe UI", 21F, FontStyle.Bold), ForeColor = Color.FromArgb(35, 48, 60) });
            header.Controls.Add(new Label { Text = "Track installment due dates, late status, penalties, and remaining balances.", AutoSize = true, Location = new Point(3, 48), ForeColor = Color.FromArgb(100, 116, 130) });
            root.Controls.Add(header, 0, 0);

            // Stack the loan list and schedule so neither grid gets squeezed into a
            // narrow column. The schedule can use the full window width for its detail columns.
            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, Size = new Size(1100, 550), SplitterDistance = 230, BackColor = Color.FromArgb(245, 247, 249), FixedPanel = FixedPanel.Panel1, Panel1MinSize = 150, Panel2MinSize = 180 };
            root.Controls.Add(split, 0, 1);
            var loanPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(0, 0, 0, 8) };
            loanPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30)); loanPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38)); loanPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            loanPanel.Controls.Add(new Label { Text = "Active loans", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            searchBox.Dock = DockStyle.Fill; searchBox.Margin = new Padding(0, 2, 0, 4); searchBox.TextChanged += SearchChanged; loanPanel.Controls.Add(searchBox, 0, 1);
            ConfigureGrid(loansGrid); loansGrid.SelectionChanged += LoanSelectionChanged;
            AddGridColumn(loansGrid, "ApplicationId", "", 1, 0, true);
            AddGridColumn(loansGrid, "Reference", "Loan reference", 18, 120);
            AddGridColumn(loansGrid, "Borrower", "Borrower", 24, 150);
            AddGridColumn(loansGrid, "Product", "Loan product", 22, 130);
            AddGridColumn(loansGrid, "Balance", "Outstanding balance", 18, 130);
            AddGridColumn(loansGrid, "CollectionStatus", "Status", 14, 100);
            loanPanel.Controls.Add(loansGrid, 0, 2); split.Panel1.Controls.Add(loanPanel);

            var schedulePanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(0, 8, 0, 0) };
            schedulePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30)); schedulePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38)); schedulePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            schedulePanel.Controls.Add(new Label { Text = "Installment schedule", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            scheduleFilter.DropDownStyle = ComboBoxStyle.DropDownList; scheduleFilter.Items.AddRange(new object[] { "All installments", "Overdue", "Due", "Partially Paid", "Upcoming", "Paid" }); scheduleFilter.SelectedIndex = 0; scheduleFilter.Dock = DockStyle.Left; scheduleFilter.Width = 210; scheduleFilter.Margin = new Padding(0, 2, 0, 4); scheduleFilter.SelectedIndexChanged += ScheduleFilterChanged; schedulePanel.Controls.Add(scheduleFilter, 0, 1);
            ConfigureGrid(scheduleGrid);
            AddGridColumn(scheduleGrid, "Number", "No.", 6, 50);
            AddGridColumn(scheduleGrid, "DueDate", "Due date", 11, 105);
            AddGridColumn(scheduleGrid, "Principal", "Principal", 12, 110);
            AddGridColumn(scheduleGrid, "Interest", "Interest", 11, 100);
            AddGridColumn(scheduleGrid, "Penalty", "Penalty", 10, 95);
            AddGridColumn(scheduleGrid, "Charges", "Charges", 10, 95);
            AddGridColumn(scheduleGrid, "Paid", "Paid", 11, 100);
            AddGridColumn(scheduleGrid, "Balance", "Balance", 12, 110);
            AddGridColumn(scheduleGrid, "Status", "Status", 12, 110);
            schedulePanel.Controls.Add(scheduleGrid, 0, 2); split.Panel2.Controls.Add(schedulePanel);

            var footer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(0, 12, 0, 0) };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 448));
            summaryLabel.Dock = DockStyle.Fill; summaryLabel.TextAlign = ContentAlignment.MiddleLeft; summaryLabel.ForeColor = Color.FromArgb(83, 98, 111); summaryLabel.AutoEllipsis = true; summaryLabel.Padding = new Padding(0, 0, 12, 0); footer.Controls.Add(summaryLabel, 0, 0);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 8, 0, 0) };
            var refresh = MakeButton("Refresh", false); refresh.Width = 118; refresh.Click += (s, e) => LoadLoans(); buttons.Controls.Add(refresh);
            var enterPayment = MakeButton("Enter payment", true); enterPayment.Visible = currentUser != null && User.From(currentUser.Role).CanCollect; enterPayment.Width = 150; enterPayment.Click += EnterPayment_Click; buttons.Controls.Add(enterPayment);
            if (currentUser != null && currentUser.Role == "Admin")
            {
                var defer = MakeButton("Restructure", false);
                defer.Width = 130;
                defer.Click += (sender, args) => {
                    var loan = SelectedLoan();
                    if (loan == null) return;
                    var months = new NumericUpDown { Minimum = 1, Maximum = 12, Value = 1 };
                    var reason = new TextBox { MaxLength = 500 };
                    StaffDialogs.Show(this, "Restructure " + loan.Reference, add => {
                        add("Move unpaid dates by", months);
                        add("Months (1–12)", new Label { Text = "All unpaid dates move together. Amounts and accrued penalties stay due." });
                        add("Reason", reason);
                    }, () => {
                        payments.GetSchedule(loan);
                        LendingSystem.Data.StaffStore.Defer(currentUser, loan.Id, (int)months.Value, reason.Text);
                    });
                    LoadLoans();
                };
                buttons.Controls.Add(defer);
            }
            footer.Controls.Add(buttons, 1, 0); root.Controls.Add(footer, 0, 2);
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.BackgroundColor = Color.White; grid.BorderStyle = BorderStyle.FixedSingle;
            grid.ColumnHeadersHeight = 36; grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.AllowUserToResizeRows = false; grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.EnableHeadersVisualStyles = false; grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 238, 242);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); grid.RowTemplate.Height = 34;
            grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        }

        private static void AddGridColumn(DataGridView grid, string name, string title, float fillWeight, int minimumWidth, bool hidden = false)
        {
            var column = new DataGridViewTextBoxColumn { Name = name, HeaderText = title, FillWeight = fillWeight, MinimumWidth = hidden ? 2 : minimumWidth, Visible = !hidden, SortMode = DataGridViewColumnSortMode.NotSortable };
            grid.Columns.Add(column);
        }

        private static Button MakeButton(string text, bool primary)
        {
            return new Button { Text = text, Width = 150, Height = 38, Margin = new Padding(8, 0, 0, 0), FlatStyle = FlatStyle.Flat,
                BackColor = primary ? Color.FromArgb(20, 137, 119) : Color.White, ForeColor = primary ? Color.White : Color.FromArgb(35, 48, 60), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
        }

        private void LoadLoans()
        {
            loansGrid.Rows.Clear(); scheduleGrid.Rows.Clear();
            if (applications == null || payments == null) { summaryLabel.Text = "Payment schedule service is not available in this preview."; return; }
            foreach (var loan in applications.GetAll().Where(a => a.Status == "Active"))
            {
                var schedule = payments.GetSchedule(loan);
                var balance = schedule.Sum(i => i.Balance);
                var status = balance <= 0m ? "Paid off" : schedule.Any(i => i.Status == "Overdue") ? "Overdue" : "Current";
                loansGrid.Rows.Add(loan.Id, loan.Reference, loan.BorrowerName, loan.LoanProduct, balance.ToString("C2"), status);
            }
            ApplyLoanSearch();
            if (loansGrid.Rows.Count == 0) summaryLabel.Text = "No active loans have a repayment schedule.";
        }

        private LoanApplication SelectedLoan()
        {
            if (applications == null || loansGrid.CurrentRow == null) return null;
            var id = Convert.ToString(loansGrid.CurrentRow.Cells[0].Value);
            return applications.GetAll().FirstOrDefault(a => a.Id == id && a.Status == "Active");
        }

        private void LoanSelectionChanged(object sender, EventArgs e) { LoadSelectedSchedule(); }

        private void LoadSelectedSchedule()
        {
            scheduleGrid.Rows.Clear();
            var loan = SelectedLoan();
            if (loan == null || payments == null) { summaryLabel.Text = "Select an active loan to view its installment schedule."; return; }
            var schedule = payments.GetSchedule(loan);
            var filter = Convert.ToString(scheduleFilter.SelectedItem ?? "All installments");
            foreach (var item in schedule.Where(i => filter == "All installments" || i.Status == filter))
            {
                var rowIndex = scheduleGrid.Rows.Add(item.InstallmentNumber, item.DueDate.ToString("d"), item.PrincipalDue.ToString("C2"), item.InterestDue.ToString("C2"),
                    item.PenaltyDue.ToString("C2"), item.ChargesDue.ToString("C2"), item.TotalPaid.ToString("C2"), item.Balance.ToString("C2"), item.Status);
                var row = scheduleGrid.Rows[rowIndex];
                if (item.Status == "Overdue") { row.DefaultCellStyle.BackColor = Color.MistyRose; row.DefaultCellStyle.ForeColor = Color.DarkRed; }
                else if (item.Status == "Paid") { row.DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 236); row.DefaultCellStyle.ForeColor = Color.DarkGreen; }
                else if (item.Status == "Due" || item.Status == "Partially Paid") { row.DefaultCellStyle.BackColor = Color.FromArgb(255, 247, 220); }
            }
            var overdue = schedule.Where(i => i.Status == "Overdue").Sum(i => i.Balance);
            summaryLabel.Text = loan.Reference + " | Outstanding: " + schedule.Sum(i => i.Balance).ToString("C2") +
                " | Overdue: " + overdue.ToString("C2");
        }

        private void ApplyLoanSearch()
        {
            var query = searchBox.Text.Trim();
            loansGrid.SuspendLayout();
            try
            {
                // Clear the current cell before hiding a selected row; WinForms throws
                // when a row containing the current cell is made invisible.
                loansGrid.CurrentCell = null;
                DataGridViewRow firstMatch = null;
                foreach (DataGridViewRow row in loansGrid.Rows)
                {
                    var matches = String.IsNullOrEmpty(query) || String.Join(" ", row.Cells[1].Value, row.Cells[2].Value, row.Cells[3].Value).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
                    row.Visible = matches;
                    if (matches && firstMatch == null) firstMatch = row;
                }
                if (firstMatch != null) loansGrid.CurrentCell = firstMatch.Cells[1];
                else scheduleGrid.Rows.Clear();
            }
            finally { loansGrid.ResumeLayout(); }
            // SelectionChanged can fire while the grid is being populated or
            // filtered. Refresh once after the selection/layout settles so the
            // schedule is visible immediately without touching the status filter.
            LoadSelectedSchedule();
        }

        private void SearchChanged(object sender, EventArgs e) { ApplyLoanSearch(); }
        private void ScheduleFilterChanged(object sender, EventArgs e) { LoadSelectedSchedule(); }

        private void EnterPayment_Click(object sender, EventArgs e)
        {
            if (payments == null || applications == null || currentUser == null || !User.From(currentUser.Role).CanCollect) return;
            using (var form = new PaymentEntryForm(payments, applications, currentUser)) form.ShowDialog(this);
            LoadLoans();
        }
    }
}
