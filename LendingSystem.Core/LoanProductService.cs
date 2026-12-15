using System;
using System.Collections.Generic;
using System.Linq;

namespace LendingSystem.Core
{
    public interface ILoanProductRepository { IList<LoanProduct> LoadAll(); void SaveAll(IList<LoanProduct> products); }
    public sealed class LoanProductService
    {
        private readonly ILoanProductRepository repository;
        public LoanProductService(ILoanProductRepository repository){this.repository=repository??throw new ArgumentNullException("repository");}
        public IList<LoanProduct> GetProducts(bool activeOnly=false)
        {
            var all=repository.LoadAll();if(all.Count==0){all=CreateDefaults();repository.SaveAll(all);}
            return all.Where(p=>!activeOnly||p.IsActive).OrderBy(p=>p.Name).ToList();
        }
        public void Save(LoanProduct product)
        {
            if(product==null)throw new ArgumentNullException("product");product.Name=(product.Name??"").Trim();
            if(product.Name.Length<3||product.Name.Length>80)throw new ArgumentException("Enter a product name between 3 and 80 characters.");
            InterestCalculator.For(product.CalculationMethod);
            if(product.AnnualInterestRate<0||product.AnnualInterestRate>100)throw new ArgumentException("Annual interest rate must be between 0 and 100%.");
            if(product.ProcessingFee<0||product.ProcessingFee>100)throw new ArgumentException("Processing fee must be between 0 and 100%.");
            if(product.MinimumAmount<=0||product.MaximumAmount<product.MinimumAmount)throw new ArgumentException("Enter valid minimum and maximum loan amounts.");
            if(product.TermsMonths==null||product.TermsMonths.Count==0||product.TermsMonths.Any(t=>t<1||t>120))throw new ArgumentException("Select at least one valid repayment term.");
            if(product.GracePeriodDays<0||product.GracePeriodDays>365)throw new ArgumentException("Grace period must be from 0 to 365 days.");
            if(product.LatePenaltyRate<0||product.LatePenaltyRate>100)throw new ArgumentException("Late penalty rate must be from 0 to 100%.");
            var all=repository.LoadAll();if(all.Any(p=>p.Id!=product.Id&&String.Equals(p.Name,product.Name,StringComparison.OrdinalIgnoreCase)))throw new ArgumentException("A loan product with that name already exists.");
            var index=all.ToList().FindIndex(p=>p.Id==product.Id);if(index<0)all.Add(product);else all[index]=product;repository.SaveAll(all);
        }
        public LoanProduct ValidateApplication(string productId,decimal amount,int term)
        {
            var p=GetProducts(true).FirstOrDefault(x=>x.Id==productId);if(p==null)throw new ArgumentException("That loan product is not active.");
            if(amount<p.MinimumAmount||amount>p.MaximumAmount)throw new ArgumentException("Requested amount must be between ₱"+p.MinimumAmount.ToString("N2")+" and ₱"+p.MaximumAmount.ToString("N2")+" for this product.");
            if(!p.TermsMonths.Contains(term))throw new ArgumentException("The selected repayment term is not available for this product.");
            return p;
        }
        private static List<LoanProduct> CreateDefaults()
        {
            return new List<LoanProduct>{
                new LoanProduct{Name="Personal Loan",InterestType="Fixed",AnnualInterestRate=12m,ProcessingFee=2m,MinimumAmount=5000m,MaximumAmount=100000m,TermsMonths=new List<int>{6,12,18,24},RequiredDocuments=new List<string>{"Government ID","Proof of income","Proof of address"},GracePeriodDays=3,LatePenaltyRate=2m},
                new LoanProduct{Name="Emergency Loan",InterestType="Fixed",AnnualInterestRate=10m,ProcessingFee=1m,MinimumAmount=2000m,MaximumAmount=30000m,TermsMonths=new List<int>{6,12},RequiredDocuments=new List<string>{"Government ID","Proof of income"},GracePeriodDays=2,LatePenaltyRate=2m},
                new LoanProduct{Name="Salary Loan",InterestType="Fixed",AnnualInterestRate=9m,ProcessingFee=1m,MinimumAmount=10000m,MaximumAmount=250000m,TermsMonths=new List<int>{6,12,18,24},RequiredDocuments=new List<string>{"Government ID","Certificate of employment","Recent payslips"},CollateralRequired=false,GracePeriodDays=3,LatePenaltyRate=2m}
            };
        }
    }
}
