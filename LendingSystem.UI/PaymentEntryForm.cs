using System;
using System.Windows.Forms;
namespace LendingSystem.UI
{
    public partial class PaymentEntryForm : Form
    {
        public PaymentEntryForm(){InitializeComponent();}
        private void Preview_Click(object sender,EventArgs e){receiptText.Text="CASH-A-BAY LENDING SYSTEM\r\nPAYMENT RECEIPT PREVIEW\r\n\r\nCustomer: "+customerBox.Text+"\r\nLoan: "+loanBox.Text+"\r\nAmount: ₱ "+amountBox.Text+"\r\nMethod: "+methodBox.Text+"\r\n\r\nPreview only · Not posted";}
        private void Process_Click(object sender,EventArgs e){MessageBox.Show(this,"Payment preview complete. No payment was posted and no receipt was saved.","Preview only",MessageBoxButtons.OK,MessageBoxIcon.Information);}
    }
}
