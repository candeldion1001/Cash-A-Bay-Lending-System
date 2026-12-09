namespace LendingSystem.UI
{
    partial class LoanApplicationWizardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layoutPanel;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.TabControl steps;
        private System.Windows.Forms.ComboBox borrowerBox, productBox, termBox;
        private System.Windows.Forms.TextBox amountBox, purposeBox, coMakerBox, collateralBox;
        private System.Windows.Forms.DateTimePicker releaseDatePicker;
        private System.Windows.Forms.Label summaryLabel, documentsHeaderLabel, documentsNoteLabel;
        private System.Windows.Forms.ListBox requiredDocumentsList;
        private System.Windows.Forms.Button backButton, nextButton, submitButton, cancelButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.layoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.steps = new System.Windows.Forms.TabControl();
            this.borrowerBox = new System.Windows.Forms.ComboBox();
            this.productBox = new System.Windows.Forms.ComboBox();
            this.termBox = new System.Windows.Forms.ComboBox();
            this.amountBox = new System.Windows.Forms.TextBox();
            this.purposeBox = new System.Windows.Forms.TextBox();
            this.coMakerBox = new System.Windows.Forms.TextBox();
            this.collateralBox = new System.Windows.Forms.TextBox();
            this.releaseDatePicker = new System.Windows.Forms.DateTimePicker();
            this.summaryLabel = new System.Windows.Forms.Label();
            this.documentsHeaderLabel = new System.Windows.Forms.Label();
            this.documentsNoteLabel = new System.Windows.Forms.Label();
            this.requiredDocumentsList = new System.Windows.Forms.ListBox();
            this.backButton = new System.Windows.Forms.Button();
            this.nextButton = new System.Windows.Forms.Button();
            this.submitButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();

            this.SuspendLayout();
            this.Text = "Cash-A-Bay | Loan Application";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ClientSize = new System.Drawing.Size(850, 610);
            this.MinimumSize = new System.Drawing.Size(720, 520);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 249);

            this.layoutPanel.ColumnCount = 1;
            this.layoutPanel.RowCount = 2;
            this.layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutPanel.Padding = new System.Windows.Forms.Padding(18);
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));

            this.steps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.steps.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.steps.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.steps.SelectedIndexChanged += new System.EventHandler(this.Steps_SelectedIndexChanged);

            var page1 = new System.Windows.Forms.TabPage("1  Borrower and loan");
            var page2 = new System.Windows.Forms.TabPage("2  Loan details");
            var page3 = new System.Windows.Forms.TabPage("3  Documents and review");
            page1.AutoScroll = true;
            page2.AutoScroll = true;
            page3.AutoScroll = true;

            AddLabel(page1, "Borrower", 28, 32);
            SetupCombo(page1, this.borrowerBox, 185, 28, 520);
            AddLabel(page1, "Loan product", 28, 88);
            SetupCombo(page1, this.productBox, 185, 84, 520, "Personal Loan", "Emergency Loan", "Salary Loan");
            this.productBox.SelectedIndexChanged += new System.EventHandler(this.Product_Changed);
            AddLabel(page1, "Requested amount (₱)", 28, 144);
            SetupText(page1, this.amountBox, 185, 140, 250, "25000", false);
            AddLabel(page1, "Purpose", 28, 200);
            SetupText(page1, this.purposeBox, 185, 196, 520, "", true);

            AddLabel(page2, "Repayment term", 28, 32);
            SetupCombo(page2, this.termBox, 185, 28, 300, "6 months", "12 months", "18 months", "24 months");
            AddLabel(page2, "Desired release date", 28, 88);
            this.releaseDatePicker.Location = new System.Drawing.Point(185, 84);
            this.releaseDatePicker.Width = 300;
            this.releaseDatePicker.MinDate = System.DateTime.Today;
            this.releaseDatePicker.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            page2.Controls.Add(this.releaseDatePicker);
            AddLabel(page2, "Co-maker / guarantor", 28, 144);
            SetupText(page2, this.coMakerBox, 185, 140, 520, "Optional", true);
            AddLabel(page2, "Collateral notes", 28, 200);
            SetupText(page2, this.collateralBox, 185, 196, 520, "Optional", true);

            this.documentsHeaderLabel.Text = "Application summary";
            this.documentsHeaderLabel.Location = new System.Drawing.Point(28, 30);
            this.documentsHeaderLabel.Size = new System.Drawing.Size(690, 26);
            this.documentsHeaderLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.documentsHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            page3.Controls.Add(this.documentsHeaderLabel);
            this.summaryLabel.Location = new System.Drawing.Point(28, 65);
            this.summaryLabel.Size = new System.Drawing.Size(690, 150);
            this.summaryLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.summaryLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            page3.Controls.Add(this.summaryLabel);
            var requiredHeader = new System.Windows.Forms.Label
            {
                Text = "Required documents for this loan product",
                Location = new System.Drawing.Point(28, 230),
                Size = new System.Drawing.Size(690, 26),
                Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold)
            };
            page3.Controls.Add(requiredHeader);
            this.requiredDocumentsList.Location = new System.Drawing.Point(28, 265);
            this.requiredDocumentsList.Size = new System.Drawing.Size(690, 125);
            this.requiredDocumentsList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.requiredDocumentsList.IntegralHeight = false;
            this.requiredDocumentsList.Items.AddRange(new object[] { "Government-issued ID", "Proof of income" });
            page3.Controls.Add(this.requiredDocumentsList);
            this.documentsNoteLabel.Text = "Document uploads and verification are not available yet.";
            this.documentsNoteLabel.Location = new System.Drawing.Point(28, 400);
            this.documentsNoteLabel.Size = new System.Drawing.Size(690, 36);
            this.documentsNoteLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.documentsNoteLabel.ForeColor = System.Drawing.Color.FromArgb(111, 126, 139);
            this.documentsNoteLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            page3.Controls.Add(this.documentsNoteLabel);

            this.steps.TabPages.AddRange(new System.Windows.Forms.TabPage[] { page1, page2, page3 });

            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.buttonPanel.WrapContents = false;
            this.buttonPanel.Margin = new System.Windows.Forms.Padding(0);
            this.buttonPanel.Padding = new System.Windows.Forms.Padding(0);
            SetupButton(this.cancelButton, "Cancel", false);
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            SetupButton(this.submitButton, "Submit application", true);
            this.submitButton.Click += new System.EventHandler(this.Submit_Click);
            SetupButton(this.nextButton, "Continue", true);
            this.nextButton.Click += new System.EventHandler(this.Next_Click);
            SetupButton(this.backButton, "Back", false);
            this.backButton.Click += new System.EventHandler(this.Back_Click);
            this.buttonPanel.Controls.Add(this.cancelButton);
            this.buttonPanel.Controls.Add(this.submitButton);
            this.buttonPanel.Controls.Add(this.nextButton);
            this.buttonPanel.Controls.Add(this.backButton);

            this.layoutPanel.Controls.Add(this.steps, 0, 0);
            this.layoutPanel.Controls.Add(this.buttonPanel, 0, 1);
            this.Controls.Add(this.layoutPanel);
            this.CancelButton = this.cancelButton;
            this.AcceptButton = this.nextButton;
            this.ResumeLayout(false);
            UpdateButtons();
        }

        private void AddLabel(System.Windows.Forms.Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new System.Windows.Forms.Label
            {
                Text = text,
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(155, 26),
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left
            });
        }

        private void SetupCombo(System.Windows.Forms.Control parent, System.Windows.Forms.ComboBox combo,
            int x, int y, int width, params string[] values)
        {
            combo.Location = new System.Drawing.Point(x, y);
            combo.Width = width;
            combo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            combo.Font = new System.Drawing.Font("Segoe UI", 10F);
            combo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            if (values.Length > 0)
            {
                combo.Items.AddRange(values);
                combo.SelectedIndex = 0;
            }
            parent.Controls.Add(combo);
        }

        private void SetupText(System.Windows.Forms.Control parent, System.Windows.Forms.TextBox textBox,
            int x, int y, int width, string value, bool stretch)
        {
            textBox.Text = value;
            textBox.Location = new System.Drawing.Point(x, y);
            textBox.Width = width;
            textBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            textBox.Anchor = stretch
                ? System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right
                : System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            parent.Controls.Add(textBox);
        }

        private void SetupButton(System.Windows.Forms.Button button, string text, bool primary)
        {
            button.Text = text;
            button.Size = new System.Drawing.Size(140, 38);
            button.Margin = new System.Windows.Forms.Padding(8, 4, 0, 4);
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.BackColor = primary ? System.Drawing.Color.FromArgb(20, 137, 119) : System.Drawing.Color.White;
            button.ForeColor = primary ? System.Drawing.Color.White : System.Drawing.Color.FromArgb(35, 48, 60);
            button.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        }
    }
}
