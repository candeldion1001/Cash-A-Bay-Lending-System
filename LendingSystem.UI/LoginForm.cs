using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class LoginForm : Form
    {
        private readonly UserService users;

        // WinForms uses this constructor to open the form in the designer.
        public LoginForm() : this(new UserService(new DesignUserRepository())) { }

        public LoginForm(UserService users)
        {
            this.users = users ?? throw new ArgumentNullException("users");
            InitializeComponent();
            ConfigureFirstRun();
        }

        private void ConfigureFirstRun()
        {
            if (users.HasAdministrator()) return;
            usernameLabel.Visible = false;
            usernameTextBox.Visible = false;
            passwordLabel.Visible = false;
            passwordTextBox.Visible = false;
            showPasswordCheckBox.Visible = false;
            registerLink.Visible = false;
            messageLabel.Text = "The first account will have administrator access. Create a password with at least 10 characters.";
            messageLabel.ForeColor = Color.FromArgb(111, 126, 139);
            signInButton.Text = "Create administrator account";
            signInButton.Location = new Point(64, 275);
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;
        }

        private void SignInButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!users.HasAdministrator())
                {
                    using (var editor = new UserEditorForm(null, true))
                    {
                        if (editor.ShowDialog(this) != DialogResult.OK) return;
                        OpenWorkspace(users.CreateFirstAdministrator(editor.Username, editor.DisplayName, editor.Password));
                    }
                    return;
                }

                var account = users.Authenticate(usernameTextBox.Text, passwordTextBox.Text);
                if (account == null)
                {
                    messageLabel.ForeColor = Color.FromArgb(178, 55, 55);
                    messageLabel.Text = "Username or password is incorrect, or this account is inactive.";
                    passwordTextBox.Clear();
                    passwordTextBox.Focus();
                    return;
                }
                OpenWorkspace(account);
            }
            catch (Exception ex)
            {
                messageLabel.ForeColor = Color.FromArgb(178, 55, 55);
                messageLabel.Text = ex.Message;
            }
        }

        private void OpenWorkspace(UserAccount account)
        {
            Hide();
            using (var main = new MainForm(users, account)) main.ShowDialog(this);

            usernameTextBox.Clear();
            passwordTextBox.Clear();
            showPasswordCheckBox.Checked = false;
            if (users.HasAdministrator()) ConfigureSignInMode();

            Show();
            Activate();
        }

        private void ConfigureSignInMode()
        {
            usernameLabel.Visible = true;
            usernameTextBox.Visible = true;
            passwordLabel.Visible = true;
            passwordTextBox.Visible = true;
            showPasswordCheckBox.Visible = true;
            registerLink.Visible = true;
            messageLabel.Text = String.Empty;
            messageLabel.ForeColor = Color.FromArgb(178, 55, 55);
            signInButton.Text = "Sign in";
            signInButton.Location = new Point(64, 434);
        }

        private void RegisterLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var registration = new BorrowerRegistrationForm(users))
            {
                if (registration.ShowDialog(this) == DialogResult.OK)
                {
                    messageLabel.ForeColor = Color.FromArgb(20, 132, 113);
                    messageLabel.Text = "Registration submitted. An administrator must activate your account before sign in.";
                    usernameTextBox.Text = registration.Username;
                    passwordTextBox.Clear();
                }
            }
        }

        private sealed class DesignUserRepository : IUserRepository
        {
            public IList<UserAccount> LoadAll()
            {
                return new List<UserAccount>
                {
                    new UserAccount { Username = "admin", DisplayName = "Administrator", Role = "Admin", IsActive = true, PasswordSalt = "AQ==", PasswordHash = "AQ==" }
                };
            }

            public void SaveAll(IList<UserAccount> accounts) { }
        }
    }
}
