using System;
using System.Data;
using LendingSystem.Core;
using MySql.Data.MySqlClient;

namespace LendingSystem.Data
{
    public static class StaffStore
    {
        private static T Run<T>(UserAccount actor, bool adminOnly, Func<MySqlCommand,T> action)
        {
            if (actor == null) throw new UnauthorizedAccessException();
            using (var c = MySqlDatabase.Open())
            using (var tx = c.BeginTransaction())
            using (var q = new MySqlCommand("SELECT role FROM user_accounts WHERE id=@actor AND is_active=1 FOR UPDATE", c, tx))
            {
                q.Parameters.AddWithValue("@actor", actor.Id);
                q.Parameters.AddWithValue("@by", actor.Username);
                var role = Convert.ToString(q.ExecuteScalar());
                if (role != actor.Role || !(adminOnly ? role == "Admin" : User.From(role).CanReview))
                    throw new UnauthorizedAccessException("Sign in with an authorized staff account.");
                var result = action(q);
                tx.Commit();
                return result;
            }
        }

        private static void Audit(MySqlCommand q, string action, string details)
        {
            q.CommandText = @"INSERT INTO staff_audit(actor_id,actor_name,event_type,subject_id,details)
                VALUES(@actor,@by,@event,@id,@details)";
            q.Parameters.AddWithValue("@event", action);
            q.Parameters.AddWithValue("@details", details);
            q.ExecuteNonQuery();
        }

        public static decimal Limit(UserAccount user) => Run(user, false, q => {
            q.CommandText = "SELECT officer_limit FROM lending_settings WHERE id=1";
            return Convert.ToDecimal(q.ExecuteScalar());
        });

        public static DataTable Log(UserAccount user) => Run(user, true, q => {
            q.CommandText = "SELECT created_at,actor_name,event_type,subject_id,details FROM staff_audit ORDER BY id DESC LIMIT 250";
            var table = new DataTable();
            using (var r = q.ExecuteReader()) table.Load(r);
            return table;
        });

        public static void SetLimit(UserAccount user, decimal amount)
        {
            if (amount < 0 || amount > 1000000) throw new ArgumentException("Invalid limit.");
            Run(user, true, q => {
                q.Parameters.AddWithValue("@id", "1");
                q.CommandText = "SELECT officer_limit FROM lending_settings WHERE id=1 FOR UPDATE";
                var old = q.ExecuteScalar();
                q.CommandText = "UPDATE lending_settings SET officer_limit=@limit WHERE id=1";
                q.Parameters.AddWithValue("@limit", amount);
                q.ExecuteNonQuery();
                Audit(q, "Officer approval limit", old + " to " + amount);
                return true;
            });
        }

        public static CustomerDetails Details(UserAccount user, string id) => Run(user, false, q => {
            q.Parameters.AddWithValue("@id", id);
            CustomerDetails details;
            q.CommandText = @"SELECT d.employer,d.monthly_income,d.employed_since,d.vip,x.reason
                FROM borrowers b LEFT JOIN borrower_details d ON d.borrower_id=b.id
                LEFT JOIN borrower_blacklist x ON x.borrower_id=b.id WHERE b.id=@id";
            using (var r = q.ExecuteReader())
            {
                if (!r.Read()) throw new InvalidOperationException("Unknown borrower.");
                details = new CustomerDetails {
                    Employer = Convert.ToString(r[0]), Income = r.IsDBNull(1) ? 0 : r.GetDecimal(1),
                    Since = r.IsDBNull(2) ? (DateTime?)null : r.GetDateTime(2),
                    Category = !r.IsDBNull(4) ? "Blacklisted" : !r.IsDBNull(3) && r.GetBoolean(3) ? "VIP" : "Regular",
                    Reason = Convert.ToString(r[4])
                };
            }
            q.CommandText = "SELECT full_name,contact FROM borrower_guarantors WHERE borrower_id=@id ORDER BY position_no";
            using (var r = q.ExecuteReader())
            {
                while (r.Read())
                    details.Guarantors.Add(new Guarantor { Name = r.GetString(0), Contact = r.GetString(1) });
            }
            return details;
        });

        public static void SaveDetails(UserAccount user, string id, CustomerDetails d)
        {
            if (d.Since > DateTime.Today || d.Income < 0) throw new ArgumentException("Check income and employment date.");
            foreach (var guarantor in d.Guarantors)
                if (String.IsNullOrWhiteSpace(guarantor.Name) || String.IsNullOrWhiteSpace(guarantor.Contact))
                    throw new ArgumentException("Provide both name and contact for each guarantor.");
            Run(user, false, q => {
                bool admin = user.Role == "Admin";
                q.Parameters.AddWithValue("@id", id);
                q.Parameters.AddWithValue("@employer", d.Employer);
                q.Parameters.AddWithValue("@income", d.Income);
                q.Parameters.AddWithValue("@since", (object)d.Since ?? DBNull.Value);
                q.Parameters.AddWithValue("@vip", admin && d.Category == "VIP");
                q.CommandText = @"INSERT INTO borrower_details(borrower_id,employer,monthly_income,employed_since,vip)
                    VALUES(@id,@employer,@income,@since,@vip)
                    ON DUPLICATE KEY UPDATE employer=@employer,monthly_income=@income,employed_since=@since" + (admin ? ",vip=@vip" : "");
                q.ExecuteNonQuery();

                q.CommandText = "DELETE FROM borrower_guarantors WHERE borrower_id=@id";
                q.ExecuteNonQuery();
                q.CommandText = @"INSERT INTO borrower_guarantors(borrower_id,position_no,full_name,contact)
                    VALUES(@id,@position,@name,@contact)";
                var position = q.Parameters.Add("@position", MySqlDbType.Int32);
                var name = q.Parameters.Add("@name", MySqlDbType.VarChar, 100);
                var contact = q.Parameters.Add("@contact", MySqlDbType.VarChar, 80);
                for (int i = 0; i < d.Guarantors.Count; i++)
                {
                    position.Value = i + 1;
                    name.Value = d.Guarantors[i].Name;
                    contact.Value = d.Guarantors[i].Contact;
                    q.ExecuteNonQuery();
                }
                if (admin)
                {
                    if (d.Category == "Blacklisted" && String.IsNullOrWhiteSpace(d.Reason))
                        throw new ArgumentException("Enter the reason for blacklisting.");
                    q.Parameters.AddWithValue("@reason", d.Reason);
                    q.CommandText = d.Category == "Blacklisted" ?
                        "INSERT INTO borrower_blacklist(borrower_id,reason) VALUES(@id,@reason) ON DUPLICATE KEY UPDATE reason=@reason" :
                        "DELETE FROM borrower_blacklist WHERE borrower_id=@id";
                    q.ExecuteNonQuery();
                }
                Audit(q, "Customer details", admin ? "Classification " + d.Category : "Employment and guarantor");
                return true;
            });
        }

        public static CreditScore Score(UserAccount user, LoanApplication app) => Run(user, false, q => {
            q.Parameters.AddWithValue("@profile", (object)app.ProfileId ?? DBNull.Value);
            q.CommandText = @"SELECT COUNT(CASE WHEN s.due_date<=CURDATE() THEN 1 END),
                COUNT(CASE WHEN s.due_date<=CURDATE() AND s.principal_paid+s.interest_paid+s.charges_paid >=
                  s.principal_due+s.interest_due+s.charges_due AND p.last_paid<=s.due_date THEN 1 END),
                COALESCE(SUM(s.principal_due),0),COALESCE(SUM(s.principal_due-s.principal_paid),0),
                TIMESTAMPDIFF(MONTH,MIN(d.disbursed_at),NOW()),
                (SELECT TIMESTAMPDIFF(MONTH,bd.employed_since,CURDATE()) FROM borrower_details bd
                 JOIN borrowers b ON b.id=bd.borrower_id WHERE b.id=@profile
                 AND bd.monthly_income>0 AND bd.employer<>'' LIMIT 1)
                FROM loan_applications a JOIN loan_disbursements d ON d.application_id=a.id
                JOIN loan_installment_balances s ON s.loan_application_id=a.id
                LEFT JOIN (SELECT x.installment_id,MAX(DATE(lp.paid_at)) last_paid
                  FROM loan_payment_allocations x JOIN loan_payments lp ON lp.id=x.payment_id GROUP BY x.installment_id) p
                  ON p.installment_id=s.id WHERE a.profile_id=@profile";
            using (var r = q.ExecuteReader())
            {
                r.Read();
                return CreditScoreCalculator.Calculate(r.GetInt32(0), r.GetInt32(1), r.GetDecimal(2), r.GetDecimal(3),
                    r.IsDBNull(4) ? (int?)null : r.GetInt32(4), r.IsDBNull(5) ? (int?)null : r.GetInt32(5));
            }
        });

        public static void Receive(UserAccount user, string id, string name)
        {
            Run(user, false, q => {
                q.Parameters.AddWithValue("@id", id);
                q.Parameters.AddWithValue("@name", name);
                q.CommandText = @"INSERT INTO loan_application_documents(application_id,document_name)
                    SELECT id,@name FROM loan_applications WHERE id=@id AND status NOT IN ('Active','Paid','Cancelled','Rejected')";
                if (q.ExecuteNonQuery()!=1) throw new InvalidOperationException("Cannot add documents to a closed application.");
                Audit(q, "Document received", name);
                return true;
            });
        }

        public static void Assign(UserAccount user, string id, string username)
        {
            Run(user, true, q => {
                q.Parameters.AddWithValue("@id", id);
                q.Parameters.AddWithValue("@username", username);
                q.CommandText = "SELECT id FROM user_accounts WHERE username=@username AND role='Loan Officer' AND is_active=1";
                var officer = q.ExecuteScalar();
                if (officer == null) throw new ArgumentException("Enter an active loan officer username.");
                q.Parameters.AddWithValue("@officer", officer);
                q.CommandText = "UPDATE loan_applications SET officer_id=@officer WHERE id=@id";
                q.ExecuteNonQuery();
                Audit(q, "Assigned officer", username);
                return true;
            });
        }

        public static void Decide(UserAccount user, LoanApplication app, string status, string notes)
        {
            Run(user, false, q => {
                bool admin = user.Role == "Admin";
                q.Parameters.AddWithValue("@id", app.Id);
                q.CommandText = "SELECT officer_limit FROM lending_settings WHERE id=1 FOR UPDATE";
                decimal limit = Convert.ToDecimal(q.ExecuteScalar());
                bool high = app.RequestedAmount > limit;
                bool final = app.Status == "Approved" || app.Status == "Approved with Conditions" ||
                    app.Status == "Rejected" || app.Status == "Cancelled";
                if (app.Status == "Active" || app.Status == "Paid" ||
                    (app.Status == "Pending Level 2 Approval" && !admin))
                    throw new InvalidOperationException("This decision is unavailable for the current status.");
                if (final && (!admin || status != "Under Review" || String.IsNullOrWhiteSpace(notes)))
                    throw new InvalidOperationException("Only an admin can reopen a final decision. Select Under Review and provide a reason.");
                if (status == "Pending Level 2 Approval" && (!high || admin))
                    throw new InvalidOperationException("Only an officer can recommend a loan above the limit.");
                if (high && status.StartsWith("Approved") && (!admin || app.Status != "Pending Level 2 Approval"))
                    throw new InvalidOperationException("An officer recommendation and administrator approval are required.");
                if ((status == "Rejected" || status == "Approved with Conditions") && String.IsNullOrWhiteSpace(notes))
                    throw new ArgumentException("Provide the reason or conditions.");
                if (notes.Length > 800) throw new ArgumentException("Use at most 800 characters for the decision.");
                q.Parameters.AddWithValue("@previous", app.Status);
                q.Parameters.AddWithValue("@next", status);
                q.Parameters.AddWithValue("@notes", notes);
                q.CommandText = @"UPDATE loan_applications SET status=@next,review_notes=@notes
                    WHERE id=@id AND status=@previous";
                if (q.ExecuteNonQuery() != 1) throw new InvalidOperationException("Refresh this application before deciding.");
                q.CommandText = @"INSERT INTO loan_application_status_history(application_id,previous_status,new_status,changed_at,notes)
                    VALUES(@id,@previous,@next,NOW(),CONCAT(@by, ' - ', @notes))";
                q.ExecuteNonQuery();
                Audit(q, final ? "Admin override" : "Credit decision", app.Status + " to " + status + " - " + notes);
                return true;
            });
        }

        public static void Defer(UserAccount user, string id, int months, string reason)
        {
            if (months < 1 || months > 12 || String.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Choose 1–12 months and enter a reason.");
            Run(user, true, q => {
                q.Parameters.AddWithValue("@id", id);
                q.Parameters.AddWithValue("@months", months);
                q.CommandText = "SELECT status FROM loan_applications WHERE id=@id FOR UPDATE";
                if (Convert.ToString(q.ExecuteScalar()) != "Active") throw new InvalidOperationException("Select an active loan.");
                q.CommandText = @"SELECT id,due_date,status FROM loan_installment_balances
                    WHERE loan_application_id=@id AND status<>'Paid' ORDER BY due_date";
                var unpaid = new System.Collections.Generic.List<string>();
                DateTime first = DateTime.MaxValue;
                bool overdue = false;
                using (var r = q.ExecuteReader())
                {
                    while (r.Read())
                    {
                        if (unpaid.Count == 0) first = r.GetDateTime(1);
                        unpaid.Add(r.GetString(0));
                        overdue |= r.GetString(2) == "Overdue";
                    }
                }
                if (!overdue) throw new InvalidOperationException("Select an overdue account.");
                if (first.AddMonths(months) <= DateTime.Today)
                    throw new ArgumentException("Choose enough months to bring the oldest installment into the future.");
                q.CommandText = @"UPDATE loan_payment_schedule SET due_date=DATE_ADD(due_date,INTERVAL @months MONTH),
                    carried_penalty=penalty_due WHERE loan_application_id=@id AND id=@installment";
                var installment = q.Parameters.Add("@installment", MySqlDbType.VarChar, 64);
                foreach (var idToDefer in unpaid)
                {
                    installment.Value = idToDefer;
                    q.ExecuteNonQuery();
                }
                var message = "Deferred unpaid dates by " + months + " month(s) from " + first.ToString("yyyy-MM-dd") + ". " + reason;
                Audit(q, "Schedule deferral", message);
                q.CommandText = @"INSERT INTO loan_application_status_history(application_id,previous_status,new_status,changed_at,notes)
                    VALUES(@id,'Active','Active',NOW(),CONCAT(@by,' - ',@details))";
                q.ExecuteNonQuery();
                return true;
            });
        }
    }
}
