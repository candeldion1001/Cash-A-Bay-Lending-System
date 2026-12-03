using System;
using System.Windows.Forms;
namespace LendingSystem.UI
{
    public partial class LoanApplicationWizardForm : Form
    {
        public LoanApplicationWizardForm() { InitializeComponent(); }
        private void Back_Click(object sender, EventArgs e) { if (steps.SelectedIndex > 0) steps.SelectedIndex--; UpdateButtons(); }
        private void Next_Click(object sender, EventArgs e) { if (steps.SelectedIndex < steps.TabCount - 1) steps.SelectedIndex++; UpdateButtons(); }
        private void UpdateButtons() { backButton.Enabled=steps.SelectedIndex>0; nextButton.Visible=steps.SelectedIndex<steps.TabCount-1; submitButton.Visible=!nextButton.Visible; }
        private void Submit_Click(object sender, EventArgs e) { MessageBox.Show(this,"Application preview complete. This UI demo does not submit or save the application.","Preview only",MessageBoxButtons.OK,MessageBoxIcon.Information); }
        private void Steps_SelectedIndexChanged(object sender, EventArgs e) { UpdateButtons(); }
    }
}
