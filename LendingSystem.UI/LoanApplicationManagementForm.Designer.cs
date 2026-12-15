namespace LendingSystem.UI
{
    partial class LoanApplicationManagementForm
    {
        private System.ComponentModel.IContainer components=null;private LendingGrid applicationGrid;private System.Windows.Forms.TextBox searchBox,notesBox;private System.Windows.Forms.ComboBox statusBox;private System.Windows.Forms.Label countLabel;private System.Windows.Forms.Button newButton,reviewButton,documentsButton,historyButton,assessmentButton;
        protected override void Dispose(bool disposing){if(disposing&&components!=null)components.Dispose();base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.components=new System.ComponentModel.Container();this.applicationGrid=new LendingGrid();this.searchBox=new System.Windows.Forms.TextBox();this.notesBox=new System.Windows.Forms.TextBox();this.statusBox=new System.Windows.Forms.ComboBox();this.countLabel=new System.Windows.Forms.Label();this.newButton=new System.Windows.Forms.Button();this.reviewButton=new System.Windows.Forms.Button();this.documentsButton=new System.Windows.Forms.Button();this.historyButton=new System.Windows.Forms.Button();this.assessmentButton=new System.Windows.Forms.Button();((System.ComponentModel.ISupportInitialize)(this.applicationGrid)).BeginInit();this.SuspendLayout();
            this.Text="Cash-A-Bay | Loan Applications";this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent;this.ClientSize=new System.Drawing.Size(1120,690);this.MinimumSize=new System.Drawing.Size(950,600);this.BackColor=System.Drawing.Color.FromArgb(245,247,249);
            this.Controls.Add(new System.Windows.Forms.Label{Text="Loan applications",AutoSize=true,Location=new System.Drawing.Point(28,22),Font=new System.Drawing.Font("Segoe UI",22F,System.Drawing.FontStyle.Bold),ForeColor=System.Drawing.Color.FromArgb(35,48,60)});
            this.Controls.Add(new System.Windows.Forms.Label{Text="Review submitted requests and record a decision.",AutoSize=true,Location=new System.Drawing.Point(32,70),ForeColor=System.Drawing.Color.FromArgb(111,126,139)});
            this.searchBox.Location=new System.Drawing.Point(32,112);this.searchBox.Size=new System.Drawing.Size(360,32);this.searchBox.Font=new System.Drawing.Font("Segoe UI",10F);this.searchBox.TextChanged+=new System.EventHandler(this.Search_TextChanged);this.Controls.Add(this.searchBox);
            this.newButton.Text="New application";this.newButton.Location=new System.Drawing.Point(940,108);this.newButton.Size=new System.Drawing.Size(150,38);this.newButton.BackColor=System.Drawing.Color.FromArgb(20,137,119);this.newButton.ForeColor=System.Drawing.Color.White;this.newButton.FlatStyle=System.Windows.Forms.FlatStyle.Flat;this.newButton.Click+=new System.EventHandler(this.New_Click);
            this.newButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.Controls.Add(this.newButton);
            this.applicationGrid.Location=new System.Drawing.Point(0,165);
            this.applicationGrid.Size=new System.Drawing.Size(1120,340);
            this.applicationGrid.Anchor=((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top|System.Windows.Forms.AnchorStyles.Left)|System.Windows.Forms.AnchorStyles.Right)|System.Windows.Forms.AnchorStyles.Bottom)));
            this.applicationGrid.ReadOnly=true;
            this.applicationGrid.AllowUserToAddRows=false;
            this.applicationGrid.AllowUserToDeleteRows=false;
            this.applicationGrid.RowHeadersVisible=false;
            this.applicationGrid.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.applicationGrid.Columns.Add("Id", "Id");
            this.applicationGrid.Columns["Id"].Visible = false;
            this.applicationGrid.Columns.Add("Reference", "Reference");
            this.applicationGrid.Columns.Add("Borrower", "Borrower");
            this.applicationGrid.Columns.Add("Product", "Product");
            this.applicationGrid.Columns.Add("Amount", "Amount");
            this.applicationGrid.Columns.Add("Term", "Term");
            this.applicationGrid.Columns.Add("Status", "Status");
            this.applicationGrid.Columns.Add("Submitted", "Submitted");
            this.applicationGrid.Columns["Reference"].FillWeight = 174F;
            this.applicationGrid.Columns["Borrower"].FillWeight = 130F;
            this.applicationGrid.Columns["Product"].FillWeight = 117F;
            this.applicationGrid.Columns["Amount"].FillWeight = 95F;
            this.applicationGrid.Columns["Term"].FillWeight = 82F;
            this.applicationGrid.Columns["Status"].FillWeight = 172F;
            this.applicationGrid.Columns["Submitted"].FillWeight = 146F;
            this.applicationGrid.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.applicationGrid.Columns["Amount"].DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.applicationGrid.Columns["Amount"].HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Controls.Add(this.applicationGrid);
            this.countLabel.Location=new System.Drawing.Point(34,520);this.countLabel.AutoSize=true;this.countLabel.ForeColor=System.Drawing.Color.FromArgb(111,126,139);
            this.countLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.Controls.Add(this.countLabel);
            this.Controls.Add(new System.Windows.Forms.Label{Text="Set status",AutoSize=true,Anchor=System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left,Location=new System.Drawing.Point(32,560),Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold)});this.statusBox.Location=new System.Drawing.Point(32,586);this.statusBox.Size=new System.Drawing.Size(200,32);this.statusBox.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;this.statusBox.Items.AddRange(new object[]{"Under Review","Approved","Approved with Conditions","Rejected","Cancelled"});this.statusBox.SelectedIndex=0;
            this.statusBox.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.Controls.Add(this.statusBox);
            this.Controls.Add(new System.Windows.Forms.Label{Text="Review notes (required for rejection)",AutoSize=true,Anchor=System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left,Location=new System.Drawing.Point(260,560),Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold)});this.notesBox.Location=new System.Drawing.Point(260,586);this.notesBox.Size=new System.Drawing.Size(550,32);this.notesBox.Font=new System.Drawing.Font("Segoe UI",10F);
            this.notesBox.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.Controls.Add(this.notesBox);
            this.reviewButton.Text="Save decision";this.reviewButton.Location=new System.Drawing.Point(940,582);this.reviewButton.Size=new System.Drawing.Size(150,38);this.reviewButton.BackColor=System.Drawing.Color.FromArgb(20,137,119);this.reviewButton.ForeColor=System.Drawing.Color.White;this.reviewButton.FlatStyle=System.Windows.Forms.FlatStyle.Flat;this.reviewButton.Click+=new System.EventHandler(this.Review_Click);
            this.reviewButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.Controls.Add(this.reviewButton);
            this.documentsButton.Text="Documents";this.documentsButton.Location=new System.Drawing.Point(820,582);this.documentsButton.Size=new System.Drawing.Size(110,38);this.documentsButton.Click+=new System.EventHandler(this.Documents_Click);
            this.documentsButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.Controls.Add(this.documentsButton);
            this.historyButton.Text="Status history";this.historyButton.Location=new System.Drawing.Point(820,630);this.historyButton.Size=new System.Drawing.Size(130,32);this.historyButton.Click+=new System.EventHandler(this.History_Click);
            this.historyButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.Controls.Add(this.historyButton);
            this.assessmentButton.Text="Credit review";this.assessmentButton.Location=new System.Drawing.Point(758,108);this.assessmentButton.Size=new System.Drawing.Size(170,38);this.assessmentButton.Click+=new System.EventHandler(this.Assessment_Click);
            this.assessmentButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.Controls.Add(this.assessmentButton);
            ((System.ComponentModel.ISupportInitialize)(this.applicationGrid)).EndInit();this.ResumeLayout(false);this.PerformLayout();
        }
    }
}
