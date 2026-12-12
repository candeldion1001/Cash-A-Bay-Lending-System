namespace LendingSystem.UI
{
    partial class LoanCalculatorForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox productBox, termBox;
        private System.Windows.Forms.TextBox amountBox;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.DataGridView scheduleGrid;
        private System.Windows.Forms.Button calculateButton;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container(); productBox = new System.Windows.Forms.ComboBox(); termBox = new System.Windows.Forms.ComboBox(); amountBox = new System.Windows.Forms.TextBox(); resultLabel = new System.Windows.Forms.Label(); scheduleGrid = new System.Windows.Forms.DataGridView(); calculateButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)scheduleGrid).BeginInit(); SuspendLayout();
            Text = "Cash-A-Bay | Loan Calculator"; StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; ClientSize = new System.Drawing.Size(850, 650); MinimumSize = new System.Drawing.Size(740, 540); BackColor = System.Drawing.Color.FromArgb(245,247,249);
            var title = new System.Windows.Forms.Label { Text="Loan computation", AutoSize=true, Font=new System.Drawing.Font("Segoe UI",22F,System.Drawing.FontStyle.Bold), Location=new System.Drawing.Point(28,22) }; Controls.Add(title);
            AddLabel("Loan product",32,82); productBox.Location=new System.Drawing.Point(32,108);productBox.Size=new System.Drawing.Size(300,30);productBox.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;productBox.SelectedIndexChanged+=Product_Changed;Controls.Add(productBox);
            AddLabel("Principal amount (₱)",360,82);amountBox.Location=new System.Drawing.Point(360,108);amountBox.Size=new System.Drawing.Size(200,30);amountBox.Text="25000";Controls.Add(amountBox);
            AddLabel("Preferred term (months)",590,82);termBox.Location=new System.Drawing.Point(590,108);termBox.Size=new System.Drawing.Size(220,30);termBox.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;Controls.Add(termBox);
            calculateButton.Text="Calculate schedule";calculateButton.Location=new System.Drawing.Point(32,155);calculateButton.Size=new System.Drawing.Size(170,38);calculateButton.BackColor=System.Drawing.Color.FromArgb(20,137,119);calculateButton.ForeColor=System.Drawing.Color.White;calculateButton.FlatStyle=System.Windows.Forms.FlatStyle.Flat;calculateButton.Click+=Calculate_Click;Controls.Add(calculateButton);
            resultLabel.Location=new System.Drawing.Point(220,150);resultLabel.Size=new System.Drawing.Size(600,62);resultLabel.Text="Select a product and calculate an estimate.";resultLabel.Font=new System.Drawing.Font("Segoe UI",10F,System.Drawing.FontStyle.Bold);Controls.Add(resultLabel);
            scheduleGrid.Location=new System.Drawing.Point(32,230);scheduleGrid.Size=new System.Drawing.Size(778,360);scheduleGrid.Anchor=System.Windows.Forms.AnchorStyles.Top|System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Left|System.Windows.Forms.AnchorStyles.Right;scheduleGrid.ReadOnly=true;scheduleGrid.AllowUserToAddRows=false;scheduleGrid.RowHeadersVisible=false;scheduleGrid.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;scheduleGrid.Columns.Add("Month","Month");scheduleGrid.Columns.Add("Payment","Payment");scheduleGrid.Columns.Add("Principal","Principal");scheduleGrid.Columns.Add("Interest","Interest");scheduleGrid.Columns.Add("Balance","Balance");Controls.Add(scheduleGrid);
            var note=new System.Windows.Forms.Label{Text="Estimate uses the selected product's annual rate and processing fee; actual approval and charges may differ.",AutoSize=true,Location=new System.Drawing.Point(32,605),ForeColor=System.Drawing.Color.FromArgb(111,126,139)};Controls.Add(note);
            ((System.ComponentModel.ISupportInitialize)scheduleGrid).EndInit();ResumeLayout(false);PerformLayout();
        }
        private void AddLabel(string text,int x,int y){Controls.Add(new System.Windows.Forms.Label{Text=text,AutoSize=true,Location=new System.Drawing.Point(x,y),Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold)});}
    }
}
