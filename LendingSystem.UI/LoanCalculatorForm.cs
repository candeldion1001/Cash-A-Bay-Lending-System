using System;
using System.Windows.Forms;
namespace LendingSystem.UI
{
    public partial class LoanCalculatorForm : Form
    {
        public LoanCalculatorForm(){InitializeComponent();}
        private void Calculate_Click(object sender,EventArgs e){resultLabel.Text="Example only: estimated installment ₱ 2,291.67 / month\r\nIllustrative figures; no calculation service is connected.";}
    }
}
