using System;
using System.Linq;
using System.Windows.Forms;
using LendingSystem.Core;

namespace LendingSystem.UI
{
    public partial class LoanApplicationManagementForm : Form
    {
        private readonly LoanApplicationService service;
        private readonly BorrowerService borrowers;
        private readonly LoanProductService products;
        private readonly UserAccount currentUser;
        public LoanApplicationManagementForm() : this(null,null,null,null) { }
        internal LoanApplicationManagementForm(LoanApplicationService service,BorrowerService borrowers,LoanProductService products,UserAccount user)
        { this.service=service;this.borrowers=borrowers;this.products=products;currentUser=user;InitializeComponent();LoadApplications(); }
        private void LoadApplications()
        {
            applicationGrid.Rows.Clear(); if(service==null)return;
            foreach(var a in service.GetAll()) applicationGrid.Rows.Add(a.Id,a.Reference,a.BorrowerName,a.LoanProduct,a.RequestedAmount.ToString("N2"),a.TermMonths+" months",a.Status,a.SubmittedAt.ToString("g"));
            countLabel.Text=applicationGrid.Rows.Count+" applications";
        }
        private void New_Click(object sender,EventArgs e){using(var f=new LoanApplicationWizardForm(service,borrowers,products,currentUser)){if(f.ShowDialog(this)==DialogResult.OK)LoadApplications();}}
        private void Review_Click(object sender,EventArgs e)
        {
            if(applicationGrid.CurrentRow==null){MessageBox.Show(this,"Select an application first.","Loan applications",MessageBoxButtons.OK,MessageBoxIcon.Information);return;}
            var id=Convert.ToString(applicationGrid.CurrentRow.Cells[0].Value);var reference=Convert.ToString(applicationGrid.CurrentRow.Cells[1].Value);
            var status=Convert.ToString(statusBox.SelectedItem);var notes=notesBox.Text;
            if(status=="Rejected"&&String.IsNullOrWhiteSpace(notes)){MessageBox.Show(this,"Enter a reason before rejecting the application.","Review decision",MessageBoxButtons.OK,MessageBoxIcon.Information);return;}
            try{service.UpdateStatus(id,status,notes);LoadApplications();MessageBox.Show(this,reference+" updated to "+status+".","Review saved",MessageBoxButtons.OK,MessageBoxIcon.Information);}
            catch(Exception ex){MessageBox.Show(this,ex.Message,"Could not update application",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        }
        private string SelectedApplicationId()
        { return applicationGrid.CurrentRow == null ? null : Convert.ToString(applicationGrid.CurrentRow.Cells[0].Value); }
        private void Documents_Click(object sender, EventArgs e)
        {
            var id = SelectedApplicationId();
            if (String.IsNullOrEmpty(id)) { MessageBox.Show(this, "Select an application first."); return; }
            var application = service.GetAll().FirstOrDefault(item => item.Id == id);
            if (application == null || application.DocumentsProvided.Count == 0) { MessageBox.Show(this, "No provided documents are recorded for this application."); return; }
            using (var dialog = new Form { Text = "Verify application documents", Width = 520, Height = 380, StartPosition = FormStartPosition.CenterParent })
            using (var list = new ListBox { Dock = DockStyle.Fill })
            using (var verify = new Button { Text = "Mark verified", Dock = DockStyle.Bottom, Height = 38 })
            using (var needsAttention = new Button { Text = "Needs attention", Dock = DockStyle.Bottom, Height = 38 })
            {
                foreach (var name in application.DocumentsProvided) list.Items.Add(name);
                verify.Click += (s, args) => SaveDocumentReview(id, Convert.ToString(list.SelectedItem), true, dialog);
                needsAttention.Click += (s, args) => SaveDocumentReview(id, Convert.ToString(list.SelectedItem), false, dialog);
                dialog.Controls.Add(list); dialog.Controls.Add(needsAttention); dialog.Controls.Add(verify); dialog.ShowDialog(this);
            }
        }
        private void SaveDocumentReview(string id, string document, bool verified, Form dialog)
        {
            if (String.IsNullOrEmpty(document)) { MessageBox.Show(dialog, "Select a document first."); return; }
            try { service.VerifyDocument(id, document, verified, ""); MessageBox.Show(dialog, document + " marked " + (verified ? "Verified" : "Needs Attention") + "."); }
            catch (Exception ex) { MessageBox.Show(dialog, ex.Message, "Document review", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void History_Click(object sender, EventArgs e)
        {
            var id = SelectedApplicationId();
            if (String.IsNullOrEmpty(id)) { MessageBox.Show(this, "Select an application first."); return; }
            var history = service.GetStatusHistory(id);
            MessageBox.Show(this, history.Count == 0 ? "No status changes recorded yet." : String.Join(Environment.NewLine, history), "Application status history");
        }
        private void Search_TextChanged(object sender,EventArgs e)
        {
            var q=searchBox.Text.Trim(); foreach(DataGridViewRow row in applicationGrid.Rows) row.Visible=String.IsNullOrEmpty(q)||String.Join(" ",row.Cells[1].Value,row.Cells[2].Value,row.Cells[3].Value,row.Cells[6].Value).IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0;
        }
    }
}
