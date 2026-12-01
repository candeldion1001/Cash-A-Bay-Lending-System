using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class MainForm : Form
    {
        private readonly UserService users;
        private readonly UserAccount currentUser;

        public MainForm() : this(new UserService(new DesignUserRepository()), new UserAccount
        {
            Username = "admin", DisplayName = "Administrator", Role = "Admin", IsActive = true
        }) { }

        internal MainForm(UserService users, UserAccount currentUser)
        {
            this.users = users ?? throw new ArgumentNullException("users");
            this.currentUser = currentUser ?? throw new ArgumentNullException("currentUser");
            InitializeComponent();
            ConfigureForCurrentUser();
        }

        private void ConfigureForCurrentUser()
        {
            Text = "Cash-A-Bay | Workspace";
            userLabel.Text = currentUser.DisplayName + Environment.NewLine + currentUser.Role;
            greetingLabel.Text = "Good day, " + currentUser.DisplayName;
            roleTitleLabel.Text = currentUser.Role + " access";
            manageUsersButton.Visible = String.Equals(currentUser.Role, "Admin", StringComparison.OrdinalIgnoreCase);
            roleDescriptionLabel.Text = manageUsersButton.Visible
                ? "Review borrower registrations and manage account access."
                : "Your account is active. Lending workflow modules can be added here next.";
        }

        private void ManageUsersButton_Click(object sender, EventArgs e)
        {
            using (var form = new UserManagementForm(users)) form.ShowDialog(this);
        }

        private void SignOutButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private sealed class DesignUserRepository : IUserRepository
        {
            public IList<UserAccount> LoadAll() { return new List<UserAccount>(); }
            public void SaveAll(IList<UserAccount> accounts) { }
        }
    }
}
