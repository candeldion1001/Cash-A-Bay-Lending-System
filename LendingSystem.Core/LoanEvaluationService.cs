using System;
using System.Collections.Generic;
using System.Linq;

namespace LendingSystem.Core
{
    public sealed class LoanAssessment
    {
        public int Score { get; set; }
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
        public LoanAssessment Assess(LoanApplication application, IEnumerable<LoanApplication> history)
        {
            if (application == null) throw new ArgumentNullException("application");
            var prior = String.IsNullOrWhiteSpace(application.BorrowerAccountId)
                ? new List<LoanApplication>()
                : (history ?? Enumerable.Empty<LoanApplication>()).Where(a => String.Equals(a.BorrowerAccountId, application.BorrowerAccountId, StringComparison.Ordinal) && a.Id != application.Id).ToList();
            var rejected = prior.Count(a => a.Status == "Rejected");
            var cancelled = prior.Count(a => a.Status == "Cancelled");
            var score = 650 - rejected * 25 - cancelled * 5;
            score = Math.Max(300, Math.Min(850, score));
            var level = application.RequestedAmount <= 50000m ? 1 : 2;
            return new LoanAssessment
            {
                Score = score, Rating = score >= 720 ? "Lower risk" : score >= 620 ? "Moderate risk" : "Higher risk",
                ExistingApplications = prior.Count(a => a.Status == "Approved" || a.Status == "Approved with Conditions" || a.Status == "Active" || a.Status == "Released" || a.Status == "Under Review" || a.Status == "Pending Level 2 Approval"),
                History = prior.Select(a => a.Reference + " — " + a.Status + " — " + a.RequestedAmount.ToString("C")).ToList(),
                ScoreFactors = new List<string> { "Starting prototype score: 650", "Previous rejected applications: " + rejected + " (−" + (rejected * 25) + ")", "Previous cancelled applications: " + cancelled + " (−" + (cancelled * 5) + ")", "Final bounded score: " + score + " / 850" },
                ApprovalLevel = level, ApprovalLevelName = level == 1 ? "Loan Officer or Admin" : "Loan Officer recommendation, then Admin approval",
                Limitation = "Preliminary score from this system's application outcomes only. No bureau, income, or repayment data is currently stored; do not use as a final credit decision."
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

    public static class LoanComputationService
    {
        public static LoanComputation Calculate(decimal principal, decimal annualRatePercent, decimal serviceChargePercent, int months)
        {
            if (principal <= 0 || annualRatePercent < 0 || serviceChargePercent < 0 || months < 1 || months > 120) throw new ArgumentException("Enter a positive principal and term, and non-negative rates.");
            var monthlyRate = annualRatePercent / 1200m;
            var payment = monthlyRate == 0 ? principal / months : principal * monthlyRate / (1m - (decimal)Math.Pow((double)(1m + monthlyRate), -months));
            payment = Decimal.Round(payment, 2, MidpointRounding.AwayFromZero);
            var balance = principal; var rows = new List<AmortizationRow>(); decimal interestTotal = 0m;
            for (var i = 1; i <= months; i++)
            {
                var interest = Decimal.Round(balance * monthlyRate, 2, MidpointRounding.AwayFromZero);
                var installment = i == months ? balance + interest : payment;
                var principalPaid = installment - interest; balance = Math.Max(0m, balance - principalPaid); interestTotal += interest;
                rows.Add(new AmortizationRow { Installment = i, Payment = installment, Interest = interest, Principal = principalPaid, Balance = balance });
            }
            var fee = Decimal.Round(principal * serviceChargePercent / 100m, 2, MidpointRounding.AwayFromZero);
            return new LoanComputation { Principal = principal, AnnualRate = annualRatePercent, ServiceCharge = fee, MonthlyPayment = payment, TotalInterest = interestTotal, TotalPayable = principal + interestTotal + fee, Schedule = rows };
        }
    }
}
