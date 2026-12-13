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
        public decimal PenaltyDue { get; set; }
        public decimal ChargesDue { get; set; }
        public decimal PrincipalPaid { get; set; }
        public decimal InterestPaid { get; set; }
        public decimal PenaltyPaid { get; set; }
        public decimal ChargesPaid { get; set; }
        public string Status { get; set; }
        public int DaysPastDue { get; set; }

        public decimal TotalDue { get { return PrincipalDue + InterestDue + PenaltyDue + ChargesDue; } }
        public decimal TotalPaid { get { return PrincipalPaid + InterestPaid + PenaltyPaid + ChargesPaid; } }
        public decimal Balance { get { return Math.Max(0m, TotalDue - TotalPaid); } }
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
