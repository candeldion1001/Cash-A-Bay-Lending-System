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
        public DateTime PaidAt { get; set; }
        public string RecordedBy { get; set; }
    }
}
