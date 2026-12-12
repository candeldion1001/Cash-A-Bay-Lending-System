using System;
using System.Collections.Generic;
using System.Linq;

namespace LendingSystem.Core
{
    public interface ILoanApplicationRepository
    {
        IList<LoanApplication> LoadAll();
        void SaveAll(IList<LoanApplication> applications);
        void SetDocumentVerification(string applicationId, string documentName, string status, string notes);
        IDictionary<string, string> GetDocumentVerification(string applicationId);
        IList<string> GetStatusHistory(string applicationId);
        void AddStatusHistory(string applicationId, string previousStatus, string newStatus, string notes);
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
            repository.AddStatusHistory(application.Id, null, "Pending", "Application submitted.");
            return application;
        }

        public void UpdateStatus(string id, string status, string notes)
        {
            var valid = new[] { "Under Review", "Pending Level 2 Approval", "Approved", "Approved with Conditions", "Rejected", "Cancelled", "Released" };
            if (!valid.Contains(status)) throw new ArgumentException("Choose a valid application status.");
            if ((status == "Rejected" || status == "Approved with Conditions") && String.IsNullOrWhiteSpace(notes))
                throw new ArgumentException(status == "Rejected" ? "A rejection reason is required." : "Approval conditions are required.");
            var all = repository.LoadAll(); var application = all.FirstOrDefault(a => a.Id == id);
            if (application == null) throw new InvalidOperationException("The selected application no longer exists.");
            var previous = application.Status;
            application.Status = status; application.ReviewNotes = (notes ?? String.Empty).Trim(); repository.SaveAll(all);
            repository.AddStatusHistory(application.Id, previous, status, application.ReviewNotes);
        }

        public void VerifyDocument(string applicationId, string documentName, bool verified, string notes)
        { repository.SetDocumentVerification(applicationId, documentName, verified ? "Verified" : "Needs Attention", notes); }
        public IDictionary<string, string> GetDocumentVerification(string applicationId) { return repository.GetDocumentVerification(applicationId); }
        public IList<string> GetStatusHistory(string applicationId) { return repository.GetStatusHistory(applicationId); }
    }
}
