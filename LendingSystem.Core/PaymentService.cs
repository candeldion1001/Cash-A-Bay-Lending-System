using System;
using System.Collections.Generic;
using System.Linq;

namespace LendingSystem.Core
{
    public interface IPaymentRepository
    {
        IList<PaymentRecord> GetForBorrower(string accountId);
        IList<PaymentRecord> GetForApplication(string applicationId);
        decimal GetTotalPaid(string applicationId);
        decimal GetLoanTotalPayable(string applicationId, decimal calculatedFallback);
        void Record(PaymentRecord payment, decimal totalPayable);
    }

    public sealed class PaymentService
    {
        private readonly IPaymentRepository repository;
        private readonly LoanApplicationService applications;
        private readonly LoanProductService products;

        public PaymentService(IPaymentRepository repository, LoanApplicationService applications, LoanProductService products)
        {
            this.repository = repository ?? throw new ArgumentNullException("repository");
            this.applications = applications ?? throw new ArgumentNullException("applications");
            this.products = products ?? throw new ArgumentNullException("products");
        }

        public IList<PaymentRecord> GetForBorrower(string accountId) { return repository.GetForBorrower(accountId); }
        public IList<PaymentRecord> GetForApplication(string applicationId) { return repository.GetForApplication(applicationId); }

        public decimal GetOutstandingBalance(LoanApplication application)
        {
            if (application == null) throw new ArgumentNullException("application");
            var product = products.GetProducts(false).FirstOrDefault(p => p.Name == application.LoanProduct);
            if (product == null) throw new InvalidOperationException("The loan product for this application could not be found.");
            var calculated = LoanComputationService.Calculate(application.RequestedAmount, product.AnnualInterestRate, product.ProcessingFee, application.TermMonths).TotalPayable;
            var totalPayable = repository.GetLoanTotalPayable(application.Id, calculated);
            return Math.Max(0m, totalPayable - repository.GetTotalPaid(application.Id));
        }

        public PaymentRecord RecordPayment(string applicationId, decimal amount, string method, string recordedBy)
        {
            if (amount <= 0m) throw new ArgumentException("Enter a payment amount greater than zero.");
            if (String.IsNullOrWhiteSpace(method)) throw new ArgumentException("Choose a payment method.");
            var application = applications.GetAll().FirstOrDefault(a => a.Id == applicationId);
            if (application == null) throw new InvalidOperationException("The selected loan no longer exists.");
            if (application.Status != "Active") throw new InvalidOperationException("Payments can only be posted to an active loan.");
            var product = products.GetProducts(false).FirstOrDefault(p => p.Name == application.LoanProduct);
            if (product == null) throw new InvalidOperationException("The loan product for this application could not be found.");
            var calculated = LoanComputationService.Calculate(application.RequestedAmount, product.AnnualInterestRate, product.ProcessingFee, application.TermMonths).TotalPayable;
            var totalPayable = repository.GetLoanTotalPayable(application.Id, calculated);
            var remaining = totalPayable - repository.GetTotalPaid(application.Id);
            if (remaining <= 0m) throw new InvalidOperationException("This loan has no remaining balance.");
            if (amount > remaining) throw new ArgumentException("Payment cannot exceed the remaining balance of " + remaining.ToString("C2") + ".");

            var payment = new PaymentRecord
            {
                Id = Guid.NewGuid().ToString("N"),
                Reference = "PAY-" + DateTime.Now.ToString("yyyyMMdd") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant(),
                LoanApplicationId = application.Id, LoanReference = application.Reference,
                BorrowerName = application.BorrowerName, Amount = Decimal.Round(amount, 2), Method = method.Trim(),
                PaidAt = DateTime.Now, RecordedBy = String.IsNullOrWhiteSpace(recordedBy) ? "Staff" : recordedBy.Trim()
            };
            repository.Record(payment, totalPayable);
            return payment;
        }
    }
}
