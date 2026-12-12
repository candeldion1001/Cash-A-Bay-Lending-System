using System;
using System.Collections.Generic;
using System.Linq;

namespace LendingSystem.Core
{
    public interface ILoanApplicationRepository
    {
        IList<LoanApplication> LoadAll();
        void SaveAll(IList<LoanApplication> applications);
    }

    public sealed class LoanApplicationService
    {
        private readonly ILoanApplicationRepository repository;
        private readonly LoanProductService products;
        public LoanApplicationService(ILoanApplicationRepository repository, LoanProductService products = null)
        { this.repository = repository ?? throw new ArgumentNullException("repository"); this.products = products; }

        public IList<LoanApplication> GetAll()
        { return repository.LoadAll().OrderByDescending(a => a.SubmittedAt).ToList(); }

        public IList<LoanApplication> GetForBorrower(string accountId)
        { return GetAll().Where(a => a.BorrowerAccountId == accountId).ToList(); }

        public LoanApplication Submit(LoanApplication application)
        {
            if (application == null) throw new ArgumentNullException("application");
            if (String.IsNullOrWhiteSpace(application.BorrowerName)) throw new ArgumentException("A borrower name is required.");
            if (String.IsNullOrWhiteSpace(application.LoanProduct)) throw new ArgumentException("Choose a loan product.");
            if (application.RequestedAmount <= 0m || application.RequestedAmount > 1000000m) throw new ArgumentException("Enter an amount greater than zero and no more than ₱1,000,000.");
            if (String.IsNullOrWhiteSpace(application.Purpose) || application.Purpose.Trim().Length < 5) throw new ArgumentException("Enter a loan purpose of at least five characters.");
            if (products == null && application.TermMonths != 6 && application.TermMonths != 12
                && application.TermMonths != 18 && application.TermMonths != 24)
                throw new ArgumentException("Choose a valid repayment term.");
            if (application.DesiredReleaseDate.Date < DateTime.Today) throw new ArgumentException("Desired release date cannot be in the past.");
            if (products != null)
            {
                products.ValidateApplication(application.LoanProduct, application.RequestedAmount, application.TermMonths);
                var allowedDocuments = products.GetProducts(true)
                    .First(product => product.Name == application.LoanProduct).RequiredDocuments;
                if ((application.DocumentsProvided ?? new List<string>())
                    .Except(allowedDocuments, StringComparer.OrdinalIgnoreCase).Any())
                    throw new ArgumentException("Choose documents from the selected loan product's required-document list.");
            }
            var list = repository.LoadAll();
            application.Id = String.IsNullOrWhiteSpace(application.Id) ? Guid.NewGuid().ToString("N") : application.Id;
            application.Reference = "APP-" + DateTime.Now.ToString("yyyyMMdd") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
            application.BorrowerName = application.BorrowerName.Trim(); application.Purpose = application.Purpose.Trim();
            application.CoMaker = (application.CoMaker ?? String.Empty).Trim(); application.CollateralNotes = (application.CollateralNotes ?? String.Empty).Trim();
            application.Status = "Pending"; application.SubmittedAt = DateTime.Now; list.Add(application); repository.SaveAll(list);
            return application;
        }

        public void UpdateStatus(string id, string status, string notes)
        {
            var valid = new[] { "Under Review", "Approved", "Rejected", "Cancelled" };
            if (!valid.Contains(status)) throw new ArgumentException("Choose a valid application status.");
            var all = repository.LoadAll(); var application = all.FirstOrDefault(a => a.Id == id);
            if (application == null) throw new InvalidOperationException("The selected application no longer exists.");
            application.Status = status; application.ReviewNotes = (notes ?? String.Empty).Trim(); repository.SaveAll(all);
        }
    }
}
