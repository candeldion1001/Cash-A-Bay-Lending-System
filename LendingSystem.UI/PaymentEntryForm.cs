using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Drawing;
using System.Drawing.Printing;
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
        private bool changingPaymentOptions;

        public PaymentEntryForm() : this(null, null, null) { }

        internal PaymentEntryForm(PaymentService payments, LoanApplicationService applications, UserAccount currentUser)
        {
            this.payments = payments; this.applications = applications; this.currentUser = currentUser;
            InitializeComponent();
            loanBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            loanBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            loanBox.SelectedIndexChanged += Loan_SelectedIndexChanged;
            printReceiptButton.Enabled = false;
            if (payments != null && applications != null) LoadActiveLoans();
        }

        private void LoadActiveLoans()
        {
            activeLoans.Clear(); loanBox.Items.Clear(); customerBox.Items.Clear();
            foreach (var loan in applications.GetAll().Where(a => a.Status == "Active"))
            {
                var outstanding = payments.GetOutstandingBalance(loan);
                if (outstanding <= 0m) continue;
                activeLoans.Add(loan);
                loanBox.Items.Add(loan.BorrowerName + " · " + loan.Reference + " · " + loan.LoanProduct + " · " + outstanding.ToString("C2") + " balance");
            }
            customerBox.DropDownStyle = ComboBoxStyle.DropDownList;
            customerBox.Enabled = true;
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
                if (settlementCheck.Checked) amountBox.Text = payments.GetOutstandingBalance(loan).ToString("0.00");
            }
        }

        private bool TryGetPayment(out decimal amount, out LoanApplication loan)
        {
            loan = SelectedLoan();
            if (loan == null) { amount = 0m; MessageBox.Show(this, "Select an active loan.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information); return false; }
            if (settlementCheck.Checked)
            {
                amount = payments.GetOutstandingBalance(loan);
                amountBox.Text = amount.ToString("0.00");
            }
            else if (!Decimal.TryParse(amountBox.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out amount)) amount = 0m;
            if (amount <= 0m)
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
            printReceiptButton.Enabled = false;
            try
            {
                var payment = payments.PreviewPayment(loan.Id, amount, Convert.ToString(methodBox.SelectedItem), paymentDatePicker.Value.Date,
                    currentUser == null ? "Cashier" : currentUser.DisplayName, advanceCheck.Checked, settlementCheck.Checked);
                receiptText.Text = "CASH-A-BAY LENDING SYSTEM\r\nOFFICIAL RECEIPT PREVIEW\r\n\r\nBorrower: " + loan.BorrowerName +
                    "\r\nLoan: " + loan.Reference + " · " + loan.LoanProduct + "\r\nAmount: " + amount.ToString("C2") +
                    "\r\nMethod: " + methodBox.Text + "\r\nPayment type: " + payment.PaymentType + "\r\nDate: " + paymentDatePicker.Value.ToString("d") +
                    "\r\n\r\nAllocation\r\nInterest: " + payment.InterestAllocated.ToString("C2") +
                    "\r\nPrincipal: " + payment.PrincipalAllocated.ToString("C2") + "\r\nPenalty: " + payment.PenaltyAllocated.ToString("C2") +
                    "\r\nCharges: " + payment.ChargesAllocated.ToString("C2") + "\r\nBalance after payment: " + payment.BalanceAfter.ToString("C2") +
                    "\r\n\r\nPreview only · Not posted";
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Payment preview", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        }

        private void Process_Click(object sender,EventArgs e)
        {
            if (payments == null) { MessageBox.Show(this, "Payment storage is not configured.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            decimal amount; LoanApplication loan;
            if (!TryGetPayment(out amount, out loan)) return;
            if (MessageBox.Show(this, "Post " + amount.ToString("C2") + " to " + loan.Reference + " on " + paymentDatePicker.Value.ToString("d") + "?", "Confirm payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                var payment = payments.RecordPayment(loan.Id, amount, Convert.ToString(methodBox.SelectedItem), paymentDatePicker.Value.Date,
                    currentUser == null ? "Cashier" : currentUser.DisplayName, advanceCheck.Checked, settlementCheck.Checked);
                receiptText.Text = "CASH-A-BAY LENDING SYSTEM\r\nOFFICIAL PAYMENT RECEIPT\r\n\r\nReceipt number: " + payment.Reference +
                    "\r\nDate: " + payment.PaidAt.ToString("g") + "\r\nBorrower: " + payment.BorrowerName +
                    "\r\nLoan: " + payment.LoanReference + "\r\nAmount: " + payment.Amount.ToString("C2") +
                    "\r\nMethod: " + payment.Method + "\r\nType: " + payment.PaymentType +
                    "\r\n\r\nAllocation\r\nInterest: " + payment.InterestAllocated.ToString("C2") +
                    "\r\nPrincipal: " + payment.PrincipalAllocated.ToString("C2") +
                    "\r\nPenalty: " + payment.PenaltyAllocated.ToString("C2") +
                    "\r\nCharges: " + payment.ChargesAllocated.ToString("C2") +
                    "\r\nBalance after payment: " + payment.BalanceAfter.ToString("C2") +
                    "\r\nRecorded by: " + payment.RecordedBy + "\r\n\r\nPayment posted.";
                printReceiptButton.Enabled = true;
                MessageBox.Show(this, "Payment posted and receipt " + payment.Reference + " saved.", "Payment complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                amountBox.Clear(); advanceCheck.Checked = false; settlementCheck.Checked = false; LoadActiveLoans();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not post payment", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void Advance_CheckedChanged(object sender, EventArgs e)
        {
            if (changingPaymentOptions || !advanceCheck.Checked) return;
            changingPaymentOptions = true; settlementCheck.Checked = false; amountBox.ReadOnly = false; changingPaymentOptions = false;
        }

        private void Settlement_CheckedChanged(object sender, EventArgs e)
        {
            if (changingPaymentOptions) return;
            changingPaymentOptions = true;
            if (settlementCheck.Checked)
            {
                advanceCheck.Checked = false;
                var loan = SelectedLoan();
                if (loan != null) amountBox.Text = payments.GetOutstandingBalance(loan).ToString("0.00");
                amountBox.ReadOnly = true;
            }
            else amountBox.ReadOnly = false;
            changingPaymentOptions = false;
        }

        private void PrintReceipt_Click(object sender, EventArgs e)
        {
            if (!printReceiptButton.Enabled) return;
            using (var document = new PrintDocument())
            using (var preview = new PrintPreviewDialog())
            {
                document.DocumentName = "Cash-A-Bay Receipt";
                document.PrintPage += (s, args) =>
                {
                    using (var font = new Font("Consolas", 10F))
                    using (var brush = new SolidBrush(Color.Black))
                        args.Graphics.DrawString(receiptText.Text, font, brush, args.MarginBounds);
                };
                preview.Document = document; preview.Width = 900; preview.Height = 700; preview.ShowDialog(this);
            }
        }
    }
}
