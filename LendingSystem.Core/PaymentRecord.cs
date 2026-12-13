using System;

namespace LendingSystem.Core
{
    [Serializable]
    public class PaymentRecord
    {
        public string Id { get; set; }
        public string Reference { get; set; }
        public string LoanApplicationId { get; set; }
        public string LoanReference { get; set; }
        public string BorrowerName { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; }
        public string PaymentType { get; set; }
        public decimal InterestAllocated { get; set; }
        public decimal PrincipalAllocated { get; set; }
        public decimal PenaltyAllocated { get; set; }
        public decimal ChargesAllocated { get; set; }
        public decimal BalanceAfter { get; set; }
        public DateTime PaidAt { get; set; }
        public string RecordedBy { get; set; }
    }
}
