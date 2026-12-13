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
        IList<LoanDisbursement> GetDisbursements();
        void RecordDisbursement(LoanDisbursement disbursement, string previousStatus, string notes);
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
            var valid = new[] { "Under Review", "Pending Level 2 Approval", "Approved", "Approved with Conditions", "Rejected", "Cancelled" };
            if (!valid.Contains(status)) throw new ArgumentException("Choose a valid application status.");
            if ((status == "Rejected" || status == "Approved with Conditions") && String.IsNullOrWhiteSpace(notes))
                throw new ArgumentException(status == "Rejected" ? "A rejection reason is required." : "Approval conditions are required.");
            var all = repository.LoadAll(); var application = all.FirstOrDefault(a => a.Id == id);
            if (application == null) throw new InvalidOperationException("The selected application no longer exists.");
            if (application.Status == "Active" || application.Status == "Paid") throw new InvalidOperationException("A disbursed loan cannot be changed through application review.");
            var previous = application.Status;
            application.Status = status; application.ReviewNotes = (notes ?? String.Empty).Trim(); repository.SaveAll(all);
            repository.AddStatusHistory(application.Id, previous, status, application.ReviewNotes);
        }

        public void VerifyDocument(string applicationId, string documentName, bool verified, string notes)
        { repository.SetDocumentVerification(applicationId, documentName, verified ? "Verified" : "Needs Attention", notes); }
        public IDictionary<string, string> GetDocumentVerification(string applicationId) { return repository.GetDocumentVerification(applicationId); }
        public IList<string> GetStatusHistory(string applicationId) { return repository.GetStatusHistory(applicationId); }

        public IList<LoanDisbursement> GetDisbursements() { return repository.GetDisbursements(); }

        public LoanDisbursement PrepareDisbursement(string applicationId, string recordedBy, bool conditionsConfirmed)
        {
            if (products == null) throw new InvalidOperationException("Loan products are not configured.");
            var application = GetAll().FirstOrDefault(a => a.Id == applicationId);
            if (application == null) throw new InvalidOperationException("The selected loan application no longer exists.");
            if (application.Status != "Approved" && application.Status != "Approved with Conditions")
                throw new InvalidOperationException("Only fully approved applications can be prepared for release.");
            if (application.Status == "Approved with Conditions" && !conditionsConfirmed)
                throw new InvalidOperationException("Confirm that the approval conditions have been completed before release.");
            if (repository.GetDisbursements().Any(d => d.ApplicationId == application.Id))
                throw new InvalidOperationException("A disbursement has already been recorded for this application.");

            var verification = repository.GetDocumentVerification(application.Id);
            var unverified = (application.DocumentsProvided ?? new List<string>())
                .Where(name => !verification.ContainsKey(name) || verification[name] != "Verified").ToList();
            if (unverified.Count > 0)
                throw new InvalidOperationException("Verify all submitted documents before release: " + String.Join(", ", unverified));

            var product = products.GetProducts(false).FirstOrDefault(p => p.Name == application.LoanProduct);
            if (product == null) throw new InvalidOperationException("The loan product could not be found.");
            var computation = LoanComputationService.Calculate(application.RequestedAmount, product.AnnualInterestRate, product.ProcessingFee, application.TermMonths);
            return new LoanDisbursement
            {
                Id = Guid.NewGuid().ToString("N"),
                Reference = "DIS-" + DateTime.Now.ToString("yyyyMMdd") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant(),
                ApplicationId = application.Id, ApplicationReference = application.Reference,
                BorrowerName = application.BorrowerName, LoanProduct = application.LoanProduct, InterestType = product.InterestType,
                Principal = computation.Principal, AnnualInterestRate = computation.AnnualRate,
                ServiceCharge = computation.ServiceCharge, MonthlyInstallment = computation.MonthlyPayment,
                TotalPayable = computation.TotalPayable,
                TermMonths = application.TermMonths, DisbursedAt = DateTime.Now,
                RecordedBy = String.IsNullOrWhiteSpace(recordedBy) ? "Staff" : recordedBy.Trim()
            };
        }

        public void SaveDisbursement(LoanDisbursement disbursement)
        {
            if (disbursement == null) throw new ArgumentNullException("disbursement");
            var application = GetAll().FirstOrDefault(a => a.Id == disbursement.ApplicationId);
            if (application == null || (application.Status != "Approved" && application.Status != "Approved with Conditions"))
                throw new InvalidOperationException("The application must still be approved before it can be released.");
            repository.RecordDisbursement(disbursement, application.Status,
                "Disbursement " + disbursement.Reference + " recorded by " + disbursement.RecordedBy + ".");
        }
    }
}
