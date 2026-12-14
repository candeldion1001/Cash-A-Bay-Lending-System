using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LendingSystem.Data;

namespace LendingSystem.UI
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            period.Items.AddRange(new object[] { "Daily", "Monthly", "Yearly" });
            period.SelectedIndex = 0;
            report.Items.AddRange(Reports.Names.Cast<object>().ToArray());
            report.SelectedIndex = 0;
            Shown += RefreshReport;
            report.SelectedIndexChanged += RefreshReport;
            period.SelectedIndexChanged += RefreshReport;
            date.ValueChanged += RefreshReport;
            rate.ValueChanged += RefreshReport;
            refresh.Click += RefreshReport;
            search.TextChanged += Filter;
        }

        private void RefreshReport(object sender, EventArgs args)
        {
            string name = report.Text;
            grid.DataSource = null;
            summary.Text = "";
            if (sender == report) search.Clear();
            period.Visible = date.Visible = Reports.UsesPeriod(name);
            rate.Visible = rateLabel.Visible = name == "Loan loss provision";
            hint.Text = "Current records   •   Amounts in PHP";
            DateTime start = date.Value.Date;
            if (period.SelectedIndex > 0) start = new DateTime(start.Year, period.SelectedIndex == 1 ? start.Month : 1, 1);
            DateTime end = period.SelectedIndex == 0 ? start.AddDays(1) : period.SelectedIndex == 1 ? start.AddMonths(1) : start.AddYears(1);
            if (Reports.UsesPeriod(name)) hint.Text = start.ToString("dd MMM yyyy") + " through " + end.AddDays(-1).ToString("dd MMM yyyy") + "   •   Amounts in PHP";
            switch (name)
            {
                case "Loan loss provision":
                    hint.Text = "Estimate using the entered percentage of PAR30 principal. Enter a positive rate.";
                    if (rate.Value == 0) return;
                    break;
                case "Portfolio at risk (PAR30)": hint.Text = "Share of active principal on loans more than 30 days beyond grace. Blank when no principal is outstanding."; break;
                case "Top borrowers": hint.Text = "Top 10 by total released principal. Unlinked accounts are listed by loan."; break;
                case "Customer payment behavior": hint.Text = "Late payments count installments with a payment after the due date. Past due includes the grace period."; break;
                case "Pre-terminated loans": hint.Text = "Loans fully repaid before their final due date."; break;
                case "Expected vs actual": hint.Text += "   •   Scheduled amounts before penalties vs all receipts"; break;
            }
            try
            {
                var table = Reports.Read(name, start, end, rate.Value);
                grid.DataSource = table;
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    if (column.ValueType == typeof(decimal)) column.DefaultCellStyle.Format = "N2";
                    if (column.ValueType == typeof(DateTime)) column.DefaultCellStyle.Format = "dd MMM yyyy";
                }
                Filter(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                summary.Text = "Could not load report. " + ex.Message;
            }
        }

        private void Filter(object sender, EventArgs args)
        {
            var table = grid.DataSource as DataTable;
            if (table == null) return;
            var term = String.Concat(search.Text.Trim().Select(c => c == '\'' ? "''" : "[]%*".Contains(c) ? "[" + c + "]" : c.ToString()));
            table.DefaultView.RowFilter = term.Length == 0 ? "" : String.Join(" OR ", table.Columns.Cast<DataColumn>()
                .Select(c => "Convert([" + c.ColumnName + "], 'System.String') LIKE '%" + term + "%'"));
            var rows = table.DefaultView.Cast<DataRowView>().ToList();
            summary.Text = rows.Count == 0 ? "No matching records" : rows.Count + " rows";
            foreach (string key in new[] { "Principal", "Collected", "Income", "Provision", "Borrowed" })
                if (table.Columns.Contains(key) && rows.Count > 0 && rows.Any(r => r[key] != DBNull.Value))
                    summary.Text += "     " + key + "   PHP " + rows.Where(r => r[key] != DBNull.Value).Sum(r => Convert.ToDecimal(r[key])).ToString("N2");
        }
    }
}
