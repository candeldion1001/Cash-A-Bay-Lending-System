using System.Drawing;
using System.Windows.Forms;

namespace LendingSystem.UI
{
    partial class ReportsForm
    {
        private Label title;
        private ComboBox report;
        private ComboBox period;
        private DateTimePicker date;
        private Label rateLabel;
        private NumericUpDown rate;
        private Button refresh;
        private Label label;
        private TextBox search;
        private Label hint;
        private DataGridView grid;
        private Label summary;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Font = new Font("Segoe UI", 10F);
            this.ClientSize = new Size(934, 620);
            this.MinimumSize = new Size(780, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cash-A-Bay | Reports and analytics";
            this.BackColor = Color.WhiteSmoke;
            this.ForeColor = Color.FromArgb(23, 50, 74);
            this.title = new Label();
            this.title.Name = "title";
            this.title.Location = new Point(24, 16);
            this.title.Size = new Size(650, 44);
            this.title.Text = "Reports and analytics";
            this.Controls.Add(this.title);
            this.report = new ComboBox();
            this.report.Name = "report";
            this.report.Location = new Point(24, 74);
            this.report.Size = new Size(265, 30);

            this.Controls.Add(this.report);
            this.period = new ComboBox();
            this.period.Name = "period";
            this.period.Location = new Point(300, 74);
            this.period.Size = new Size(105, 30);

            this.Controls.Add(this.period);
            this.date = new DateTimePicker();
            this.date.Name = "date";
            this.date.Location = new Point(415, 74);
            this.date.Size = new Size(155, 30);

            this.Controls.Add(this.date);
            this.rateLabel = new Label();
            this.rateLabel.Name = "rateLabel";
            this.rateLabel.Location = new Point(300, 75);
            this.rateLabel.Size = new Size(120, 30);
            this.rateLabel.Text = "Provision (%)";
            this.Controls.Add(this.rateLabel);
            this.rate = new NumericUpDown();
            this.rate.Name = "rate";
            this.rate.Location = new Point(425, 74);
            this.rate.Size = new Size(115, 30);

            this.Controls.Add(this.rate);
            this.refresh = new Button();
            this.refresh.Name = "refresh";
            this.refresh.Location = new Point(585, 70);
            this.refresh.Size = new Size(108, 36);
            this.refresh.Text = "Refresh";
            this.Controls.Add(this.refresh);
            this.label = new Label();
            this.label.Name = "label";
            this.label.Location = new Point(24, 118);
            this.label.Size = new Size(80, 30);
            this.label.Text = "Search";
            this.Controls.Add(this.label);
            this.search = new TextBox();
            this.search.Name = "search";
            this.search.Location = new Point(104, 115);
            this.search.Size = new Size(300, 30);

            this.Controls.Add(this.search);
            this.hint = new Label();
            this.hint.Name = "hint";
            this.hint.Location = new Point(24, 150);
            this.hint.Size = new Size(886, 50);

            this.Controls.Add(this.hint);
            this.grid = new DataGridView();
            this.grid.Name = "grid";
            this.grid.Location = new Point(24, 205);
            this.grid.Size = new Size(886, 335);

            this.Controls.Add(this.grid);
            this.summary = new Label();
            this.summary.Name = "summary";
            this.summary.Location = new Point(24, 550);
            this.summary.Size = new Size(886, 60);

            this.Controls.Add(this.summary);
            this.title.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.report.DropDownStyle = ComboBoxStyle.DropDownList;
            this.period.DropDownStyle = ComboBoxStyle.DropDownList;
            this.date.Format = DateTimePickerFormat.Short;
            this.date.MaxDate = new System.DateTime(9997,12,31);
            this.rate.DecimalPlaces = 2;
            this.refresh.BackColor = Color.Teal;
            this.refresh.ForeColor = Color.White;
            this.refresh.FlatStyle = FlatStyle.Flat;
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.RowHeadersVisible = false;
            this.grid.BackgroundColor = Color.White;
            this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.summary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.hint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
