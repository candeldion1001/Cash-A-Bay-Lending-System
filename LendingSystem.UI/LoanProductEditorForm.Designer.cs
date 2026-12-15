namespace LendingSystem.UI
{
    partial class LoanProductEditorForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layoutPanel, contentPanel, fieldsPanel;
        private System.Windows.Forms.Panel scrollPanel;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Label titleLabel, nameLabel, interestTypeLabel, rateLabel, feeLabel;
        private System.Windows.Forms.Label minLabel, maxLabel, termsLabel, docsLabel, collateralLabel, graceLabel, penaltyLabel;
        private System.Windows.Forms.TextBox nameBox, rateBox, feeBox, minBox, maxBox, docsBox, graceBox, penaltyBox;
        private System.Windows.Forms.ComboBox interestTypeBox;
        private System.Windows.Forms.CheckedListBox termsBox;
        private System.Windows.Forms.CheckBox collateralBox, activeBox;
        private System.Windows.Forms.Button saveButton, cancelButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.ComboBox methodBox;
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.layoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.contentPanel = new System.Windows.Forms.TableLayoutPanel();
            this.fieldsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.scrollPanel = new System.Windows.Forms.Panel();
            this.buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.interestTypeLabel = new System.Windows.Forms.Label();
            this.rateLabel = new System.Windows.Forms.Label();
            this.feeLabel = new System.Windows.Forms.Label();
            this.minLabel = new System.Windows.Forms.Label();
            this.maxLabel = new System.Windows.Forms.Label();
            this.termsLabel = new System.Windows.Forms.Label();
            this.docsLabel = new System.Windows.Forms.Label();
            this.collateralLabel = new System.Windows.Forms.Label();
            this.graceLabel = new System.Windows.Forms.Label();
            this.penaltyLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.interestTypeBox = new System.Windows.Forms.ComboBox();
            this.rateBox = new System.Windows.Forms.TextBox();
            this.feeBox = new System.Windows.Forms.TextBox();
            this.minBox = new System.Windows.Forms.TextBox();
            this.maxBox = new System.Windows.Forms.TextBox();
            this.termsBox = new System.Windows.Forms.CheckedListBox();
            this.docsBox = new System.Windows.Forms.TextBox();
            this.collateralBox = new System.Windows.Forms.CheckBox();
            this.graceBox = new System.Windows.Forms.TextBox();
            this.penaltyBox = new System.Windows.Forms.TextBox();
            this.activeBox = new System.Windows.Forms.CheckBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.Text = "Cash-A-Bay | Loan product";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ClientSize = new System.Drawing.Size(760, 650);
            this.MinimumSize = new System.Drawing.Size(640, 520);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);

            this.layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutPanel.Padding = new System.Windows.Forms.Padding(18);
            this.layoutPanel.ColumnCount = 1;
            this.layoutPanel.RowCount = 2;
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));

            this.scrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scrollPanel.AutoScroll = true;
            this.scrollPanel.Padding = new System.Windows.Forms.Padding(8);

            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.contentPanel.ColumnCount = 1;
            this.contentPanel.RowCount = 2;
            this.contentPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contentPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.contentPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 860F));
            this.contentPanel.Height = 910;

            this.titleLabel.Text = "Loan product details";
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(35, 48, 60);
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.titleLabel.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);

            this.fieldsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldsPanel.ColumnCount = 2;
            this.fieldsPanel.RowCount = 0;
            this.fieldsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.fieldsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));

            SetupLabel(this.nameLabel, "Product name"); SetupText(this.nameBox);
            AddRow(this.nameLabel, this.nameBox, 48);
            SetupLabel(this.interestTypeLabel, "Rate type (set at release)");
            this.interestTypeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.interestTypeBox.Items.AddRange(new object[] { "Fixed", "Variable" });
            AddRow(this.interestTypeLabel, this.interestTypeBox, 48);
            this.methodBox = new System.Windows.Forms.ComboBox();
            this.methodBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            var methodLabel = new System.Windows.Forms.Label();
            SetupLabel(methodLabel, "Interest calculation");
            AddRow(methodLabel, this.methodBox, 48);
            SetupLabel(this.rateLabel, "Annual interest rate (%)"); SetupText(this.rateBox);
            AddRow(this.rateLabel, this.rateBox, 48);
            SetupLabel(this.feeLabel, "Processing fee (%)"); SetupText(this.feeBox);
            AddRow(this.feeLabel, this.feeBox, 48);
            SetupLabel(this.minLabel, "Minimum amount (₱)"); SetupText(this.minBox);
            AddRow(this.minLabel, this.minBox, 48);
            SetupLabel(this.maxLabel, "Maximum amount (₱)"); SetupText(this.maxBox);
            AddRow(this.maxLabel, this.maxBox, 48);
            SetupLabel(this.termsLabel, "Available terms (months)");
            this.termsBox.CheckOnClick = true;
            this.termsBox.IntegralHeight = false;
            this.termsBox.Height = 126;
            AddRow(this.termsLabel, this.termsBox, 142);
            SetupLabel(this.docsLabel, "Required documents, one per line");
            this.docsBox.Multiline = true;
            this.docsBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.docsBox.Height = 120;
            AddRow(this.docsLabel, this.docsBox, 136);
            SetupLabel(this.collateralLabel, "Collateral requirement");
            this.collateralBox.Text = "Collateral is required";
            this.collateralBox.AutoSize = true;
            AddRow(this.collateralLabel, this.collateralBox, 44);
            SetupLabel(this.graceLabel, "Grace period (days)"); SetupText(this.graceBox);
            AddRow(this.graceLabel, this.graceBox, 48);
            SetupLabel(this.penaltyLabel, "Daily late penalty (%)"); SetupText(this.penaltyBox);
            AddRow(this.penaltyLabel, this.penaltyBox, 48);
            this.activeBox.Text = "Product is active";
            this.activeBox.AutoSize = true;
            AddRow(new System.Windows.Forms.Label(), this.activeBox, 44);
            this.contentPanel.Controls.Add(this.titleLabel, 0, 0);
            this.contentPanel.Controls.Add(this.fieldsPanel, 0, 1);
            this.scrollPanel.Controls.Add(this.contentPanel);

            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.buttonPanel.WrapContents = false;
            this.buttonPanel.Margin = new System.Windows.Forms.Padding(0);
            SetupButton(this.cancelButton, "Cancel", false);
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            SetupButton(this.saveButton, "Save product", true);
            this.saveButton.Click += new System.EventHandler(this.Save_Click);
            this.buttonPanel.Controls.Add(this.saveButton);
            this.buttonPanel.Controls.Add(this.cancelButton);

            this.layoutPanel.Controls.Add(this.scrollPanel, 0, 0);
            this.layoutPanel.Controls.Add(this.buttonPanel, 0, 1);
            this.Controls.Add(this.layoutPanel);
            this.AcceptButton = this.saveButton;
            this.CancelButton = this.cancelButton;
            this.ResumeLayout(false);
        }

        private void AddRow(System.Windows.Forms.Control label, System.Windows.Forms.Control input, int height)
        {
            var row = this.fieldsPanel.RowCount;
            this.fieldsPanel.RowCount++;
            label.Dock = System.Windows.Forms.DockStyle.Fill;
            label.Margin = new System.Windows.Forms.Padding(4, 4, 12, 4);
            input.Dock = System.Windows.Forms.DockStyle.Fill;
            input.Margin = new System.Windows.Forms.Padding(4);
            input.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.fieldsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, height));
            this.fieldsPanel.Controls.Add(label, 0, row);
            this.fieldsPanel.Controls.Add(input, 1, row);
        }

        private void SetupLabel(System.Windows.Forms.Label label, string text)
        {
            label.Text = text;
            label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            label.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            label.ForeColor = System.Drawing.Color.FromArgb(75, 90, 104);
        }

        private void SetupText(System.Windows.Forms.TextBox textBox)
        {
            textBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        }

        private void SetupButton(System.Windows.Forms.Button button, string text, bool primary)
        {
            button.Text = text;
            button.Size = new System.Drawing.Size(130, 40);
            button.Margin = new System.Windows.Forms.Padding(8, 4, 0, 4);
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.BackColor = primary ? System.Drawing.Color.FromArgb(20, 137, 119) : System.Drawing.Color.White;
            button.ForeColor = primary ? System.Drawing.Color.White : System.Drawing.Color.FromArgb(35, 48, 60);
        }
    }
}
