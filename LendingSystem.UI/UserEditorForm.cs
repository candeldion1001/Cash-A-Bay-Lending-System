using System;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class UserEditorForm : Form
    {
        private readonly bool initialAdmin;
        private readonly bool requirePassword;

        internal string Username { get { return usernameBox.Text.Trim(); } }
        internal string DisplayName { get { return nameBox.Text.Trim(); } }
        internal string Role { get { return roleBox.SelectedItem == null ? "" : roleBox.SelectedItem.ToString(); } }
        internal string Password { get { return passwordBox.Text; } }
        internal bool IsActive { get { return activeBox.Checked; } }

        public UserEditorForm() : this(new UserAccount
        {
            Username = "maria.santos", DisplayName = "Maria Santos", Role = "Loan Officer", IsActive = true
        }, false) { }

        internal UserEditorForm(UserAccount account, bool initialAdmin)
        {
            this.initialAdmin = initialAdmin;
            this.requirePassword = initialAdmin || account == null;
            InitializeComponent();
            ConfigureEditor(account);
        }

        private void ConfigureEditor(UserAccount account)
        {
            Text = initialAdmin ? "Create administrator" : account == null ? "Add user" : "Edit user";
            headingLabel.Text = initialAdmin ? "Administrator account" : account == null ? "New staff account" : "Update account";
            saveButton.Text = initialAdmin ? "Create admin" : account == null ? "Create staff" : "Save changes";
            if (account == null && !initialAdmin)
            {
                roleBox.Items.Clear();
                roleBox.Items.AddRange(new object[] { "Loan Officer", "Cashier" });
                roleBox.SelectedIndex = 0;
            }
            else roleBox.SelectedItem = initialAdmin ? "Admin" : account.Role;
            roleBox.Enabled = !initialAdmin && account == null;
            activeBox.Visible = !initialAdmin;
            activeBox.Checked = account == null || account.IsActive;
            passwordCaptionLabel.Text = initialAdmin || account == null
                ? "PASSWORD (MIN. 10 CHARACTERS)"
                : "NEW PASSWORD (LEAVE BLANK TO KEEP CURRENT)";
            if (account != null)
            {
                usernameBox.Text = account.Username;
                nameBox.Text = account.DisplayName;
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(Username) || String.IsNullOrWhiteSpace(DisplayName))
            { MessageBox.Show(this, "Enter both a username and display name.", "Required information", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (requirePassword && String.IsNullOrWhiteSpace(Password))
            { MessageBox.Show(this, "Enter a password.", "Password required", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (!String.IsNullOrEmpty(Password) && Password != confirmBox.Text)
            { MessageBox.Show(this, "The passwords do not match.", "Check password", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!String.IsNullOrEmpty(Password) && Password.Length < 10)
            { MessageBox.Show(this, "Use a password with at least 10 characters.", "Password too short", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            var showPassword = showPasswordCheckBox.Checked;
            passwordBox.UseSystemPasswordChar = !showPassword;
            confirmBox.UseSystemPasswordChar = !showPassword;
        }
    }
}
