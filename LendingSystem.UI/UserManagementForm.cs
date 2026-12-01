using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class UserManagementForm : Form
    {
        private readonly UserService users;

        public UserManagementForm() : this(new UserService(new DesignUserRepository())) { }

        internal UserManagementForm(UserService users)
        {
            this.users = users ?? throw new ArgumentNullException("users");
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            if (grid == null || users == null) return;
            var query = searchBox == null ? String.Empty : searchBox.Text.Trim();
            var result = users.GetUsers().Where(u => String.IsNullOrEmpty(query)
                || u.Username.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                || u.DisplayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                || u.Role.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            grid.DataSource = result;
            UpdateStatusButton();
        }

        private UserAccount SelectedUser()
        {
            return grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as UserAccount;
        }

        private void SearchBox_TextChanged(object sender, EventArgs e) { LoadUsers(); }

        private void AddStaffButton_Click(object sender, EventArgs e)
        {
            using (var editor = new UserEditorForm(null, false))
            {
                if (editor.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    users.CreateStaffUser(editor.Username, editor.DisplayName, editor.Role, editor.Password);
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Could not create staff account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void Grid_SelectionChanged(object sender, EventArgs e) { UpdateStatusButton(); }

        private void UpdateStatusButton()
        {
            var selected = SelectedUser();
            statusUserButton.Enabled = selected != null;
            statusUserButton.Text = selected != null && selected.IsActive ? "Deactivate" : "Activate";
        }

        private void Toolbar_Resize(object sender, EventArgs e)
        {
            deleteUserButton.Left = toolbarPanel.ClientSize.Width - 110;
            statusUserButton.Left = toolbarPanel.ClientSize.Width - 236;
            addStaffButton.Left = toolbarPanel.ClientSize.Width - 360;
        }

        private void StatusUserButton_Click(object sender, EventArgs e)
        {
            var selected = SelectedUser();
            if (selected == null) { MessageBox.Show(this, "Select a user first.", "User management", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var newStatus = !selected.IsActive;
            var action = newStatus ? "activate" : "deactivate";
            if (MessageBox.Show(this, "Do you want to " + action + " the account for " + selected.DisplayName + "?",
                "Confirm status change", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { users.SetUserActive(selected.Id, newStatus); LoadUsers(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not change user status", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void DeleteUserButton_Click(object sender, EventArgs e)
        {
            var selected = SelectedUser();
            if (selected == null) { MessageBox.Show(this, "Select a user first.", "User management", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show(this, "Delete the account for " + selected.DisplayName + "?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { users.DeleteUser(selected.Id); LoadUsers(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not delete user", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private sealed class DesignUserRepository : IUserRepository
        {
            public IList<UserAccount> LoadAll()
            {
                return new List<UserAccount>
                {
                    new UserAccount { Username = "admin", DisplayName = "Administrator", Role = "Admin", IsActive = true },
                    new UserAccount { Username = "borrower01", DisplayName = "Jamie Rivera", Role = "Borrower", IsActive = false }
                };
            }

            public void SaveAll(IList<UserAccount> accounts) { }
        }
    }
}
