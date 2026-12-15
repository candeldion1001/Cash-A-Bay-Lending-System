namespace LendingSystem.UI
{
    partial class ModuleWorkspaceForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label titleLabel, subtitleLabel, statusLabel;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.ComboBox statusFilterBox;
        private System.Windows.Forms.Button primaryButton, secondaryButton, tertiaryButton;
        private LendingGrid recordGrid;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.titleLabel = new System.Windows.Forms.Label(); this.subtitleLabel = new System.Windows.Forms.Label(); this.statusLabel = new System.Windows.Forms.Label();
            this.searchBox = new System.Windows.Forms.TextBox(); this.statusFilterBox = new System.Windows.Forms.ComboBox();
            this.primaryButton = new System.Windows.Forms.Button(); this.secondaryButton = new System.Windows.Forms.Button(); this.tertiaryButton = new System.Windows.Forms.Button();
            this.recordGrid = new LendingGrid(); ((System.ComponentModel.ISupportInitialize)(this.recordGrid)).BeginInit(); this.SuspendLayout();
            this.BackColor = System.Drawing.Color.FromArgb(245,247,249); this.ClientSize = new System.Drawing.Size(1050,650); this.MinimumSize = new System.Drawing.Size(900,560); this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.titleLabel.AutoSize = true; this.titleLabel.Font = new System.Drawing.Font("Segoe UI",22F,System.Drawing.FontStyle.Bold); this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(35,48,60); this.titleLabel.Location = new System.Drawing.Point(28,24); this.titleLabel.Text = "Workspace";
            this.subtitleLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.subtitleLabel.AutoSize = false; this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI",9F); this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(111,126,139); this.subtitleLabel.Location = new System.Drawing.Point(32,72); this.subtitleLabel.Size = new System.Drawing.Size(970,36); this.subtitleLabel.Text = "Sample data for demonstration.";
            this.searchBox.Font = new System.Drawing.Font("Segoe UI",10F); this.searchBox.Location = new System.Drawing.Point(32,126); this.searchBox.Size = new System.Drawing.Size(335,32); this.searchBox.TextChanged += new System.EventHandler(this.SearchBox_TextChanged);
            this.statusFilterBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.statusFilterBox.Font = new System.Drawing.Font("Segoe UI",10F); this.statusFilterBox.Items.AddRange(new object[] {"All statuses","Pending","Under Review","Pending Level 2 Approval","Approved","Approved with Conditions","Rejected","Cancelled","Active","Paid","Draft","Pending review","Under review","For assessment","Awaiting documents","Current","Overdue","Ready for release","Posted","Available","Preview"}); this.statusFilterBox.SelectedIndex=0; this.statusFilterBox.Location = new System.Drawing.Point(379,126); this.statusFilterBox.Size = new System.Drawing.Size(200,32); this.statusFilterBox.SelectedIndexChanged += new System.EventHandler(this.StatusFilterBox_SelectedIndexChanged);
            ConfigureButton(this.primaryButton,"Primary",32,175,new System.EventHandler(this.PrimaryButton_Click),true); ConfigureButton(this.secondaryButton,"Details",170,175,new System.EventHandler(this.SecondaryButton_Click),false); ConfigureButton(this.tertiaryButton,"More",308,175,new System.EventHandler(this.TertiaryButton_Click),false);
            this.recordGrid.AllowUserToAddRows=false; this.recordGrid.AllowUserToDeleteRows=false; this.recordGrid.Anchor=((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top|System.Windows.Forms.AnchorStyles.Bottom)|System.Windows.Forms.AnchorStyles.Left)|System.Windows.Forms.AnchorStyles.Right)));  this.recordGrid.Location=new System.Drawing.Point(0,230); this.recordGrid.MultiSelect=false; this.recordGrid.ReadOnly=true; this.recordGrid.RowHeadersVisible=false; this.recordGrid.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.recordGrid.Size=new System.Drawing.Size(1050,350); this.recordGrid.CellDoubleClick+=new System.Windows.Forms.DataGridViewCellEventHandler(this.Grid_CellDoubleClick);
            this.recordGrid.Columns.Add("Reference", "Reference");
            this.recordGrid.Columns.Add("Customeritem", "Customer / item");
            this.recordGrid.Columns.Add("Type", "Type");
            this.recordGrid.Columns.Add("Amountvalue", "Amount / value");
            this.recordGrid.Columns.Add("Status", "Status");
            this.recordGrid.Columns.Add("Updated", "Updated");
            this.recordGrid.Columns["Reference"].FillWeight = 175F;
            this.recordGrid.Columns["Customeritem"].FillWeight = 139F;
            this.recordGrid.Columns["Type"].FillWeight = 126F;
            this.recordGrid.Columns["Amountvalue"].FillWeight = 111F;
            this.recordGrid.Columns["Status"].FillWeight = 173F;
            this.recordGrid.Columns["Updated"].FillWeight = 141F;
            this.recordGrid.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.statusLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.statusLabel.AutoSize=true; this.statusLabel.Font=new System.Drawing.Font("Segoe UI",8.5F); this.statusLabel.ForeColor=System.Drawing.Color.FromArgb(111,126,139); this.statusLabel.Location=new System.Drawing.Point(34,596); this.statusLabel.Text="Sample records. Changes are not saved.";
            this.Controls.Add(this.titleLabel); this.Controls.Add(this.subtitleLabel); this.Controls.Add(this.searchBox); this.Controls.Add(this.statusFilterBox); this.Controls.Add(this.primaryButton); this.Controls.Add(this.secondaryButton); this.Controls.Add(this.tertiaryButton); this.Controls.Add(this.recordGrid); this.Controls.Add(this.statusLabel); this.Name="ModuleWorkspaceForm"; this.Text="Cash-A-Bay | Workspace"; ((System.ComponentModel.ISupportInitialize)(this.recordGrid)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
        private void ConfigureButton(System.Windows.Forms.Button b,string text,int x,int y,System.EventHandler click,bool primary)
        {
            b.BackColor=primary?System.Drawing.Color.FromArgb(20,137,119):System.Drawing.Color.White; b.FlatStyle=System.Windows.Forms.FlatStyle.Flat; b.FlatAppearance.BorderColor=System.Drawing.Color.FromArgb(20,137,119); b.Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold); b.ForeColor=primary?System.Drawing.Color.White:System.Drawing.Color.FromArgb(20,105,92); b.Location=new System.Drawing.Point(x,y); b.Size=new System.Drawing.Size(126,38); b.Text=text; b.UseVisualStyleBackColor=false; b.Click+=click;
        }
    }
}
