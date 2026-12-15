using System;
using System.Linq;
using System.Windows.Forms;
using LendingSystem.Core;
using LendingSystem.Data;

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
            : this(service, borrowers, products, user, false) { }
        internal LoanApplicationManagementForm(LoanApplicationService service,BorrowerService borrowers,LoanProductService products,UserAccount user,bool creditReview)
        { this.service=service;this.borrowers=borrowers;this.products=products;currentUser=user;InitializeComponent();ConfigureAssignments();if(creditReview){Text="Cash-A-Bay | Credit Review";foreach(var label in Controls.OfType<Label>()){if(label.Text=="Loan applications")label.Text="Credit review and approval";else if(label.Text=="Review submitted requests and record a decision.")label.Text="Select an application to review its assessment, history, and approval requirements.";}newButton.Visible=false;assessmentButton.Text="Review selected application";assessmentButton.Location=new System.Drawing.Point(850,108);assessmentButton.Size=new System.Drawing.Size(240,38);}LoadApplications(); }
        private readonly CheckBox mine = new CheckBox { Text = "Assigned to me", AutoSize = true, Left = 410, Top = 115 };

        private void ConfigureAssignments()
        {
            if (currentUser == null) return;
            if (currentUser.Role == "Loan Officer")
            {
                Controls.Add(mine);
                mine.CheckedChanged += (s,e) => LoadApplications();
            }
            if (currentUser.Role == "Admin")
            {
                var assign = new Button { Text = "Assign officer", Left = 410, Top = 108, Width = 150, Height = 38 };
                Controls.Add(assign);
                assign.Click += (s,e) => {
                    var id = SelectedApplicationId();
                    if (id == null) return;
                    var username = new TextBox { MaxLength = 50 };
                    StaffDialogs.Show(this, "Assign loan officer", add => add("Officer username", username),
                        () => StaffStore.Assign(currentUser, id, username.Text.Trim()));
                    LoadApplications();
                };
            }
        }

        private void LoadApplications()
        {
            applicationGrid.Rows.Clear(); if(service==null)return;
            foreach(var a in service.GetAll().Where(a => !mine.Checked || a.OfficerId == currentUser.Id)) applicationGrid.Rows.Add(a.Id,a.Reference,a.BorrowerName,a.LoanProduct,a.RequestedAmount.ToString("N2"),a.TermMonths+" months",a.Status,a.SubmittedAt.ToString("g"));
            countLabel.Text=applicationGrid.Rows.Count+" applications";
        }
        private void New_Click(object sender,EventArgs e){using(var f=new LoanApplicationWizardForm(service,borrowers,products,currentUser)){if(f.ShowDialog(this)==DialogResult.OK)LoadApplications();}}
        private void Review_Click(object sender,EventArgs e)
        {
            if(applicationGrid.CurrentRow==null){MessageBox.Show(this,"Select an application first.","Loan applications",MessageBoxButtons.OK,MessageBoxIcon.Information);return;}
            var id=Convert.ToString(applicationGrid.CurrentRow.Cells[0].Value);var reference=Convert.ToString(applicationGrid.CurrentRow.Cells[1].Value);
            var status=Convert.ToString(statusBox.SelectedItem);var notes=notesBox.Text;
            if((status=="Rejected"||status=="Approved with Conditions")&&String.IsNullOrWhiteSpace(notes)){MessageBox.Show(this,status=="Rejected"?"Enter a reason before rejecting the application.":"Enter the conditions for approval.","Review decision",MessageBoxButtons.OK,MessageBoxIcon.Information);return;}
            var app = service.GetAll().FirstOrDefault(item => item.Id == id);
            if (app == null) { MessageBox.Show(this,"The selected application could not be loaded.","Review decision"); return; }
            decimal limit;
            try { limit = StaffStore.Limit(currentUser); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message); return; }
            var role = currentUser == null ? "" : currentUser.Role;
            if(status=="Approved"||status=="Approved with Conditions")
            {
                if(app.RequestedAmount>limit && app.Status!="Pending Level 2 Approval")
                {
                    if(!String.Equals(role,"Loan Officer",StringComparison.OrdinalIgnoreCase)){MessageBox.Show(this,"Applications above the officer limit require a Loan Officer recommendation first.","Approval workflow");return;}
                    status="Pending Level 2 Approval"; notes="Level 1 recommendation by "+currentUser.DisplayName+": "+notes;
                }
                else if(app.RequestedAmount>limit && !String.Equals(role,"Admin",StringComparison.OrdinalIgnoreCase))
                {MessageBox.Show(this,"A high-value application at level 2 requires an Admin approver.","Approval workflow");return;}
                else if(app.RequestedAmount<=limit && !String.Equals(role,"Admin",StringComparison.OrdinalIgnoreCase) && !String.Equals(role,"Loan Officer",StringComparison.OrdinalIgnoreCase))
                {MessageBox.Show(this,"Only a Loan Officer or Admin can approve this application.","Approval workflow");return;}
            }
            try{StaffStore.Decide(currentUser,app,status,notes);LoadApplications();MessageBox.Show(this,reference+" updated to "+status+".","Review saved",MessageBoxButtons.OK,MessageBoxIcon.Information);}
            catch(Exception ex){MessageBox.Show(this,ex.Message,"Could not update application",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        }
        private void Assessment_Click(object sender, EventArgs e)
        {
            var id = SelectedApplicationId();
            if (String.IsNullOrEmpty(id)) { MessageBox.Show(this, "Select an application first."); return; }
            var app = service.GetAll().FirstOrDefault(item => item.Id == id);
            if (app == null) return;
            LoanAssessment assessment;
            try { assessment = new LoanEvaluationService().Assess(app, service.GetAll(), StaffStore.Score(currentUser, app), StaffStore.Limit(currentUser)); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Credit review"); return; }
            using (var review = new Form { Text = "Credit review | " + app.BorrowerName, Width = 700, Height = 560, MinimumSize = new System.Drawing.Size(600, 480), StartPosition = FormStartPosition.CenterParent })
            {
                var summary = new Label { Text = "Preliminary score: " + (assessment.Score.HasValue ? assessment.Score.Value + " / 100" : "Unavailable") + " — " + assessment.Rating + "\r\nExisting active or in-review applications: " + assessment.ExistingApplications + "\r\nSuggested authority: " + assessment.ApprovalLevelName, Location = new System.Drawing.Point(20, 18), Size = new System.Drawing.Size(640, 62), Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold) };
                var factorTitle = new Label { Text = "Score factors", Location = new System.Drawing.Point(20, 92), AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold) };
                var factors = new ListBox { Location = new System.Drawing.Point(20, 116), Size = new System.Drawing.Size(640, 110), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
                foreach (var factor in assessment.ScoreFactors) factors.Items.Add(factor);
                var historyTitle = new Label { Text = "Prior application history", Location = new System.Drawing.Point(20, 240), AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold) };
                var history = new ListBox { Location = new System.Drawing.Point(20, 264), Size = new System.Drawing.Size(640, 110), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom };
                if (assessment.History.Count == 0) history.Items.Add("No previous applications are recorded for this borrower.");
                else foreach (var item in assessment.History) history.Items.Add(item);
                var limitation = new Label { Text = assessment.Limitation, Location = new System.Drawing.Point(20, 390), Size = new System.Drawing.Size(640, 95), Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, ForeColor = System.Drawing.Color.DarkRed };
                review.Controls.Add(summary); review.Controls.Add(factorTitle); review.Controls.Add(factors); review.Controls.Add(historyTitle); review.Controls.Add(history); review.Controls.Add(limitation); review.ShowDialog(this);
            }
        }
        private string SelectedApplicationId()
        { return applicationGrid.CurrentRow == null ? null : Convert.ToString(applicationGrid.CurrentRow.Cells[0].Value); }
        private void Documents_Click(object sender, EventArgs e)
        {
            var id = SelectedApplicationId();
            if (String.IsNullOrEmpty(id)) { MessageBox.Show(this, "Select an application first."); return; }
            var application = service.GetAll().FirstOrDefault(item => item.Id == id);
            if (application == null) return;
            var product = products.GetProducts().FirstOrDefault(p => p.Name == application.LoanProduct);
            if (product != null && application.Status != "Active" && application.Status != "Paid")
                foreach (var doc in product.RequiredDocuments.Except(application.DocumentsProvided).ToList())
                {
                    if (MessageBox.Show(this, "Record receipt of " + doc + "?", "Missing document", MessageBoxButtons.YesNo) != DialogResult.Yes) continue;
                    try { StaffStore.Receive(currentUser, id, doc); application.DocumentsProvided.Add(doc); }
                    catch (Exception ex) { MessageBox.Show(this, ex.Message); return; }
                }
            if (application.DocumentsProvided.Count == 0) { MessageBox.Show(this, "No documents received."); return; }
            using (var dialog = new Form { Text = "Verify application documents", Width = 520, Height = 380, StartPosition = FormStartPosition.CenterParent })
            using (var list = new ListBox { Dock = DockStyle.Fill })
            using (var verify = new Button { Text = "Mark verified", Dock = DockStyle.Bottom, Height = 38 })
            using (var needsAttention = new Button { Text = "Needs attention", Dock = DockStyle.Bottom, Height = 38 })
            {
                RefreshDocumentList(id, application.DocumentsProvided, list);
                verify.Click += (s, args) => SaveDocumentReview(id, Convert.ToString(list.SelectedItem), true, dialog, application.DocumentsProvided, list);
                needsAttention.Click += (s, args) => SaveDocumentReview(id, Convert.ToString(list.SelectedItem), false, dialog, application.DocumentsProvided, list);
                dialog.Controls.Add(list); dialog.Controls.Add(needsAttention); dialog.Controls.Add(verify); dialog.ShowDialog(this);
            }
        }
        private void RefreshDocumentList(string id, System.Collections.Generic.IList<string> documents, ListBox list)
        {
            var statuses = service.GetDocumentVerification(id); list.Items.Clear();
            foreach (var name in documents) list.Items.Add(name + " — " + (statuses.ContainsKey(name) ? statuses[name] : "Pending"));
            if (list.Items.Count > 0 && list.SelectedIndex < 0) list.SelectedIndex = 0;
        }
        private void SaveDocumentReview(string id, string document, bool verified, Form dialog, System.Collections.Generic.IList<string> documents, ListBox list)
        {
            if (String.IsNullOrEmpty(document)) { MessageBox.Show(dialog, "Select a document first."); return; }
            var name = document.Split(new[] { " — " }, StringSplitOptions.None)[0];
            try { service.VerifyDocument(id, name, verified, ""); RefreshDocumentList(id, documents, list); MessageBox.Show(dialog, name + " marked " + (verified ? "Verified" : "Needs Attention") + "."); }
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
