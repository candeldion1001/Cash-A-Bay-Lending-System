using System;
using System.Collections.Generic;

namespace LendingSystem.Core
{
    [Serializable]
    public class LoanProduct
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string CalculationMethod { get; set; } = "Diminishing";
        public string InterestType { get; set; }
        public decimal AnnualInterestRate { get; set; }
        public decimal ProcessingFee { get; set; }
        public decimal MinimumAmount { get; set; }
        public decimal MaximumAmount { get; set; }
        public List<int> TermsMonths { get; set; }
        public List<string> RequiredDocuments { get; set; }
        public bool CollateralRequired { get; set; }
        public int GracePeriodDays { get; set; }
        public decimal LatePenaltyRate { get; set; }
        public bool IsActive { get; set; }
        public LoanProduct() { Id=Guid.NewGuid().ToString("N");InterestType="Fixed";TermsMonths=new List<int>();RequiredDocuments=new List<string>();IsActive=true; }
    }
}
