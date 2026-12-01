using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LendingSystem.Core;
using LendingSystem.Data;

namespace LendingSystem.UI
{
    public partial class MainForm : Form
    {
        private readonly UserService users;
        private readonly BorrowerService borrowers;
        private readonly UserAccount currentUser;

        public MainForm() : this(new UserService(new DesignUserRepository()), new UserAccount
        {
            Username = "admin", DisplayName = "Administrator", Role = "Admin", IsActive = true
        }) { }

        internal MainForm(UserService users, UserAccount currentUser)
            : this(users, new BorrowerService(new BorrowerXmlRepository()), currentUser) { }

        internal MainForm(UserService users, BorrowerService borrowers, UserAccount currentUser)
        {
            this.users = users ?? throw new ArgumentNullException("users");
            this.borrowers = borrowers ?? throw new ArgumentNullException("borrowers");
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
            var isAdministrator = String.Equals(currentUser.Role, "Admin", StringComparison.OrdinalIgnoreCase);
            var isLoanOfficer = String.Equals(currentUser.Role, "Loan Officer", StringComparison.OrdinalIgnoreCase);
            manageUsersButton.Visible = isAdministrator;
            manageBorrowersButton.Visible = isAdministrator || isLoanOfficer;
            roleDescriptionLabel.Text = isAdministrator
                ? "Manage borrower records, registrations, and account access."
                : isLoanOfficer
                    ? "Search and update borrower records for loan processing."
                    : "Your account is active. Lending workflow modules can be added here next.";
        }

        private void ManageUsersButton_Click(object sender, EventArgs e)
        {
            using (var form = new UserManagementForm(users)) form.ShowDialog(this);
        }

        private void ManageBorrowersButton_Click(object sender, EventArgs e)
        {
            using (var form = new CustomerManagementForm(borrowers, users)) form.ShowDialog(this);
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
