using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class LoanProductManagementForm : Form
    {
        private readonly LoanProductService service;
        private readonly TextBox filter = new TextBox { Left = 90, Top = 38, Width = 290 };

        public LoanProductManagementForm() : this(CreateDefaultService()) { }

        internal LoanProductManagementForm(LoanProductService service)
        {
            this.service = service;
            InitializeComponent();
            subtitleLabel.Text = "Search";
            subtitleLabel.Width = 78;
            headerPanel.Controls.Add(filter);
            filter.BringToFront();
            filter.TextChanged += (s,e) => LoadProducts();
            LoadProducts();
        }

        private static LoanProductService CreateDefaultService()
        {
            var repository = LicenseManager.UsageMode == LicenseUsageMode.Designtime
                ? (ILoanProductRepository)new DesignProductRepository()
                : new LendingSystem.Data.MySqlLoanProductRepository();
            return new LoanProductService(repository);
        }

        private void LoadProducts()
        {
            productGrid.Rows.Clear();
            foreach (var product in service.GetProducts().Where(p => (p.Name + " " + p.CalculationMethod).IndexOf(filter.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0))
                productGrid.Rows.Add(product.Id, product.Name, product.InterestType + " / " + product.CalculationMethod,
                    product.AnnualInterestRate.ToString("0.##"), product.ProcessingFee.ToString("0.##"),
                    product.MinimumAmount.ToString("N2"), product.MaximumAmount.ToString("N2"),
                    product.IsActive ? "Active" : "Inactive");
            countLabel.Text = productGrid.Rows.Count + " loan products";
            UpdateEditButton();
        }

        private LoanProduct SelectedProduct()
        {
            if (productGrid.CurrentRow == null) return null;
            var id = Convert.ToString(productGrid.CurrentRow.Cells[0].Value);
            return service.GetProducts().FirstOrDefault(product => product.Id == id);
        }

        private void New_Click(object sender, EventArgs e)
        {
            using (var editor = new LoanProductEditorForm(service, new LoanProduct()))
                if (editor.ShowDialog(this) == DialogResult.OK) LoadProducts();
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            var selected = SelectedProduct();
            if (selected == null) return;
            using (var editor = new LoanProductEditorForm(service, selected))
                if (editor.ShowDialog(this) == DialogResult.OK) LoadProducts();
        }

        private void Grid_SelectionChanged(object sender, EventArgs e) { UpdateEditButton(); }
        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Edit_Click(sender, EventArgs.Empty);
        }

        private void UpdateEditButton() { editButton.Enabled = productGrid.CurrentRow != null; }

        private sealed class DesignProductRepository : ILoanProductRepository
        {
            private System.Collections.Generic.IList<LoanProduct> items = new System.Collections.Generic.List<LoanProduct>();
            public System.Collections.Generic.IList<LoanProduct> LoadAll() { return items.ToList(); }
            public void SaveAll(System.Collections.Generic.IList<LoanProduct> products) { items = products.ToList(); }
        }
    }
}
