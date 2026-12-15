using System;
using System.Linq;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class LoanApplicationWizardForm : Form
    {
        private readonly LoanApplicationService service;
        private readonly BorrowerService borrowers;
        private readonly LoanProductService products;
        private readonly UserAccount currentUser;

        public LoanApplicationWizardForm() : this(null, null, null, new UserAccount { Role = "Borrower", Id = "designer", DisplayName = "Sample Borrower" }) { }

        internal LoanApplicationWizardForm(LoanApplicationService service, BorrowerService borrowers, LoanProductService products, UserAccount user)
        {
            this.service = service; this.borrowers = borrowers; this.products = products; currentUser = user;
            InitializeComponent(); ConfigureBorrower(); ConfigureProducts();
        }

        private void ConfigureProducts()
        {
            if (products == null)
            {
                documentsProvidedCombo.SetItems(new[] { "Government-issued ID", "Proof of income" });
                return;
            }
            productBox.Items.Clear();
            productBox.DisplayMember = nameof(LoanProduct.Name);
            foreach (var product in products.GetProducts(true)) productBox.Items.Add(product);
            if (productBox.Items.Count > 0) productBox.SelectedIndex = 0;
        }

        private void Product_Changed(object sender, EventArgs e)
        {
            if (products == null || productBox.SelectedItem == null) return;
            var product = productBox.SelectedItem as LoanProduct;
            if (product == null) return;
            termBox.Items.Clear(); foreach (var term in product.TermsMonths.OrderBy(x => x)) termBox.Items.Add(term + " months");
            if (termBox.Items.Count > 0) termBox.SelectedIndex = 0;
            documentsProvidedCombo.SetItems(product.RequiredDocuments);
            var documentNote = (product.RequiredDocuments == null || product.RequiredDocuments.Count == 0)
                ? "No required documents are configured for this product. "
                : "Select the required documents you can provide. ";
            documentsNoteLabel.Text = (product.CollateralRequired ? "Collateral is required. " : "Collateral is not required. ")
                + documentNote + "Staff will verify documents before release.";
        }

        private void ConfigureBorrower()
        {
            if (currentUser == null) return;
            if (String.Equals(currentUser.Role, "Borrower", StringComparison.OrdinalIgnoreCase))
            {
                borrowerBox.Items.Add(currentUser.DisplayName); borrowerBox.SelectedIndex = 0; borrowerBox.Enabled = false;
            }
            else if (borrowers != null)
            {
                foreach (var item in borrowers.GetBorrowers(false)) borrowerBox.Items.Add(new BorrowerChoice(item));
                if (borrowerBox.Items.Count > 0) borrowerBox.SelectedIndex = 0;
            }
        }

        private void Back_Click(object sender, EventArgs e) { if (steps.SelectedIndex > 0) steps.SelectedIndex--; UpdateButtons(); }
        private void Next_Click(object sender, EventArgs e)
        {
            if (steps.SelectedIndex == 0 && (productBox.SelectedItem == null || String.IsNullOrWhiteSpace(amountBox.Text) || String.IsNullOrWhiteSpace(purposeBox.Text)))
            { MessageBox.Show(this, "Choose a loan product and enter the requested amount and purpose.", "Application details", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (steps.SelectedIndex < steps.TabCount - 1) steps.SelectedIndex++;
            RefreshSummary(); UpdateButtons();
        }
        private void UpdateButtons()
        {
            var isFinalStep = steps.SelectedIndex == steps.TabCount - 1;
            backButton.Enabled = steps.SelectedIndex > 0;
            nextButton.Visible = !isFinalStep;
            submitButton.Visible = isFinalStep;
            AcceptButton = isFinalStep ? submitButton : nextButton;
        }
        private void RefreshSummary()
        {
            var borrowerChoice = borrowerBox.SelectedItem as BorrowerChoice;
            var borrowerName = borrowerChoice == null ? borrowerBox.Text : borrowerChoice.Profile.FullName;
            summaryLabel.Text = "Borrower: " + borrowerName
                + "\r\nProduct: " + productBox.Text + "    Requested amount: ₱ " + amountBox.Text
                + "\r\nPurpose: " + purposeBox.Text
                + "\r\nTerm: " + termBox.Text + "    Desired release: " + releaseDatePicker.Value.ToShortDateString()
                + "\r\nCo-maker / guarantor: " + coMakerBox.Text
                + "\r\nCollateral notes: " + collateralBox.Text;
        }
        private void Submit_Click(object sender, EventArgs e)
        {
            if (service == null) { MessageBox.Show(this, "The application service is not configured.", "Unable to submit", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                var choice = borrowerBox.SelectedItem as BorrowerChoice;
                if (choice == null && currentUser.Role != "Borrower") throw new InvalidOperationException("Select a borrower.");
                var borrowerName = choice == null ? currentUser.DisplayName : choice.Profile.FullName;
                var borrowerId = choice == null ? currentUser.Id : choice.Profile.AccountId;
                var product = productBox.SelectedItem as LoanProduct;
                if (product == null) throw new InvalidOperationException("Select a loan product.");
                var application = service.Submit(new LoanApplication { ProfileId = choice == null ? null : choice.Profile.Id, BorrowerAccountId = borrowerId, BorrowerName = borrowerName,
                    LoanProductId = product.Id, LoanProduct = product.Name, RequestedAmount = Decimal.Parse(amountBox.Text), Purpose = purposeBox.Text,
                    TermMonths = Int32.Parse(Convert.ToString(termBox.SelectedItem).Split(' ')[0]), DesiredReleaseDate = releaseDatePicker.Value.Date,
                    CoMaker = coMakerBox.Text, CollateralNotes = collateralBox.Text,
                    DocumentsProvided = documentsProvidedCombo.GetCheckedItems().ToList() });
                MessageBox.Show(this, "Application " + application.Reference + " was submitted with Pending status.", "Application submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Check application details", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void Steps_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (steps.SelectedIndex == steps.TabCount - 1) RefreshSummary();
            UpdateButtons();
        }
        private sealed class BorrowerChoice { public BorrowerProfile Profile { get; private set; } public BorrowerChoice(BorrowerProfile profile) { Profile = profile; } public override string ToString() { return Profile.FullName; } }
    }
}
