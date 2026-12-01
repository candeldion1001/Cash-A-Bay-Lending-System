using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace LendingSystem.Core
{
    public interface IUserRepository
    {
        IList<UserAccount> LoadAll();
        void SaveAll(IList<UserAccount> users);
    }

    public sealed class UserService
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;
        private readonly IUserRepository repository;

        public UserService(IUserRepository repository)
        {
            this.repository = repository ?? throw new ArgumentNullException("repository");
        }

        public IList<UserAccount> GetUsers()
        {
            return repository.LoadAll().OrderBy(u => u.Username, StringComparer.OrdinalIgnoreCase).ToList();
        }

        public bool HasUsers()
        {
            return repository.LoadAll().Count > 0;
        }

        public bool HasAdministrator()
        {
            return repository.LoadAll().Any(u => String.Equals(u.Role, "Admin", StringComparison.OrdinalIgnoreCase));
        }

        public UserAccount Authenticate(string username, string password)
        {
            if (String.IsNullOrWhiteSpace(username) || password == null) return null;
            var user = repository.LoadAll().FirstOrDefault(u => String.Equals(u.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));
            if (user == null || !user.IsActive || !VerifyPassword(password, user.PasswordSalt, user.PasswordHash)) return null;
            return user;
        }

        public UserAccount CreateFirstAdministrator(string username, string displayName, string password)
        {
            if (HasAdministrator()) throw new InvalidOperationException("Initial administrator setup has already been completed.");
            return CreateUser(username, displayName, "Admin", password, true);
        }

        public UserAccount RegisterBorrower(string username, string displayName, string password)
        {
            if (!HasAdministrator()) throw new InvalidOperationException("Borrower registration is unavailable until administrator setup is complete.");
            return CreateUser(username, displayName, "Borrower", password, false);
        }

        public UserAccount CreateStaffUser(string username, string displayName, string role, string password)
        {
            if (String.Equals(role, "Loan Officer", StringComparison.OrdinalIgnoreCase)) role = "Loan Officer";
            else if (String.Equals(role, "Cashier", StringComparison.OrdinalIgnoreCase)) role = "Cashier";
            else
                throw new ArgumentException("Staff accounts must use the Loan Officer or Cashier role.");
            return CreateUser(username, displayName, role, password, true);
        }

        private UserAccount CreateUser(string username, string displayName, string role, string password, bool isActive)
        {
            ValidateDetails(username, displayName, role);
            ValidatePassword(password);
            var users = repository.LoadAll();
            EnsureUniqueUsername(users, username, null);
            var salt = new byte[SaltSize];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
            var account = new UserAccount
            {
                Username = username.Trim(), DisplayName = displayName.Trim(), Role = role,
                IsActive = isActive, PasswordSalt = Convert.ToBase64String(salt),
                PasswordHash = HashPassword(password, salt)
            };
            users.Add(account);
            repository.SaveAll(users);
            return account;
        }

        public void SetUserActive(string id, bool isActive)
        {
            var users = repository.LoadAll();
            var account = users.FirstOrDefault(u => u.Id == id);
            if (account == null) throw new InvalidOperationException("The selected user no longer exists.");
            if (account.IsActive && !isActive && String.Equals(account.Role, "Admin", StringComparison.OrdinalIgnoreCase)
                && users.Count(u => u.IsActive && String.Equals(u.Role, "Admin", StringComparison.OrdinalIgnoreCase)) <= 1)
                throw new InvalidOperationException("At least one active administrator must remain.");
            account.IsActive = isActive;
            repository.SaveAll(users);
        }

        public void DeleteUser(string id)
        {
            var users = repository.LoadAll();
            var account = users.FirstOrDefault(u => u.Id == id);
            if (account == null) return;
            if (String.Equals(account.Role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                if (account.IsActive && users.Count(u => u.IsActive && String.Equals(u.Role, "Admin", StringComparison.OrdinalIgnoreCase)) <= 1)
                    throw new InvalidOperationException("At least one active administrator must remain.");
                if (users.Count(u => String.Equals(u.Role, "Admin", StringComparison.OrdinalIgnoreCase)) <= 1)
                    throw new InvalidOperationException("The last administrator cannot be deleted.");
            }
            users.Remove(account);
            repository.SaveAll(users);
        }

        private static void ValidateDetails(string username, string displayName, string role)
        {
            if (String.IsNullOrWhiteSpace(username) || username.Trim().Length < 3 || username.Trim().Length > 50)
                throw new ArgumentException("Username must be between 3 and 50 characters.");
            if (String.IsNullOrWhiteSpace(displayName) || displayName.Trim().Length > 100)
                throw new ArgumentException("Enter a display name of up to 100 characters.");
            var roles = new[] { "Admin", "Loan Officer", "Cashier", "Borrower" };
            if (!roles.Contains(role)) throw new ArgumentException("Choose a valid user role.");
        }

        private static void ValidatePassword(string password)
        {
            if (String.IsNullOrWhiteSpace(password) || password.Length < 10)
                throw new ArgumentException("Password must be at least 10 characters long.");
        }

        private static void EnsureUniqueUsername(IEnumerable<UserAccount> users, string username, string exceptId)
        {
            if (users.Any(u => u.Id != exceptId && String.Equals(u.Username, username.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("That username is already in use.");
        }

        private static string HashPassword(string password, byte[] salt)
        {
            using (var derive = new Rfc2898DeriveBytes(password, salt, Iterations))
                return Convert.ToBase64String(derive.GetBytes(HashSize));
        }

        private static bool VerifyPassword(string password, string saltText, string hashText)
        {
            try
            {
                var expected = Convert.FromBase64String(hashText);
                var actual = Convert.FromBase64String(HashPassword(password, Convert.FromBase64String(saltText)));
                if (actual.Length != expected.Length) return false;
                var difference = 0;
                for (var i = 0; i < actual.Length; i++) difference |= actual[i] ^ expected[i];
                return difference == 0;
            }
            catch (FormatException) { return false; }
        }
    }
}
