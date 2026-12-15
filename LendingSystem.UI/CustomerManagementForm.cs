using System;
using System.Linq;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class CustomerManagementForm : Form
    {
        private readonly BorrowerService borrowers;
        private readonly UserService users;

        public CustomerManagementForm() : this(new BorrowerService(new DesignBorrowerRepository()), new UserService(new DesignUserRepository())) { }

        internal CustomerManagementForm(BorrowerService borrowers, UserService users, UserAccount actor = null)
        {
            this.borrowers = borrowers ?? throw new ArgumentNullException("borrowers");
            this.users = users ?? throw new ArgumentNullException("users");
            InitializeComponent();
            if (actor != null)
            {
                var details = new Button { Text = "Credit profile", Width = 140, Height = 38, Left = addButton.Left - 150,
                    Top = addButton.Top, Anchor = AnchorStyles.Right | AnchorStyles.Top };
                details.Click += (s,e) => {
                    var selected = SelectedBorrower();
                    if (selected != null) StaffDialogs.Details(this, actor, selected);
                };
                toolbarPanel.Controls.Add(details);
            }
            LoadBorrowers();
        }

        private BorrowerProfile SelectedBorrower()
        {
            return grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as BorrowerProfile;
        }

        private void LoadBorrowers()
        {
            if (grid == null || borrowers == null) return;
            borrowers.SyncRegisteredBorrowers(users.GetUsers());
            var query = searchBox.Text.Trim();
            var rows = borrowers.GetBorrowers(includeArchivedCheckBox.Checked)
                .Where(b => String.IsNullOrEmpty(query)
                    || Contains(b.FullName, query) || Contains(b.AccountUsername, query)
                    || Contains(b.Phone, query) || Contains(b.Email, query) || Contains(b.Address, query)
                    || Contains(b.IdentificationType, query) || Contains(b.IdentificationNumber, query))
                .ToList();
            grid.DataSource = rows;
            UpdateArchiveButton();
            countLabel.Text = rows.Count + (includeArchivedCheckBox.Checked ? " borrower records" : " active borrower records");
        }

        private static bool Contains(string value, string query)
        {
            return !String.IsNullOrEmpty(value) && value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void UpdateArchiveButton()
        {
            var selected = SelectedBorrower();
            archiveButton.Enabled = selected != null;
            archiveButton.Text = selected != null && selected.IsArchived ? "Restore" : "Archive";
        }

        private void SearchBox_TextChanged(object sender, EventArgs e) { LoadBorrowers(); }
        private void IncludeArchived_CheckedChanged(object sender, EventArgs e) { LoadBorrowers(); }
        private void Grid_SelectionChanged(object sender, EventArgs e) { UpdateArchiveButton(); }

        private void AddButton_Click(object sender, EventArgs e)
        {
            using (var editor = new BorrowerEditorForm())
                if (editor.ShowDialog(this) == DialogResult.OK)
                {
                    try { borrowers.Save(editor.Borrower); LoadBorrowers(); }
                    catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not save borrower", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            var selected = SelectedBorrower();
            if (selected == null) return;
            using (var editor = new BorrowerEditorForm(selected))
                if (editor.ShowDialog(this) == DialogResult.OK)
                {
                    try { borrowers.Save(editor.Borrower); LoadBorrowers(); }
                    catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not save borrower", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                }
        }

        private void ArchiveButton_Click(object sender, EventArgs e)
        {
            var selected = SelectedBorrower();
            if (selected == null) return;
            var archive = !selected.IsArchived;
            var action = archive ? "archive" : "restore";
            if (MessageBox.Show(this, "Do you want to " + action + " the record for " + selected.FullName + "?",
                "Confirm borrower record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { borrowers.SetArchived(selected.Id, archive); LoadBorrowers(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not update borrower", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private sealed class DesignBorrowerRepository : IBorrowerRepository
        {
            public System.Collections.Generic.IList<BorrowerProfile> LoadAll()
            {
                return new System.Collections.Generic.List<BorrowerProfile>
                {
                    new BorrowerProfile { FullName = "Jamie Rivera", AccountUsername = "jamie.rivera", Phone = "0917 000 0000", Email = "jamie@example.com", Address = "Sample address", IdentificationType = "Philippine National ID", IdentificationNumber = "0000-0000-0000" }
                };
            }
            public void SaveAll(System.Collections.Generic.IList<BorrowerProfile> profiles) { }
        }

        private sealed class DesignUserRepository : IUserRepository
        {
            public System.Collections.Generic.IList<UserAccount> LoadAll() { return new System.Collections.Generic.List<UserAccount>(); }
            public void SaveAll(System.Collections.Generic.IList<UserAccount> accounts) { }
        }
    }
}
