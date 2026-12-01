using System;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class BorrowerEditorForm : Form
    {
        private readonly BorrowerProfile profile;

        public BorrowerEditorForm() : this(new BorrowerProfile()) { }

        internal BorrowerEditorForm(BorrowerProfile borrower)
        {
            profile = borrower == null ? new BorrowerProfile() : new BorrowerProfile
            {
                Id = borrower.Id, AccountId = borrower.AccountId, AccountUsername = borrower.AccountUsername,
                FullName = borrower.FullName, Phone = borrower.Phone, Email = borrower.Email, Address = borrower.Address,
                IdentificationType = borrower.IdentificationType, IdentificationNumber = borrower.IdentificationNumber,
                IsArchived = borrower.IsArchived, CreatedAt = borrower.CreatedAt, ArchivedAt = borrower.ArchivedAt
            };
            InitializeComponent();
            nameBox.Text = profile.FullName ?? String.Empty;
            phoneBox.Text = profile.Phone ?? String.Empty;
            emailBox.Text = profile.Email ?? String.Empty;
            addressBox.Text = profile.Address ?? String.Empty;
            idTypeBox.Text = profile.IdentificationType ?? String.Empty;
            idNumberBox.Text = profile.IdentificationNumber ?? String.Empty;
            accountLabel.Text = String.IsNullOrWhiteSpace(profile.AccountUsername)
                ? "No borrower login is linked to this record."
                : "Linked login: " + profile.AccountUsername;
        }

        internal BorrowerProfile Borrower { get { return profile; } }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            profile.FullName = nameBox.Text;
            profile.Phone = phoneBox.Text;
            profile.Email = emailBox.Text;
            profile.Address = addressBox.Text;
            profile.IdentificationType = idTypeBox.Text;
            profile.IdentificationNumber = idNumberBox.Text;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
