namespace LendingSystem.UI
{
    partial class LoanCalculatorForm
    {
        private System.ComponentModel.IContainer components=null;private System.Windows.Forms.Label resultLabel;
        protected override void Dispose(bool disposing){if(disposing&&components!=null)components.Dispose();base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.components=new System.ComponentModel.Container();this.resultLabel=new System.Windows.Forms.Label();this.SuspendLayout();this.Text="Cash-A-Bay | Loan Calculator";this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent;this.ClientSize=new System.Drawing.Size(760,560);this.BackColor=System.Drawing.Color.FromArgb(245,247,249);
            var title=new System.Windows.Forms.Label(){Text="Loan calculator",AutoSize=true,Font=new System.Drawing.Font("Segoe UI",22F,System.Drawing.FontStyle.Bold),ForeColor=System.Drawing.Color.FromArgb(35,48,60),Location=new System.Drawing.Point(28,22)};this.Controls.Add(title);var subtitle=new System.Windows.Forms.Label(){Text="Explore an illustrative repayment estimate. The calculation is not connected to lending rules.",AutoSize=true,ForeColor=System.Drawing.Color.FromArgb(111,126,139),Location=new System.Drawing.Point(32,70)};this.Controls.Add(subtitle);
            var panel=new System.Windows.Forms.Panel(){BackColor=System.Drawing.Color.White,Location=new System.Drawing.Point(32,112),Size=new System.Drawing.Size(690,280)};this.Controls.Add(panel);
            AddLabel(panel,"Loan product",25,24);AddCombo(panel,25,52,290,"Personal Loan","Emergency Loan","Salary Loan");AddLabel(panel,"Loan amount (₱)",365,24);AddText(panel,365,52,280,"25,000");AddLabel(panel,"Annual interest rate (%)",25,112);AddText(panel,25,140,290,"12");AddLabel(panel,"Repayment term",365,112);AddCombo(panel,365,140,280,"12 months","6 months","18 months","24 months");AddLabel(panel,"Payment frequency",25,200);AddCombo(panel,25,228,290,"Monthly","Semi-monthly","Weekly");
            var calc=new System.Windows.Forms.Button(){Text="Show estimate",Location=new System.Drawing.Point(32,420),Size=new System.Drawing.Size(160,40),BackColor=System.Drawing.Color.FromArgb(20,137,119),ForeColor=System.Drawing.Color.White,FlatStyle=System.Windows.Forms.FlatStyle.Flat,Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold)};calc.Click+=new System.EventHandler(this.Calculate_Click);this.Controls.Add(calc);
            this.resultLabel.AutoSize=false;this.resultLabel.Location=new System.Drawing.Point(215,414);this.resultLabel.Size=new System.Drawing.Size(500,65);this.resultLabel.Font=new System.Drawing.Font("Segoe UI",10F,System.Drawing.FontStyle.Bold);this.resultLabel.ForeColor=System.Drawing.Color.FromArgb(35,48,60);this.resultLabel.Text="Estimated installment and schedule will appear here.";this.Controls.Add(this.resultLabel);
            var note=new System.Windows.Forms.Label(){Text="Illustrative sample output only. Confirm rates and fees with an authorized loan officer.",AutoSize=true,ForeColor=System.Drawing.Color.FromArgb(111,126,139),Location=new System.Drawing.Point(32,500)};this.Controls.Add(note);this.ResumeLayout(false);this.PerformLayout();
        }
        private void AddLabel(System.Windows.Forms.Control p,string t,int x,int y){p.Controls.Add(new System.Windows.Forms.Label(){Text=t,Location=new System.Drawing.Point(x,y),AutoSize=true,Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold)});}
        private void AddText(System.Windows.Forms.Control p,int x,int y,int w,string value){p.Controls.Add(new System.Windows.Forms.TextBox(){Text=value,Location=new System.Drawing.Point(x,y),Width=w,Font=new System.Drawing.Font("Segoe UI",10F)});}
        private void AddCombo(System.Windows.Forms.Control p,int x,int y,int w,string first,params string[] items){var c=new System.Windows.Forms.ComboBox(){Location=new System.Drawing.Point(x,y),Width=w,Font=new System.Drawing.Font("Segoe UI",10F),DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList};c.Items.Add(first);c.Items.AddRange(items);c.SelectedIndex=0;p.Controls.Add(c);}
    }
}
