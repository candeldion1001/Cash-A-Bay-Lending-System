using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class LoanProductEditorForm : Form
    {
        private readonly LoanProductService service;
        private readonly LoanProduct originalProduct;

        public LoanProductEditorForm() : this(null, new LoanProduct()) { }

        internal LoanProductEditorForm(LoanProductService service, LoanProduct product)
        {
            this.service = service;
            originalProduct = product ?? new LoanProduct();
            InitializeComponent();
            var isNewProduct = String.IsNullOrWhiteSpace(originalProduct.Name);
            Text = isNewProduct ? "Cash-A-Bay | New Loan Product" : "Cash-A-Bay | Edit Loan Product";
            titleLabel.Text = isNewProduct ? "Create a loan product" : "Edit loan product";
            PopulateFields(originalProduct);
        }

        private void PopulateFields(LoanProduct product)
        {
            nameBox.Text = product.Name ?? String.Empty;
            methodBox.Items.AddRange(InterestCalculator.Methods);
            methodBox.SelectedItem = product.CalculationMethod;
            interestTypeBox.SelectedItem = product.InterestType == "Variable" ? "Variable" : "Fixed";
            rateBox.Text = product.AnnualInterestRate.ToString(CultureInfo.CurrentCulture);
            feeBox.Text = product.ProcessingFee.ToString(CultureInfo.CurrentCulture);
            minBox.Text = product.MinimumAmount.ToString(CultureInfo.CurrentCulture);
            maxBox.Text = product.MaximumAmount.ToString(CultureInfo.CurrentCulture);
            foreach (var months in Enumerable.Range(1, 120))
            {
                var index = termsBox.Items.Add(new TermOption(months));
                if (product.TermsMonths.Contains(months)) termsBox.SetItemChecked(index, true);
            }
            docsBox.Text = String.Join(Environment.NewLine, product.RequiredDocuments ?? new System.Collections.Generic.List<string>());
            collateralBox.Checked = product.CollateralRequired;
            graceBox.Text = product.GracePeriodDays.ToString(CultureInfo.CurrentCulture);
            penaltyBox.Text = product.LatePenaltyRate.ToString(CultureInfo.CurrentCulture);
            activeBox.Checked = product.IsActive;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                var product = new LoanProduct
                {
                    Id = originalProduct.Id,
                    Name = nameBox.Text,
                    CalculationMethod = Convert.ToString(methodBox.SelectedItem),
                    InterestType = Convert.ToString(interestTypeBox.SelectedItem),
                    AnnualInterestRate = Parse(rateBox, "annual interest rate"),
                    ProcessingFee = Parse(feeBox, "processing fee"),
                    MinimumAmount = Parse(minBox, "minimum amount"),
                    MaximumAmount = Parse(maxBox, "maximum amount"),
                    TermsMonths = termsBox.CheckedItems.Cast<TermOption>().Select(term => term.Months).ToList(),
                    RequiredDocuments = docsBox.Lines.Where(line => !String.IsNullOrWhiteSpace(line)).Select(line => line.Trim()).ToList(),
                    CollateralRequired = collateralBox.Checked,
                    GracePeriodDays = Int32.Parse(graceBox.Text, CultureInfo.CurrentCulture),
                    LatePenaltyRate = Parse(penaltyBox, "late penalty rate"),
                    IsActive = activeBox.Checked
                };
                if (service == null)
                {
                    MessageBox.Show(this, "Saving is unavailable in the designer preview.", "Loan product", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                service.Save(product);
                Product = product;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Check product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static decimal Parse(TextBox box, string label)
        {
            decimal value;
            if (!Decimal.TryParse(box.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
                throw new ArgumentException("Enter a valid " + label + ".");
            return value;
        }

        internal LoanProduct Product { get; private set; }

        private sealed class TermOption
        {
            public int Months { get; private set; }
            public TermOption(int months) { Months = months; }
            public override string ToString() { return Months + " months"; }
        }
    }
}
