using System;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class BorrowerEditorForm : Form
    {
        private readonly BorrowerProfile profile;
        private readonly BorrowerService borrowers;
        private readonly bool adding;

        public BorrowerEditorForm() : this(null, null) { }

        internal BorrowerEditorForm(BorrowerService borrowers, BorrowerProfile borrower)
        {
            this.borrowers = borrowers;
            adding = borrower == null;
            profile = borrower == null ? new BorrowerProfile() : new BorrowerProfile
            {
                Id = borrower.Id, AccountId = borrower.AccountId, AccountUsername = borrower.AccountUsername,
                FullName = borrower.FullName, Phone = borrower.Phone, Email = borrower.Email, Address = borrower.Address,
                IdentificationType = borrower.IdentificationType, IdentificationNumber = borrower.IdentificationNumber,
                IsArchived = borrower.IsArchived, CreatedAt = borrower.CreatedAt, ArchivedAt = borrower.ArchivedAt
            };
            InitializeComponent();
            if (adding) return;

            // Stored names have no reliable boundary between multi-word given names and surnames.
            Text = "Cash-A-Bay | Edit Borrower";
            titleLabel.Text = "Edit borrower";
            saveButton.Text = "Save changes";
            firstNameLabel.Text = "Full name *";
            middleNameLabel.Visible = middleNameBox.Visible = false;
            lastNameLabel.Visible = lastNameBox.Visible = false;
            layoutPanel.SetColumnSpan(firstNameLabel, 6);
            layoutPanel.SetColumnSpan(firstNameBox, 6);
            firstNameBox.Text = profile.FullName ?? String.Empty;
            phoneBox.Text = profile.Phone ?? String.Empty;
            emailBox.Text = profile.Email ?? String.Empty;
            addressBox.Text = profile.Address ?? String.Empty;
            idTypeBox.Text = profile.IdentificationType ?? String.Empty;
            idNumberBox.Text = profile.IdentificationNumber ?? String.Empty;
            accountLabel.Text = String.IsNullOrWhiteSpace(profile.AccountUsername)
                ? "No borrower login is linked to this record."
                : "Linked login: " + profile.AccountUsername;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(firstNameBox.Text) || (adding && String.IsNullOrWhiteSpace(lastNameBox.Text)))
            {
                statusLabel.Text = adding ? "Enter a first and last name." : "Enter a full name.";
                (String.IsNullOrWhiteSpace(firstNameBox.Text) ? firstNameBox : lastNameBox).Focus();
                return;
            }

            profile.FullName = adding
                ? BorrowerProfile.FormatFullName(firstNameBox.Text, middleNameBox.Text, lastNameBox.Text)
                : firstNameBox.Text.Trim();
            profile.Phone = phoneBox.Text;
            profile.Email = emailBox.Text;
            profile.Address = addressBox.Text;
            profile.IdentificationType = idTypeBox.Text;
            profile.IdentificationNumber = idNumberBox.Text;
            if (borrowers == null) return;
            try
            {
                borrowers.Save(profile);
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                statusLabel.Text = ex.Message;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not save borrower", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
