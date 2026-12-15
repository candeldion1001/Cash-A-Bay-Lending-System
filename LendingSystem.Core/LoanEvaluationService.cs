using System;
using System.Collections.Generic;
using System.Linq;

namespace LendingSystem.Core
{
    public sealed class LoanAssessment
    {
        public int? Score { get; set; }
        public string Rating { get; set; }
        public int ExistingApplications { get; set; }
        public IList<string> History { get; set; }
        public IList<string> ScoreFactors { get; set; }
        public int ApprovalLevel { get; set; }
        public string ApprovalLevelName { get; set; }
        public string Limitation { get; set; }
    }

    public sealed class LoanEvaluationService
    {
        public LoanAssessment Assess(LoanApplication application, IEnumerable<LoanApplication> history, CreditScore credit, decimal limit)
        {
            if (application == null) throw new ArgumentNullException("application");
            var prior = history.Where(a => a.Id != application.Id &&
                ((!String.IsNullOrEmpty(application.ProfileId) && a.ProfileId == application.ProfileId) ||
                 (!String.IsNullOrEmpty(application.BorrowerAccountId) && a.BorrowerAccountId == application.BorrowerAccountId))).ToList();
            var score = credit.Points;
            var level = application.RequestedAmount <= limit ? 1 : 2;
            return new LoanAssessment
            {
                Score = score, Rating = score.HasValue ? "Internal estimate" : "Manual review",
                ExistingApplications = prior.Count(a => a.Status == "Approved" || a.Status == "Approved with Conditions" || a.Status == "Active" || a.Status == "Released" || a.Status == "Under Review" || a.Status == "Pending Level 2 Approval"),
                History = prior.Select(a => a.Reference + " — " + a.Status + " — " + a.RequestedAmount.ToString("C")).ToList(),
                ScoreFactors = credit.Factors(),
                ApprovalLevel = level, ApprovalLevelName = level == 1 ? "Loan Officer or Admin" : "Loan Officer recommendation, then Admin approval",
                Limitation = "Internal history only. Utilization uses remaining principal as a share of released principal. Missing data requires manual review. The score never grants approval."
            };
        }
    }

    public sealed class AmortizationRow
    {
        public int Installment { get; set; }
        public decimal Payment { get; set; }
        public decimal Principal { get; set; }
        public decimal Interest { get; set; }
        public decimal Balance { get; set; }
    }

    public sealed class LoanComputation
    {
        public decimal Principal { get; set; }
        public decimal AnnualRate { get; set; }
        public decimal ServiceCharge { get; set; }
        public decimal MonthlyPayment { get; set; }
        public decimal TotalInterest { get; set; }
        public decimal TotalPayable { get; set; }
        public IList<AmortizationRow> Schedule { get; set; }
    }

    public abstract class InterestCalculator
    {
        public static readonly string[] Methods = { "Diminishing", "Flat", "Add-on", "Compound" };
        public static InterestCalculator For(string method)
        {
            switch (method)
            {
                case "Diminishing": return new Declining();
                case "Flat": case "Add-on": return new Simple();
                case "Compound": return new Compounded();
                default: throw new ArgumentException("Unknown interest method.");
            }
        }

        protected static decimal Money(decimal n) => Math.Round(n, 2, MidpointRounding.AwayFromZero);
        protected static decimal Growth(decimal rate, int months)
        {
            decimal factor = 1;
            for (int i = 0; i < months; i++) factor *= 1 + rate;
            return factor;
        }

        public abstract IEnumerable<AmortizationRow> Generate(decimal principal, decimal rate, int months);

        private sealed class Declining : InterestCalculator
        {
            public override IEnumerable<AmortizationRow> Generate(decimal principal, decimal rate, int months)
            {
                var factor = Growth(rate, months);
                var payment = Money(rate == 0 ? principal / months : principal * rate * factor / (factor - 1));
                var balance = principal;
                for (int i = 1; i <= months; i++)
                {
                    var interest = Money(balance * rate);
                    var capital = i == months ? balance : Math.Min(balance, payment - interest);
                    balance -= capital;
                    yield return new AmortizationRow { Installment = i, Principal = capital,
                        Interest = interest, Payment = capital + interest, Balance = balance };
                }
            }
        }

        private class Simple : InterestCalculator
        {
            protected virtual decimal Interest(decimal principal, decimal rate, int months)
                => principal * rate * months;

            public override IEnumerable<AmortizationRow> Generate(decimal principal, decimal rate, int months)
            {
                var interest = Money(Interest(principal, rate, months));
                var capital = Money(principal / months);
                var charge = Money((principal + interest) / months) - capital;
                decimal balance = principal, remaining = interest;
                for (int i = 1; i <= months; i++)
                {
                    var part = i == months ? balance : Math.Min(capital, balance);
                    var fee = i == months ? remaining : Math.Min(charge, remaining);
                    balance -= part;
                    remaining -= fee;
                    yield return new AmortizationRow { Installment = i, Principal = part,
                        Interest = fee, Payment = part + fee, Balance = balance };
                }
            }
        }

        private sealed class Compounded : Simple
        {
            protected override decimal Interest(decimal principal, decimal rate, int months)
                => principal * (Growth(rate, months) - 1);
        }
    }

    public static class LoanComputationService
    {
        public static LoanComputation Calculate(decimal principal, decimal annualRatePercent, decimal serviceChargePercent,
            int months, string method = "Diminishing")
        {
            if (principal <= 0 || principal != Math.Round(principal, 2) || annualRatePercent < 0 ||
                annualRatePercent > 100 || serviceChargePercent < 0 || serviceChargePercent > 100 || months < 1 || months > 120)
                throw new ArgumentException("Check the principal (up to two decimals), rates and term.");
            var rows = InterestCalculator.For(method).Generate(principal, annualRatePercent / 1200m, months).ToList();
            var fee = Math.Round(principal * serviceChargePercent / 100m, 2, MidpointRounding.AwayFromZero);
            var interest = rows.Sum(row => row.Interest);
            if (principal + interest + fee >= 1000000000000m) throw new ArgumentException("Total exceeds the supported loan limit.");
            return new LoanComputation { Principal = principal, AnnualRate = annualRatePercent,
                ServiceCharge = fee, MonthlyPayment = rows[0].Payment, TotalInterest = interest,
                TotalPayable = principal + interest + fee, Schedule = rows };
        }
    }
}
