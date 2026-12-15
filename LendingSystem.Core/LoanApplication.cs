using System;
using System.Collections.Generic;

namespace LendingSystem.Core
{
    [Serializable]
    public class LoanApplication
    {
        public string Id { get; set; }
        public string Reference { get; set; }
        public string OfficerId { get; set; }
        public string ProfileId { get; set; }
        public string BorrowerAccountId { get; set; }
        public string BorrowerName { get; set; }
        public string LoanProductId { get; set; }
        public string LoanProduct { get; set; }
        public decimal RequestedAmount { get; set; }
        public string Purpose { get; set; }
        public int TermMonths { get; set; }
        public DateTime DesiredReleaseDate { get; set; }
        public string CoMaker { get; set; }
        public string CollateralNotes { get; set; }
        public string Status { get; set; }
        public DateTime SubmittedAt { get; set; }
        public string ReviewNotes { get; set; }
        public List<string> DocumentsProvided { get; set; }

        public LoanApplication()
        {
            Id = Guid.NewGuid().ToString("N");
            Status = "Pending";
            SubmittedAt = DateTime.Now;
            DocumentsProvided = new List<string>();
        }
    }

    [Serializable]
    public class LoanDisbursement
    {
        public string Id { get; set; }
        public string Reference { get; set; }
        public string ApplicationId { get; set; }
        public string ApplicationReference { get; set; }
        public string BorrowerName { get; set; }
        public string LoanProduct { get; set; }
        public string CalculationMethod { get; set; } = "Diminishing";
        public string InterestType { get; set; }
        public decimal? DailyPenaltyRate { get; set; }
        public int GraceDays { get; set; }
        public decimal Principal { get; set; }
        public decimal AnnualInterestRate { get; set; }
        public decimal ServiceCharge { get; set; }
        public decimal MonthlyInstallment { get; set; }
        public decimal TotalPayable { get; set; }
        public int TermMonths { get; set; }
        public DateTime DisbursedAt { get; set; }
        public string RecordedBy { get; set; }
    }
}
