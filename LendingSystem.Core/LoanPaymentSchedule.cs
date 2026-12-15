using System;

namespace LendingSystem.Core
{
    [Serializable]
    public class LoanInstallment
    {
        public string Id { get; set; }
        public string LoanApplicationId { get; set; }
        public int InstallmentNumber { get; set; }
        public DateTime DueDate { get; set; }
        public decimal PrincipalDue { get; set; }
        public decimal InterestDue { get; set; }
        public decimal CarriedPenalty { get; set; }
        public decimal PenaltyDue { get; set; }
        public decimal ChargesDue { get; set; }
        public decimal PrincipalPaid { get; set; }
        public decimal InterestPaid { get; set; }
        public decimal PenaltyPaid { get; set; }
        public decimal ChargesPaid { get; set; }
        public string Status { get; set; }
        public System.Collections.Generic.List<PaymentPortion> Portions { get; } = new System.Collections.Generic.List<PaymentPortion>();
        public int DaysPastDue { get; set; }

        public decimal TotalDue { get { return PrincipalDue + InterestDue + PenaltyDue + ChargesDue; } }
        public decimal TotalPaid { get { return PrincipalPaid + InterestPaid + PenaltyPaid + ChargesPaid; } }
        public decimal Balance { get { return Math.Max(0m, TotalDue - TotalPaid); } }
    }

    public class PaymentPortion
    {
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
    }

    public static class PenaltyCalculator
    {
        public static decimal Calculate(LoanInstallment item, decimal unpaid, DateTime graceEnd, decimal rate, bool daily)
        {
            // Count each paid portion only for the days it was still outstanding.
            decimal basis = unpaid;
            if (daily)
            {
                basis *= item.DaysPastDue;
                foreach (var part in item.Portions)
                    basis += part.Amount * Math.Max(0, Math.Min(item.DaysPastDue, (part.Date.Date - graceEnd).Days));
            }
            return Math.Round(basis * rate / 100m, 2, MidpointRounding.AwayFromZero);
        }
    }

    [Serializable]
    public class PaymentAllocation
    {
        public string InstallmentId { get; set; }
        public decimal Interest { get; set; }
        public decimal Principal { get; set; }
        public decimal Penalty { get; set; }
        public decimal Charges { get; set; }
        public decimal Total { get { return Interest + Principal + Penalty + Charges; } }
    }
}
