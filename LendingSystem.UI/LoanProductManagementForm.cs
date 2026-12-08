using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.ComponentModel;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class LoanProductManagementForm : Form
    {
        private readonly LoanProductService service;
        private string selectedId;
        public LoanProductManagementForm() : this(CreateDefaultService()) { }
        internal LoanProductManagementForm(LoanProductService service){this.service=service;InitializeComponent();interestTypeBox.SelectedIndex=0;LoadProducts();}
        private static LoanProductService CreateDefaultService(){return new LoanProductService(LicenseManager.UsageMode==LicenseUsageMode.Designtime?(ILoanProductRepository)new DesignProductRepository():new LendingSystem.Data.MySqlLoanProductRepository());}
        private sealed class DesignProductRepository:ILoanProductRepository{private System.Collections.Generic.IList<LoanProduct> items=new System.Collections.Generic.List<LoanProduct>();public System.Collections.Generic.IList<LoanProduct> LoadAll(){return items.ToList();}public void SaveAll(System.Collections.Generic.IList<LoanProduct> products){items=products.ToList();}}
        private void LoadProducts(){productGrid.Rows.Clear();foreach(var p in service.GetProducts())productGrid.Rows.Add(p.Id,p.Name,p.InterestType,p.AnnualInterestRate.ToString("0.##"),p.ProcessingFee.ToString("0.##"),p.MinimumAmount.ToString("N2"),p.MaximumAmount.ToString("N2"),p.IsActive?"Active":"Inactive");}
        private void Grid_SelectionChanged(object sender,EventArgs e)
        {
            if(productGrid.CurrentRow==null)return;selectedId=Convert.ToString(productGrid.CurrentRow.Cells[0].Value);var p=service.GetProducts().FirstOrDefault(x=>x.Id==selectedId);if(p==null)return;
            nameBox.Text=p.Name;interestTypeBox.Text=p.InterestType;rateBox.Text=p.AnnualInterestRate.ToString(CultureInfo.InvariantCulture);feeBox.Text=p.ProcessingFee.ToString(CultureInfo.InvariantCulture);minBox.Text=p.MinimumAmount.ToString(CultureInfo.InvariantCulture);maxBox.Text=p.MaximumAmount.ToString(CultureInfo.InvariantCulture);for(int i=0;i<termsBox.Items.Count;i++)termsBox.SetItemChecked(i,false);foreach(var term in p.TermsMonths)for(int i=0;i<termsBox.Items.Count;i++)if(Convert.ToInt32(termsBox.Items[i])==term)termsBox.SetItemChecked(i,true);docsBox.Text=String.Join(Environment.NewLine,p.RequiredDocuments);collateralBox.Checked=p.CollateralRequired;graceBox.Text=p.GracePeriodDays.ToString();penaltyBox.Text=p.LatePenaltyRate.ToString(CultureInfo.InvariantCulture);activeBox.Checked=p.IsActive;
        }
        private void New_Click(object sender,EventArgs e){selectedId=null;productGrid.ClearSelection();productGrid.CurrentCell=null;nameBox.Clear();rateBox.Text="12";feeBox.Text="1";minBox.Text="1000";maxBox.Text="50000";for(int i=0;i<termsBox.Items.Count;i++)termsBox.SetItemChecked(i,false);docsBox.Clear();collateralBox.Checked=false;graceBox.Text="3";penaltyBox.Text="2";activeBox.Checked=true;nameBox.Focus();}
        private void Save_Click(object sender,EventArgs e)
        {
            try{var p=new LoanProduct{Id=selectedId??Guid.NewGuid().ToString("N"),Name=nameBox.Text,InterestType=interestTypeBox.Text,AnnualInterestRate=Parse(rateBox,"interest rate"),ProcessingFee=Parse(feeBox,"processing fee"),MinimumAmount=Parse(minBox,"minimum amount"),MaximumAmount=Parse(maxBox,"maximum amount"),TermsMonths=termsBox.CheckedItems.Cast<object>().Select(x=>Convert.ToInt32(x)).ToList(),RequiredDocuments=docsBox.Lines.Where(x=>!String.IsNullOrWhiteSpace(x)).Select(x=>x.Trim()).ToList(),CollateralRequired=collateralBox.Checked,GracePeriodDays=Int32.Parse(graceBox.Text),LatePenaltyRate=Parse(penaltyBox,"penalty rate"),IsActive=activeBox.Checked};service.Save(p);LoadProducts();MessageBox.Show(this,"Loan product saved.","Product management",MessageBoxButtons.OK,MessageBoxIcon.Information);}
            catch(Exception ex){MessageBox.Show(this,ex.Message,"Check product details",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        }
        private decimal Parse(TextBox box,string label){decimal value;if(!Decimal.TryParse(box.Text,NumberStyles.Number,CultureInfo.CurrentCulture,out value))throw new ArgumentException("Enter a valid "+label+".");return value;}
    }
}
