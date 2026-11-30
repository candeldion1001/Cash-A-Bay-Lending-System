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
        }

        private UserAccount SelectedUser()
        {
            return grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as UserAccount;
        }

        private void SearchBox_TextChanged(object sender, EventArgs e) { LoadUsers(); }
        private void Toolbar_Resize(object sender, EventArgs e)
        {
            addUserButton.Left = toolbarPanel.ClientSize.Width - 144;
            editUserButton.Left = toolbarPanel.ClientSize.Width - 238;
            deleteUserButton.Left = toolbarPanel.ClientSize.Width - 332;
        }

        private void AddUserButton_Click(object sender, EventArgs e)
        {
            using (var editor = new UserEditorForm(null, false))
            {
                if (editor.ShowDialog(this) != DialogResult.OK) return;
                try { users.CreateUser(editor.Username, editor.DisplayName, editor.Role, editor.Password); LoadUsers(); }
                catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not add user", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }

        private void EditUserButton_Click(object sender, EventArgs e)
        {
            var selected = SelectedUser();
            if (selected == null) { MessageBox.Show(this, "Select a user first.", "User management", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            using (var editor = new UserEditorForm(selected, false))
            {
                if (editor.ShowDialog(this) != DialogResult.OK) return;
                try { users.UpdateUser(selected.Id, editor.Username, editor.DisplayName, editor.Role, editor.IsActive, editor.Password); LoadUsers(); }
                catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not update user", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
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
                    new UserAccount { Username = "maria.santos", DisplayName = "Maria Santos", Role = "Loan Officer", IsActive = true }
                };
            }

            public void SaveAll(IList<UserAccount> accounts) { }
        }
    }
}
