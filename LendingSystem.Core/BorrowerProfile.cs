using System;
using System.Linq;

namespace LendingSystem.Core
{
    [Serializable]
    public class BorrowerProfile
    {
        public string Id { get; set; }
        public string AccountId { get; set; }
        public string AccountUsername { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string IdentificationType { get; set; }
        public string IdentificationNumber { get; set; }
        public bool IsArchived { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ArchivedAt { get; set; }

        public static string FormatFullName(string firstName, string middleName, string lastName)
        {
            return String.Join(" ", new[] { firstName, middleName, lastName }
                .Where(part => !String.IsNullOrWhiteSpace(part)).Select(part => part.Trim()));
        }

        public BorrowerProfile()
        {
            Id = Guid.NewGuid().ToString("N");
            CreatedAt = DateTime.UtcNow;
        }
    }
}
