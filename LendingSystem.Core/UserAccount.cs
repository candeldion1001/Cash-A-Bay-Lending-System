using System;

namespace LendingSystem.Core
{
    [Serializable]
    public class UserAccount
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string DisplayName { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public string PasswordSalt { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; }

        public UserAccount()
        {
            Id = Guid.NewGuid().ToString("N");
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
