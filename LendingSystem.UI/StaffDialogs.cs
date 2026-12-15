using System;
using System.Drawing;
using System.Windows.Forms;
using LendingSystem.Core;
using LendingSystem.Data;

namespace LendingSystem.UI
{
    internal static class StaffDialogs
    {
        private static NumericUpDown Money(decimal value) => new NumericUpDown {
            DecimalPlaces = 2, Maximum = 999999999999m, ThousandsSeparator = true, Value = value };

        internal static void Show(Form owner, string title, Action<Action<string, Control>> build, Action save)
        {
            try
            {
                using (var dialog = new Form { Text = title, StartPosition = FormStartPosition.CenterParent,
                    ClientSize = new Size(740, 525), MinimumSize = new Size(580, 360), Font = new Font("Segoe UI", 10F) })
                {
                    var fields = new TableLayoutPanel { ColumnCount = 2, RowCount = 0, AutoScroll = true,
                        Dock = DockStyle.Fill, Padding = new Padding(16), BackColor = Color.White };
                    fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
                    fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
                    build((caption, control) => {
                        int row = fields.RowCount++;
                        bool wide = control is DataGridView;
                        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, wide ? 330 : 48));
                        control.Dock = DockStyle.Fill;
                        if (!wide) fields.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill,
                            ForeColor = Color.FromArgb(23,50,74), TextAlign = ContentAlignment.MiddleLeft }, 0, row);
                        fields.Controls.Add(control, wide ? 0 : 1, row);
                        if (wide) fields.SetColumnSpan(control, 2);
                    });
                    var submit = new Button { Text = "Save changes", Width = 160, Height = 38,
                        FlatStyle = FlatStyle.Flat, BackColor = Color.Teal, ForeColor = Color.White };
                    var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 110, Height = 38 };
                    var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 58,
                        FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(6) };
                    buttons.Controls.Add(cancel);
                    buttons.Controls.Add(submit);
                    dialog.Controls.Add(fields);
                    dialog.Controls.Add(buttons);
                    dialog.CancelButton = cancel;
                    submit.Click += (s,e) => {
                        try { save(); dialog.DialogResult = DialogResult.OK; }
                        catch (Exception ex) { MessageBox.Show(dialog, ex.Message, "Could not save"); }
                    };
                    dialog.ShowDialog(owner);
                }
            }
            catch (Exception ex) { MessageBox.Show(owner, ex.Message, title); }
        }

        public static void Settings(Form owner, UserAccount actor)
        {
            var limit = Money(0);
            limit.Maximum = 1000000;
            Show(owner, "Approval settings and staff audit", add => {
                limit.Value = StaffStore.Limit(actor);
                add("Officer approval limit (PHP)", limit);
                add("Above this amount", new Label { Text = "An officer recommends the loan and an administrator decides." });
                add("", new DataGridView { ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                    RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                    DataSource = StaffStore.Log(actor) });
            }, () => StaffStore.SetLimit(actor, limit.Value));
        }

        public static void Details(Form owner, UserAccount user, BorrowerProfile profile)
        {
            var employer = new TextBox { MaxLength = 150 };
            var income = Money(0);
            var since = new DateTimePicker { ShowCheckBox = true, MaxDate = DateTime.Today };
            var name = new TextBox { MaxLength = 100 };
            var contact = new TextBox { MaxLength = 80 };
            var category = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Enabled = user.Role == "Admin" };
            category.Items.AddRange(new object[] { "Regular", "VIP", "Blacklisted" });
            var reason = new TextBox { MaxLength = 500, Enabled = category.Enabled };
            Show(owner, "Customer details | " + profile.FullName, add => {
                var d = StaffStore.Details(user, profile.Id);
                employer.Text = d.Employer;
                income.Value = d.Income;
                since.Value = d.Since ?? DateTime.Today;
                since.Checked = d.Since.HasValue;
                name.Text = d.Guarantor.Name;
                contact.Text = d.Guarantor.Contact;
                category.SelectedItem = d.Category;
                reason.Text = d.Reason;
                add("Employer", employer);
                add("Monthly income (PHP)", income);
                add("Employed since", since);
                add("Guarantor name", name);
                add("Guarantor contact", contact);
                add("Classification", category);
                add("Blacklist reason", reason);
            }, () => StaffStore.SaveDetails(user, profile.Id, new CustomerDetails {
                Employer = employer.Text.Trim(), Income = income.Value, Since = since.Checked ? (DateTime?)since.Value.Date : null,
                Guarantor = new Guarantor { Name = name.Text.Trim(), Contact = contact.Text.Trim() },
                Category = category.Text, Reason = reason.Text.Trim()
            }));
        }
    }
}
