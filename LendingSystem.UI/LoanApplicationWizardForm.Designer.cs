namespace LendingSystem.UI
{
    partial class LoanApplicationWizardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl steps;
        private System.Windows.Forms.ComboBox borrowerBox, productBox, termBox;
        private System.Windows.Forms.TextBox amountBox, purposeBox, coMakerBox, collateralBox;
        private System.Windows.Forms.DateTimePicker releaseDatePicker;
        private System.Windows.Forms.Label summaryLabel;
        private System.Windows.Forms.Button backButton, nextButton, submitButton, cancelButton;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container(); this.steps = new System.Windows.Forms.TabControl(); this.borrowerBox = new System.Windows.Forms.ComboBox(); this.productBox = new System.Windows.Forms.ComboBox(); this.termBox = new System.Windows.Forms.ComboBox(); this.amountBox = new System.Windows.Forms.TextBox(); this.purposeBox = new System.Windows.Forms.TextBox(); this.coMakerBox = new System.Windows.Forms.TextBox(); this.collateralBox = new System.Windows.Forms.TextBox(); this.releaseDatePicker = new System.Windows.Forms.DateTimePicker(); this.summaryLabel = new System.Windows.Forms.Label(); this.backButton = new System.Windows.Forms.Button(); this.nextButton = new System.Windows.Forms.Button(); this.submitButton = new System.Windows.Forms.Button(); this.cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout(); this.Text = "Cash-A-Bay | Loan Application"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; this.ClientSize = new System.Drawing.Size(850, 610); this.MinimumSize = new System.Drawing.Size(760, 560); this.BackColor = System.Drawing.Color.FromArgb(245,247,249);
            this.steps.Location = new System.Drawing.Point(24,24); this.steps.Size = new System.Drawing.Size(802,490); this.steps.Font = new System.Drawing.Font("Segoe UI",9F); this.steps.SelectedIndexChanged += new System.EventHandler(this.Steps_SelectedIndexChanged);
            var page1 = new System.Windows.Forms.TabPage("1  Borrower and loan"); var page2 = new System.Windows.Forms.TabPage("2  Loan details"); var page3 = new System.Windows.Forms.TabPage("3  Documents and review");
            AddLabel(page1,"Borrower",28,32); SetupCombo(page1,this.borrowerBox,185,28,520);
            AddLabel(page1,"Loan product",28,88); SetupCombo(page1,this.productBox,185,84,520,"Personal Loan","Emergency Loan","Salary Loan"); this.productBox.SelectedIndexChanged += new System.EventHandler(this.Product_Changed);
            AddLabel(page1,"Requested amount (₱)",28,144); SetupText(page1,this.amountBox,185,140,250,"25000"); AddLabel(page1,"Purpose",28,200); SetupText(page1,this.purposeBox,185,196,520,"");
            AddLabel(page2,"Repayment term",28,32); SetupCombo(page2,this.termBox,185,28,300,"6 months","12 months","18 months","24 months"); AddLabel(page2,"Desired release date",28,88); this.releaseDatePicker.Location=new System.Drawing.Point(185,84); this.releaseDatePicker.Width=300; this.releaseDatePicker.MinDate=System.DateTime.Today; page2.Controls.Add(this.releaseDatePicker);
            AddLabel(page2,"Co-maker / guarantor",28,144); SetupText(page2,this.coMakerBox,185,140,520,"Optional"); AddLabel(page2,"Collateral notes",28,200); SetupText(page2,this.collateralBox,185,196,520,"Optional");
            AddLabel(page3,"Product requirements and document checklist",28,30); this.summaryLabel.Location=new System.Drawing.Point(28,65); this.summaryLabel.Size=new System.Drawing.Size(690,130); this.summaryLabel.Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold); page3.Controls.Add(this.summaryLabel);
            this.steps.TabPages.AddRange(new System.Windows.Forms.TabPage[] { page1,page2,page3 });
            SetupButton(this.backButton,"Back",24,540,false); this.backButton.Click += new System.EventHandler(this.Back_Click); SetupButton(this.nextButton,"Continue",560,540,true); this.nextButton.Click += new System.EventHandler(this.Next_Click); SetupButton(this.submitButton,"Submit application",540,540,true); this.submitButton.Click += new System.EventHandler(this.Submit_Click); SetupButton(this.cancelButton,"Cancel",698,540,false); this.cancelButton.DialogResult=System.Windows.Forms.DialogResult.Cancel; this.CancelButton=this.cancelButton;
            this.Controls.Add(this.steps);this.Controls.Add(this.backButton);this.Controls.Add(this.nextButton);this.Controls.Add(this.submitButton);this.Controls.Add(this.cancelButton);this.AcceptButton=this.nextButton;this.ResumeLayout(false);UpdateButtons();
        }
        private void AddLabel(System.Windows.Forms.Control p,string t,int x,int y) { p.Controls.Add(new System.Windows.Forms.Label { Text=t, Location=new System.Drawing.Point(x,y), Size=new System.Drawing.Size(155,26), Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold) }); }
        private void SetupCombo(System.Windows.Forms.Control p,System.Windows.Forms.ComboBox b,int x,int y,int w,params string[] values) { b.Location=new System.Drawing.Point(x,y);b.Width=w;b.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;b.Font=new System.Drawing.Font("Segoe UI",10F);if(values.Length>0){b.Items.AddRange(values);b.SelectedIndex=0;}p.Controls.Add(b); }
        private void SetupText(System.Windows.Forms.Control p,System.Windows.Forms.TextBox b,int x,int y,int w,string value) { b.Text=value;b.Location=new System.Drawing.Point(x,y);b.Width=w;b.Font=new System.Drawing.Font("Segoe UI",10F);p.Controls.Add(b); }
        private void AddCheck(System.Windows.Forms.Control p,string t,int x,int y) { p.Controls.Add(new System.Windows.Forms.CheckBox { Text=t, Location=new System.Drawing.Point(x,y), AutoSize=true, Font=new System.Drawing.Font("Segoe UI",10F) }); }
        private void SetupButton(System.Windows.Forms.Button b,string t,int x,int y,bool primary) { b.Text=t;b.Location=new System.Drawing.Point(x,y);b.Size=new System.Drawing.Size(140,38);b.FlatStyle=System.Windows.Forms.FlatStyle.Flat;b.BackColor=primary?System.Drawing.Color.FromArgb(20,137,119):System.Drawing.Color.White;b.ForeColor=primary?System.Drawing.Color.White:System.Drawing.Color.FromArgb(35,48,60);b.Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold); }
    }
}
