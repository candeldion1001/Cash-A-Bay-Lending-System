using System;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class BorrowerRegistrationForm : Form
    {
        private readonly UserService users;

        internal string Username { get { return usernameBox.Text.Trim(); } }

        public BorrowerRegistrationForm()
        {
            InitializeComponent();
        }

        internal BorrowerRegistrationForm(UserService users) : this()
        {
            this.users = users ?? throw new ArgumentNullException("users");
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            passwordBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;
            confirmBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            if (users == null)
            {
                statusLabel.Text = "Registration is unavailable in the designer preview.";
                return;
            }

            if (passwordBox.Text != confirmBox.Text)
            {
                statusLabel.Text = "The passwords do not match.";
                confirmBox.Clear();
                confirmBox.Focus();
                return;
            }

            try
            {
                users.RegisterBorrower(usernameBox.Text, nameBox.Text, passwordBox.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                statusLabel.Text = ex.Message;
            }
        }
    }
}
