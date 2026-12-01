using System;
using System.Collections.Generic;
using System.Linq;

namespace LendingSystem.Core
{
    public interface IBorrowerRepository
    {
        IList<BorrowerProfile> LoadAll();
        void SaveAll(IList<BorrowerProfile> borrowers);
    }

    public sealed class BorrowerService
    {
        private readonly IBorrowerRepository repository;

        public BorrowerService(IBorrowerRepository repository)
        {
            this.repository = repository ?? throw new ArgumentNullException("repository");
        }

        public IList<BorrowerProfile> GetBorrowers(bool includeArchived)
        {
            var borrowers = repository.LoadAll();
            return borrowers.Where(b => includeArchived || !b.IsArchived)
                .OrderBy(b => b.FullName, StringComparer.OrdinalIgnoreCase).ToList();
        }

        public void SyncRegisteredBorrowers(IEnumerable<UserAccount> accounts)
        {
            var profiles = repository.LoadAll();
            var changed = false;
            foreach (var account in accounts.Where(a => String.Equals(a.Role, "Borrower", StringComparison.OrdinalIgnoreCase)))
            {
                var profile = profiles.FirstOrDefault(p => p.AccountId == account.Id);
                if (profile == null)
                {
                    profiles.Add(new BorrowerProfile
                    {
                        AccountId = account.Id,
                        AccountUsername = account.Username,
                        FullName = account.DisplayName
                    });
                    changed = true;
                }
                else if (profile.AccountUsername != account.Username || String.IsNullOrWhiteSpace(profile.FullName))
                {
                    profile.AccountUsername = account.Username;
                    if (String.IsNullOrWhiteSpace(profile.FullName)) profile.FullName = account.DisplayName;
                    changed = true;
                }
            }
            if (changed) repository.SaveAll(profiles);
        }

        public void Save(BorrowerProfile profile)
        {
            if (profile == null) throw new ArgumentNullException("profile");
            if (String.IsNullOrWhiteSpace(profile.FullName) || profile.FullName.Trim().Length > 100)
                throw new ArgumentException("Enter a borrower name of up to 100 characters.");
            if (String.IsNullOrWhiteSpace(profile.IdentificationType))
                throw new ArgumentException("Choose an identification type.");
            if (String.IsNullOrWhiteSpace(profile.IdentificationNumber) || profile.IdentificationNumber.Trim().Length > 50)
                throw new ArgumentException("Enter an identification number of up to 50 characters.");
            if (!String.IsNullOrWhiteSpace(profile.Email) && !profile.Email.Contains("@"))
                throw new ArgumentException("Enter a valid email address.");

            var borrowers = repository.LoadAll();
            if (borrowers.Any(b => b.Id != profile.Id && String.Equals(b.IdentificationType, profile.IdentificationType, StringComparison.OrdinalIgnoreCase)
                && String.Equals(b.IdentificationNumber, profile.IdentificationNumber.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("That identification number is already assigned to another borrower.");

            profile.FullName = profile.FullName.Trim();
            profile.Phone = (profile.Phone ?? String.Empty).Trim();
            profile.Email = (profile.Email ?? String.Empty).Trim();
            profile.Address = (profile.Address ?? String.Empty).Trim();
            profile.IdentificationType = profile.IdentificationType.Trim();
            profile.IdentificationNumber = profile.IdentificationNumber.Trim();

            var index = borrowers.ToList().FindIndex(b => b.Id == profile.Id);
            if (index < 0) borrowers.Add(profile);
            else borrowers[index] = profile;
            repository.SaveAll(borrowers);
        }

        public void SetArchived(string id, bool archived)
        {
            var borrowers = repository.LoadAll();
            var profile = borrowers.FirstOrDefault(b => b.Id == id);
            if (profile == null) throw new InvalidOperationException("The selected borrower no longer exists.");
            profile.IsArchived = archived;
            profile.ArchivedAt = archived ? (DateTime?)DateTime.UtcNow : null;
            repository.SaveAll(borrowers);
        }
    }
}
