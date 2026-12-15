using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class LoanCalculatorForm : Form
    {
        private readonly LoanProductService products;
        public LoanCalculatorForm() : this(null) { }
        public LoanCalculatorForm(LoanProductService products)
        {
            this.products = products; InitializeComponent(); productBox.DisplayMember = "Name";
            var items = products == null ? new[] { new LoanProduct { Name="Sample Personal Loan", AnnualInterestRate=12m, ProcessingFee=2m, TermsMonths=new System.Collections.Generic.List<int>{6,12,18,24} } } : products.GetProducts(true).ToArray();
            foreach (var item in items) productBox.Items.Add(item);
            if (productBox.Items.Count > 0) productBox.SelectedIndex = 0;
        }
        private void Product_Changed(object sender, EventArgs e)
        {
            var product=productBox.SelectedItem as LoanProduct; if(product==null)return;
            termBox.Items.Clear(); foreach(var term in product.TermsMonths.OrderBy(x=>x))termBox.Items.Add(term);
            if(termBox.Items.Count>0)termBox.SelectedIndex=0;
        }
        private void Calculate_Click(object sender, EventArgs e)
        {
            var product=productBox.SelectedItem as LoanProduct; decimal principal;
            if(product==null||!Decimal.TryParse(amountBox.Text,NumberStyles.Number,CultureInfo.CurrentCulture,out principal)||termBox.SelectedItem==null)
            {MessageBox.Show(this,"Choose a product, amount, and available term.","Loan computation",MessageBoxButtons.OK,MessageBoxIcon.Information);return;}
            try
            {
                var result=LoanComputationService.Calculate(principal,product.AnnualInterestRate,product.ProcessingFee,(int)termBox.SelectedItem,product.CalculationMethod);
                resultLabel.Text=product.CalculationMethod+"  |  "+String.Format("Rate {0:N2}% yearly  |  Monthly estimate {1:C2}\r\nInterest {2:C2}  |  Service charge {3:C2}  |  Total payable {4:C2}",result.AnnualRate,result.MonthlyPayment,result.TotalInterest,result.ServiceCharge,result.TotalPayable);
                scheduleGrid.Rows.Clear();foreach(var row in result.Schedule)scheduleGrid.Rows.Add(row.Installment,(row.Payment + (row.Installment == 1 ? result.ServiceCharge : 0m)).ToString("C2"),row.Principal.ToString("C2"),row.Interest.ToString("C2"),row.Balance.ToString("C2"));
            }
            catch(Exception ex){MessageBox.Show(this,ex.Message,"Loan computation",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        }
    }
}
