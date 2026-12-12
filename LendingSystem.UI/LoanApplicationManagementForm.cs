using System;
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
        private void Search_TextChanged(object sender,EventArgs e)
        {
            var q=searchBox.Text.Trim(); foreach(DataGridViewRow row in applicationGrid.Rows) row.Visible=String.IsNullOrEmpty(q)||String.Join(" ",row.Cells[1].Value,row.Cells[2].Value,row.Cells[3].Value,row.Cells[6].Value).IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0;
        }
    }
}
