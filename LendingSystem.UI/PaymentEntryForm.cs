using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using LendingSystem.Core;
namespace LendingSystem.UI
{
    public partial class PaymentEntryForm : Form
    {
        private readonly PaymentService payments;
        private readonly LoanApplicationService applications;
        private readonly UserAccount currentUser;
        private readonly List<LoanApplication> activeLoans = new List<LoanApplication>();

        public PaymentEntryForm() : this(null, null, null) { }

        internal PaymentEntryForm(PaymentService payments, LoanApplicationService applications, UserAccount currentUser)
        {
            this.payments = payments; this.applications = applications; this.currentUser = currentUser;
            InitializeComponent();
            loanBox.SelectedIndexChanged += Loan_SelectedIndexChanged;
            if (payments != null && applications != null) LoadActiveLoans();
        }

        private void LoadActiveLoans()
        {
            activeLoans.Clear(); loanBox.Items.Clear(); customerBox.Items.Clear();
            foreach (var loan in applications.GetAll().Where(a => a.Status == "Active"))
            {
                if (payments.GetOutstandingBalance(loan) <= 0m) continue;
                activeLoans.Add(loan);
                loanBox.Items.Add(loan.Reference + " · " + loan.LoanProduct + " · " + payments.GetOutstandingBalance(loan).ToString("C2") + " balance");
            }
            customerBox.DropDownStyle = ComboBoxStyle.DropDownList;
            customerBox.Enabled = false;
            if (loanBox.Items.Count > 0) loanBox.SelectedIndex = 0;
            else
            {
                customerBox.Text = "No active loan selected";
                amountBox.Clear();
                balanceLabel.Text = "No active balance is currently available.";
                previewButton.Enabled = false; processButton.Enabled = false;
                receiptText.Text = "No active loan with a balance is currently available for payment.";
            }
        }

        private LoanApplication SelectedLoan()
        { return loanBox.SelectedIndex >= 0 && loanBox.SelectedIndex < activeLoans.Count ? activeLoans[loanBox.SelectedIndex] : null; }

        private void Loan_SelectedIndexChanged(object sender, EventArgs e)
        {
            var loan = SelectedLoan();
            customerBox.Items.Clear();
            if (loan != null)
            {
                customerBox.Items.Add(loan.BorrowerName); customerBox.SelectedIndex = 0;
                balanceLabel.Text = "Remaining balance: " + payments.GetOutstandingBalance(loan).ToString("C2");
            }
        }

        private bool TryGetPayment(out decimal amount, out LoanApplication loan)
        {
            loan = SelectedLoan();
            if (loan == null) { amount = 0m; MessageBox.Show(this, "Select an active loan.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information); return false; }
            if (!Decimal.TryParse(amountBox.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out amount) || amount <= 0m)
            { MessageBox.Show(this, "Enter a payment amount greater than zero.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information); return false; }
            var balance = payments.GetOutstandingBalance(loan);
            if (amount > balance)
            { MessageBox.Show(this, "Payment cannot exceed the remaining balance of " + balance.ToString("C2") + ".", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information); return false; }
            if (methodBox.SelectedItem == null) { MessageBox.Show(this, "Choose a payment method.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information); return false; }
            return true;
        }

        private void Preview_Click(object sender,EventArgs e)
        {
            if (payments == null) { MessageBox.Show(this, "Payment storage is not configured.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            decimal amount; LoanApplication loan;
            if (!TryGetPayment(out amount, out loan)) return;
            var remaining = payments.GetOutstandingBalance(loan) - amount;
            receiptText.Text = "CASH-A-BAY LENDING SYSTEM\r\nPAYMENT RECEIPT PREVIEW\r\n\r\nBorrower: " + loan.BorrowerName +
                "\r\nLoan: " + loan.Reference + " · " + loan.LoanProduct + "\r\nAmount: " + amount.ToString("C2") +
                "\r\nMethod: " + methodBox.Text + "\r\nRemaining balance: " + remaining.ToString("C2") + "\r\n\r\nPreview only · Not posted";
        }

        private void Process_Click(object sender,EventArgs e)
        {
            if (payments == null) { MessageBox.Show(this, "Payment storage is not configured.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            decimal amount; LoanApplication loan;
            if (!TryGetPayment(out amount, out loan)) return;
            if (MessageBox.Show(this, "Post " + amount.ToString("C2") + " to " + loan.Reference + "?", "Confirm payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                var payment = payments.RecordPayment(loan.Id, amount, Convert.ToString(methodBox.SelectedItem), currentUser == null ? "Cashier" : currentUser.DisplayName);
                receiptText.Text = "CASH-A-BAY LENDING SYSTEM\r\nPAYMENT RECEIPT\r\n\r\nReceipt: " + payment.Reference +
                    "\r\nDate: " + payment.PaidAt.ToString("g") + "\r\nBorrower: " + payment.BorrowerName +
                    "\r\nLoan: " + payment.LoanReference + "\r\nAmount: " + payment.Amount.ToString("C2") +
                    "\r\nMethod: " + payment.Method + "\r\nRecorded by: " + payment.RecordedBy + "\r\n\r\nPayment posted.";
                MessageBox.Show(this, "Payment posted and receipt " + payment.Reference + " saved.", "Payment complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                amountBox.Clear(); LoadActiveLoans();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not post payment", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
