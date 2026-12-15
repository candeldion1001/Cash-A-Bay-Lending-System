namespace LendingSystem.UI
{
    partial class LoanProductManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layoutPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.FlowLayoutPanel footerPanel;
        private System.Windows.Forms.Label titleLabel, subtitleLabel, countLabel;
        private LendingGrid productGrid;
        private System.Windows.Forms.Button newButton, editButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.layoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.footerPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.countLabel = new System.Windows.Forms.Label();
            this.productGrid = new LendingGrid();
            this.newButton = new System.Windows.Forms.Button();
            this.editButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.productGrid)).BeginInit();
            this.SuspendLayout();

            this.Text = "Cash-A-Bay | Loan Products";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.MinimumSize = new System.Drawing.Size(720, 500);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);

            this.layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutPanel.Padding = new System.Windows.Forms.Padding(0, 24, 0, 12);
            this.layoutPanel.ColumnCount = 1;
            this.layoutPanel.RowCount = 3;
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));

            this.headerPanel.Margin = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.titleLabel.Text = "Loan product management";
            this.titleLabel.Location = new System.Drawing.Point(0, 0);
            this.titleLabel.Size = new System.Drawing.Size(900, 35);
            this.titleLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.headerPanel.Controls.Add(this.titleLabel);
            this.subtitleLabel.Text = "Manage rates, fees, amount limits, terms, documents, and collateral rules.";
            this.subtitleLabel.Location = new System.Drawing.Point(2, 39);
            this.subtitleLabel.Size = new System.Drawing.Size(900, 22);
            this.subtitleLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.headerPanel.Controls.Add(this.subtitleLabel);

            this.productGrid.Margin = System.Windows.Forms.Padding.Empty;
            this.productGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.productGrid.ReadOnly = true;
            this.productGrid.AllowUserToAddRows = false;
            this.productGrid.AllowUserToDeleteRows = false;
            this.productGrid.RowHeadersVisible = false;
            this.productGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.productGrid.MultiSelect = false;
            this.productGrid.Columns.Add("Id", "Id");
            this.productGrid.Columns.Add("Product", "Product");
            this.productGrid.Columns.Add("RateType", "Rate type");
            this.productGrid.Columns.Add("AnnualRate", "Annual rate %");
            this.productGrid.Columns.Add("Fee", "Fee %");
            this.productGrid.Columns.Add("MinAmount", "Min amount ₱");
            this.productGrid.Columns.Add("MaxAmount", "Max amount ₱");
            this.productGrid.Columns.Add("Status", "Status");
            this.productGrid.Columns["Product"].FillWeight = 120F;
            this.productGrid.Columns["RateType"].FillWeight = 121F;
            this.productGrid.Columns["AnnualRate"].FillWeight = 88F;
            this.productGrid.Columns["Fee"].FillWeight = 62F;
            this.productGrid.Columns["MinAmount"].FillWeight = 104F;
            this.productGrid.Columns["MaxAmount"].FillWeight = 104F;
            this.productGrid.Columns["Status"].FillWeight = 88F;
            this.productGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.productGrid.Columns[0].Visible = false;
            this.productGrid.SelectionChanged += new System.EventHandler(this.Grid_SelectionChanged);
            this.productGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Grid_CellDoubleClick);

            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.footerPanel.WrapContents = false;
            this.footerPanel.Margin = new System.Windows.Forms.Padding(16, 0, 24, 0);
            this.newButton.Text = "New product";
            this.newButton.Size = new System.Drawing.Size(150, 40);
            this.newButton.Margin = new System.Windows.Forms.Padding(8, 4, 0, 4);
            this.newButton.BackColor = System.Drawing.Color.FromArgb(20, 137, 119);
            this.newButton.ForeColor = System.Drawing.Color.White;
            this.newButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.newButton.Click += new System.EventHandler(this.New_Click);
            this.editButton.Text = "Edit selected";
            this.editButton.Size = new System.Drawing.Size(130, 40);
            this.editButton.Margin = new System.Windows.Forms.Padding(8, 4, 0, 4);
            this.editButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editButton.Enabled = false;
            this.editButton.Click += new System.EventHandler(this.Edit_Click);
            this.countLabel.AutoSize = true;
            this.countLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.countLabel.Margin = new System.Windows.Forms.Padding(8, 14, 8, 4);
            this.footerPanel.Controls.Add(this.newButton);
            this.footerPanel.Controls.Add(this.editButton);
            this.footerPanel.Controls.Add(this.countLabel);

            this.layoutPanel.Controls.Add(this.headerPanel, 0, 0);
            this.layoutPanel.Controls.Add(this.productGrid, 0, 1);
            this.layoutPanel.Controls.Add(this.footerPanel, 0, 2);
            this.Controls.Add(this.layoutPanel);
            ((System.ComponentModel.ISupportInitialize)(this.productGrid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
