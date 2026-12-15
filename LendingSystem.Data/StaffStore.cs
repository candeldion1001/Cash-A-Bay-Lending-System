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
            q.CommandText = @"SELECT d.employer,d.monthly_income,d.employed_since,d.vip,d.guarantor_name,d.guarantor_contact,x.reason
                FROM borrowers b LEFT JOIN borrower_details d ON d.borrower_id=b.id
                LEFT JOIN borrower_blacklist x ON x.borrower_id=b.id WHERE b.id=@id";
            using (var r = q.ExecuteReader())
            {
                if (!r.Read()) throw new InvalidOperationException("Unknown borrower.");
                return new CustomerDetails {
                    Employer = Convert.ToString(r[0]), Income = r.IsDBNull(1) ? 0 : r.GetDecimal(1),
                    Since = r.IsDBNull(2) ? (DateTime?)null : r.GetDateTime(2),
                    Category = !r.IsDBNull(6) ? "Blacklisted" : !r.IsDBNull(3) && r.GetBoolean(3) ? "VIP" : "Regular",
                    Reason = Convert.ToString(r[6]),
                    Guarantor = new Guarantor { Name = Convert.ToString(r[4]), Contact = Convert.ToString(r[5]) }
                };
            }
        });

        public static void SaveDetails(UserAccount user, string id, CustomerDetails d)
        {
            if (d.Since > DateTime.Today || d.Income < 0) throw new ArgumentException("Check income and employment date.");
            if (String.IsNullOrWhiteSpace(d.Guarantor.Name) != String.IsNullOrWhiteSpace(d.Guarantor.Contact))
                throw new ArgumentException("Provide both guarantor name and contact.");
            Run(user, false, q => {
                bool admin = user.Role == "Admin";
                q.Parameters.AddWithValue("@id", id);
                q.Parameters.AddWithValue("@employer", d.Employer);
                q.Parameters.AddWithValue("@income", d.Income);
                q.Parameters.AddWithValue("@since", (object)d.Since ?? DBNull.Value);
                q.Parameters.AddWithValue("@name", d.Guarantor.Name);
                q.Parameters.AddWithValue("@contact", d.Guarantor.Contact);
                q.Parameters.AddWithValue("@vip", admin && d.Category == "VIP");
                q.CommandText = @"INSERT INTO borrower_details(borrower_id,employer,monthly_income,employed_since,guarantor_name,guarantor_contact,vip)
                    VALUES(@id,@employer,@income,@since,@name,@contact,@vip)
                    ON DUPLICATE KEY UPDATE employer=@employer,monthly_income=@income,employed_since=@since,
                    guarantor_name=@name,guarantor_contact=@contact" + (admin ? ",vip=@vip" : "");
                q.ExecuteNonQuery();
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
            q.Parameters.AddWithValue("@account", (object)app.BorrowerAccountId ?? DBNull.Value);
            q.CommandText = @"SELECT COUNT(CASE WHEN s.due_date<=CURDATE() THEN 1 END),
                COUNT(CASE WHEN s.due_date<=CURDATE() AND s.principal_paid+s.interest_paid+s.charges_paid >=
                  s.principal_due+s.interest_due+s.charges_due AND p.last_paid<=s.due_date THEN 1 END),
                COALESCE(SUM(s.principal_due),0),COALESCE(SUM(s.principal_due-s.principal_paid),0),
                TIMESTAMPDIFF(MONTH,MIN(d.disbursed_at),NOW()),
                (SELECT TIMESTAMPDIFF(MONTH,bd.employed_since,CURDATE()) FROM borrower_details bd
                 JOIN borrowers b ON b.id=bd.borrower_id WHERE (b.id=@profile OR b.account_id=@account)
                 AND bd.monthly_income>0 AND bd.employer<>'' LIMIT 1)
                FROM loan_applications a JOIN loan_disbursements d ON d.application_id=a.id
                JOIN loan_payment_schedule s ON s.loan_application_id=a.id
                LEFT JOIN (SELECT x.installment_id,MAX(DATE(lp.paid_at)) last_paid
                  FROM loan_payment_allocations x JOIN loan_payments lp ON lp.id=x.payment_id GROUP BY x.installment_id) p
                  ON p.installment_id=s.id WHERE a.profile_id=@profile OR a.borrower_account_id=@account";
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
                q.CommandText = @"SELECT MIN(due_date), COUNT(CASE WHEN status='Overdue' THEN 1 END)
                    FROM loan_payment_schedule WHERE loan_application_id=@id AND status<>'Paid'";
                DateTime first;
                using (var r = q.ExecuteReader())
                {
                    r.Read();
                    if (r.GetInt32(1) == 0) throw new InvalidOperationException("Select an overdue account.");
                    first = r.GetDateTime(0);
                }
                if (first.AddMonths(months) <= DateTime.Today)
                    throw new ArgumentException("Choose enough months to bring the oldest installment into the future.");
                q.CommandText = @"UPDATE loan_payment_schedule SET due_date=DATE_ADD(due_date,INTERVAL @months MONTH),
                    carried_penalty=penalty_due,
                    status=IF(principal_paid+interest_paid+charges_paid+penalty_paid>0,'Partially Paid','Upcoming')
                    WHERE loan_application_id=@id AND status<>'Paid'";
                q.ExecuteNonQuery();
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
