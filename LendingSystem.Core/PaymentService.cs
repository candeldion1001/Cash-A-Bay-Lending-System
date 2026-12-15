using System;
using System.Collections.Generic;
using System.Linq;

namespace LendingSystem.Core
{
    public interface IPaymentRepository
    {
        IList<PaymentRecord> GetForBorrower(string accountId);
        IList<PaymentRecord> GetForApplication(string applicationId);
        IList<LoanInstallment> GetSchedule(string applicationId);
        LoanDisbursement GetDisbursement(string applicationId);
        void CreateScheduleIfMissing(IList<LoanInstallment> schedule);
        void UpdateScheduleState(IList<LoanInstallment> schedule);
        void Record(PaymentRecord payment, IList<PaymentAllocation> allocations, IList<LoanInstallment> schedule);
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

        public IList<LoanInstallment> GetSchedule(LoanApplication application, DateTime? asOf = null)
        {
            if (application == null) throw new ArgumentNullException("application");
            var schedule = repository.GetSchedule(application.Id).OrderBy(i => i.InstallmentNumber).ToList();
            var disbursement = repository.GetDisbursement(application.Id);
            if (schedule.Count == 0 && application.Status == "Active")
            {
                var product = products.GetProducts(false).FirstOrDefault(p => p.Name == application.LoanProduct);
                if (product == null) throw new InvalidOperationException("The loan product for this application could not be found.");

                var principal = disbursement == null ? application.RequestedAmount : disbursement.Principal;
                var rate = disbursement == null ? product.AnnualInterestRate : disbursement.AnnualInterestRate;
                var serviceCharge = disbursement == null
                    ? Decimal.Round(principal * product.ProcessingFee / 100m, 2, MidpointRounding.AwayFromZero)
                    : disbursement.ServiceCharge;
                var term = disbursement == null ? application.TermMonths : disbursement.TermMonths;
                var start = disbursement == null ? application.DesiredReleaseDate : disbursement.DisbursedAt;
                var serviceChargeRate = principal == 0m ? 0m : serviceCharge / principal * 100m;
                var computation = LoanComputationService.Calculate(principal, rate, serviceChargeRate, term, disbursement == null ? "Diminishing" : disbursement.CalculationMethod);
                schedule = computation.Schedule.Select(row => new LoanInstallment
                {
                    Id = Guid.NewGuid().ToString("N"), LoanApplicationId = application.Id,
                    InstallmentNumber = row.Installment, DueDate = start.Date.AddMonths(row.Installment),
                    PrincipalDue = row.Principal, InterestDue = row.Interest,
                    ChargesDue = row.Installment == 1 ? computation.ServiceCharge : 0m,
                    Status = "Upcoming"
                }).ToList();
                repository.CreateScheduleIfMissing(schedule);
                schedule = repository.GetSchedule(application.Id).OrderBy(i => i.InstallmentNumber).ToList();
            }
            var productSettings = disbursement != null && disbursement.DailyPenaltyRate.HasValue ? null : products.GetProducts(false).FirstOrDefault(p => p.Name == application.LoanProduct);
            if (schedule.Count == 0) return schedule;
            bool daily = disbursement != null && disbursement.DailyPenaltyRate.HasValue;
            if (!daily && productSettings == null) return schedule;
            if (application.Status == "Paid") return schedule;
            RefreshStatus(schedule, (asOf ?? DateTime.Today).Date,
                daily ? disbursement.GraceDays : productSettings.GracePeriodDays,
                daily ? disbursement.DailyPenaltyRate.Value : productSettings.LatePenaltyRate, daily);
            if (!asOf.HasValue) repository.UpdateScheduleState(schedule);
            return schedule;
        }

        public decimal GetOutstandingBalance(LoanApplication application)
        { return GetSchedule(application).Sum(i => i.Balance); }

        public PaymentRecord PreviewPayment(string applicationId, decimal amount, string method, DateTime paidAt,
            string recordedBy, bool advancePayment, bool earlySettlement)
        {
            IList<LoanInstallment> preview;
            IList<PaymentAllocation> ignored;
            return PreparePayment(applicationId, amount, method, paidAt, recordedBy, advancePayment, earlySettlement, out preview, out ignored);
        }

        public PaymentRecord RecordPayment(string applicationId, decimal amount, string method, DateTime paidAt,
            string recordedBy, bool advancePayment, bool earlySettlement)
        {
            IList<LoanInstallment> schedule;
            IList<PaymentAllocation> allocations;
            var payment = PreparePayment(applicationId, amount, method, paidAt, recordedBy, advancePayment, earlySettlement, out schedule, out allocations);
            repository.Record(payment, allocations, schedule);
            var application = applications.GetAll().First(a => a.Id == applicationId);
            GetSchedule(application);
            return payment;
        }

        private PaymentRecord PreparePayment(string applicationId, decimal amount, string method, DateTime paidAt,
            string recordedBy, bool advancePayment, bool earlySettlement, out IList<LoanInstallment> schedule, out IList<PaymentAllocation> allocations)
        {
            allocations = null;
            amount = Decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
            if (amount <= 0m) throw new ArgumentException("Enter a payment amount greater than zero.");
            if (String.IsNullOrWhiteSpace(method)) throw new ArgumentException("Choose a payment method.");
            if (paidAt.Date > DateTime.Today) throw new ArgumentException("Payment date cannot be in the future.");
            if (advancePayment && earlySettlement) throw new ArgumentException("Choose either an advance payment or early settlement.");
            var application = applications.GetAll().FirstOrDefault(a => a.Id == applicationId);
            if (application == null) throw new InvalidOperationException("The selected loan no longer exists.");
            if (application.Status != "Active") throw new InvalidOperationException("Payments can only be posted to an active loan.");
            var disbursement = repository.GetDisbursement(application.Id);
            var earliestPaymentDate = disbursement == null ? application.SubmittedAt.Date : disbursement.DisbursedAt.Date;
            if (paidAt.Date < earliestPaymentDate) throw new ArgumentException("Payment date cannot be before the loan was released.");

            schedule = GetSchedule(application, paidAt.Date);
            var balance = schedule.Sum(i => i.Balance);
            if (balance <= 0m) throw new InvalidOperationException("This loan has no remaining balance.");
            if (earlySettlement && amount != balance) throw new ArgumentException("Early settlement requires the full outstanding balance.");
            if (amount > balance) throw new ArgumentException("Payment cannot exceed the remaining balance of " + balance.ToString("C2") + ".");

            var eligible = schedule.Where(i => advancePayment || earlySettlement || i.DueDate.Date <= paidAt.Date).ToList();
            var eligibleBalance = eligible.Sum(i => i.Balance);
            if (!advancePayment && !earlySettlement && amount > eligibleBalance)
                throw new ArgumentException("This payment is larger than the amount currently due. Select Advance payment to pay future installments, or Early settlement to pay the full remaining balance.");

            var allocated = Allocate(amount, eligible);
            if (Decimal.Round(allocated.Sum(a => a.Total), 2) != Decimal.Round(amount, 2))
                throw new InvalidOperationException("The payment could not be fully allocated to scheduled amounts.");
            allocations = allocated;
            var paymentType = earlySettlement ? "Early Settlement" : advancePayment ? "Advance" : "Regular";
            var payment = new PaymentRecord
            {
                Id = Guid.NewGuid().ToString("N"),
                Reference = String.Empty,
                LoanApplicationId = application.Id, LoanReference = application.Reference,
                BorrowerName = application.BorrowerName, Amount = Decimal.Round(amount, 2), Method = method.Trim(),
                PaymentType = paymentType, PaidAt = paidAt, RecordedBy = String.IsNullOrWhiteSpace(recordedBy) ? "Staff" : recordedBy.Trim(),
                InterestAllocated = allocated.Sum(a => a.Interest), PrincipalAllocated = allocated.Sum(a => a.Principal),
                PenaltyAllocated = allocated.Sum(a => a.Penalty), ChargesAllocated = allocated.Sum(a => a.Charges),
                BalanceAfter = balance - amount
            };
            return payment;
        }

        private static List<PaymentAllocation> Allocate(decimal amount, IList<LoanInstallment> schedule)
        {
            var allocations = schedule.ToDictionary(i => i.Id, i => new PaymentAllocation { InstallmentId = i.Id });
            var remaining = amount;
            // Apply money to the earliest unpaid installment first. Within each
            // installment, preserve the required interest -> principal -> penalty
            // -> charges priority. This keeps a partial advance on the current
            // installment instead of marking every future month partially paid.
            foreach (var installment in schedule.OrderBy(i => i.InstallmentNumber))
            {
                if (remaining <= 0m) break;
                var allocation = allocations[installment.Id];
                AllocateToInstallment(ref remaining, installment.InterestDue - installment.InterestPaid, value => allocation.Interest += value);
                AllocateToInstallment(ref remaining, installment.PrincipalDue - installment.PrincipalPaid, value => allocation.Principal += value);
                AllocateToInstallment(ref remaining, installment.PenaltyDue - installment.PenaltyPaid, value => allocation.Penalty += value);
                AllocateToInstallment(ref remaining, installment.ChargesDue - installment.ChargesPaid, value => allocation.Charges += value);
            }
            return allocations.Values.Where(a => a.Total > 0m).ToList();
        }

        private static void AllocateToInstallment(ref decimal remaining, decimal available, Action<decimal> assign)
        {
            var amount = Math.Min(remaining, Math.Max(0m, available));
            if (amount <= 0m) return;
            assign(amount);
            remaining -= amount;
        }

        private static void RefreshStatus(IList<LoanInstallment> schedule, DateTime asOf, int graceDays, decimal penaltyRate, bool daily)
        {
            foreach (var installment in schedule)
            {
                var baseBalance = Math.Max(0m, installment.PrincipalDue - installment.PrincipalPaid)
                    + Math.Max(0m, installment.InterestDue - installment.InterestPaid)
                    + Math.Max(0m, installment.ChargesDue - installment.ChargesPaid);
                var graceEnd = installment.DueDate.Date.AddDays(graceDays);
                installment.DaysPastDue = asOf.Date > graceEnd ? Math.Max(1, (asOf.Date - graceEnd).Days) : 0;
                installment.PenaltyDue = installment.DaysPastDue > 0
                    ? Math.Max(installment.PenaltyPaid, installment.CarriedPenalty + PenaltyCalculator.Calculate(installment, baseBalance, graceEnd, penaltyRate, daily))
                    : Math.Max(installment.PenaltyPaid, installment.CarriedPenalty);
                if (installment.Balance <= 0m) installment.Status = "Paid";
                else if (installment.DaysPastDue > 0) installment.Status = "Overdue";
                else if (installment.TotalPaid > 0m) installment.Status = "Partially Paid";
                else if (asOf.Date >= installment.DueDate.Date) installment.Status = "Due";
                else installment.Status = "Upcoming";
            }
        }
    }
}
