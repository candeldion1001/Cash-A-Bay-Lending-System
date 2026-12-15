namespace LendingSystem.UI
{
    partial class LoanCalculatorForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox productBox, termBox;
        private System.Windows.Forms.TextBox amountBox;
        private System.Windows.Forms.Label resultLabel;
        private LendingGrid scheduleGrid;
        private System.Windows.Forms.Button calculateButton;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container(); productBox = new System.Windows.Forms.ComboBox(); termBox = new System.Windows.Forms.ComboBox(); amountBox = new System.Windows.Forms.TextBox(); resultLabel = new System.Windows.Forms.Label(); scheduleGrid = new LendingGrid(); calculateButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)scheduleGrid).BeginInit(); SuspendLayout();
            Text = "Cash-A-Bay | Loan Calculator"; StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; ClientSize = new System.Drawing.Size(850, 650); MinimumSize = new System.Drawing.Size(740, 540); BackColor = System.Drawing.Color.FromArgb(245,247,249);
            var title = new System.Windows.Forms.Label { Text="Loan computation", AutoSize=true, Font=new System.Drawing.Font("Segoe UI",22F,System.Drawing.FontStyle.Bold), Location=new System.Drawing.Point(28,22) }; Controls.Add(title);
            var fields = new System.Windows.Forms.TableLayoutPanel {
                Location = new System.Drawing.Point(32, 82), Size = new System.Drawing.Size(786, 65),
                Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right,
                ColumnCount = 3, RowCount = 2
            };
            fields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            fields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            fields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            productBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            productBox.SelectedIndexChanged += Product_Changed;
            amountBox.Text = "25000";
            termBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            AddField(fields, 0, "Loan product", productBox);
            AddField(fields, 1, "Principal amount (₱)", amountBox);
            AddField(fields, 2, "Preferred term (months)", termBox);
            Controls.Add(fields);
            calculateButton.Text="Calculate schedule";calculateButton.Location=new System.Drawing.Point(32,155);calculateButton.Size=new System.Drawing.Size(170,38);calculateButton.BackColor=System.Drawing.Color.FromArgb(20,137,119);calculateButton.ForeColor=System.Drawing.Color.White;calculateButton.FlatStyle=System.Windows.Forms.FlatStyle.Flat;calculateButton.Click+=Calculate_Click;Controls.Add(calculateButton);
            resultLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            resultLabel.Location=new System.Drawing.Point(220,150);resultLabel.Size=new System.Drawing.Size(600,62);resultLabel.Text="Select a product and calculate an estimate.";resultLabel.Font=new System.Drawing.Font("Segoe UI",10F,System.Drawing.FontStyle.Bold);Controls.Add(resultLabel);
            scheduleGrid.Location=new System.Drawing.Point(0,230);scheduleGrid.Size=new System.Drawing.Size(850,360);scheduleGrid.Anchor=System.Windows.Forms.AnchorStyles.Top|System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Left|System.Windows.Forms.AnchorStyles.Right;scheduleGrid.ReadOnly=true;scheduleGrid.AllowUserToAddRows=false;scheduleGrid.RowHeadersVisible=false;scheduleGrid.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;scheduleGrid.Columns.Add("Month","Month");scheduleGrid.Columns.Add("Payment","Due incl. fee");scheduleGrid.Columns.Add("Principal","Principal");scheduleGrid.Columns.Add("Interest","Interest");scheduleGrid.Columns.Add("Balance","Balance");Controls.Add(scheduleGrid);
            var note=new System.Windows.Forms.Label{Text="The first payment includes the processing fee. Interest uses the current product rate.",AutoSize=true,Location=new System.Drawing.Point(32,605),Anchor=System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left,ForeColor=System.Drawing.Color.FromArgb(111,126,139)};Controls.Add(note);
            ((System.ComponentModel.ISupportInitialize)scheduleGrid).EndInit();ResumeLayout(false);PerformLayout();
        }
        private static void AddField(System.Windows.Forms.TableLayoutPanel fields, int column, string label,
            System.Windows.Forms.Control control)
        {
            fields.Controls.Add(new System.Windows.Forms.Label {
                Text = label, AutoSize = true, Margin = System.Windows.Forms.Padding.Empty, Font = Theme.LabelFont
            }, column, 0);
            control.Dock = System.Windows.Forms.DockStyle.Fill;
            control.Margin = new System.Windows.Forms.Padding(0, 0, column == 2 ? 0 : 16, 0);
            fields.Controls.Add(control, column, 1);
        }
    }
}
