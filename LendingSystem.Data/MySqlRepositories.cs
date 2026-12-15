using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LendingSystem.Core;

namespace LendingSystem.Data
{
    public static class MySqlDatabase
    {
        public static MySqlConnection Open()
        {
            var setting=ConfigurationManager.ConnectionStrings["CashABayMySql"];
            if(setting==null||String.IsNullOrWhiteSpace(setting.ConnectionString))throw new ConfigurationErrorsException("Add the CashABayMySql connection string to LendingSystem.UI App.config.");
            var connection=new MySqlConnection(setting.ConnectionString);connection.Open();return connection;
        }
    }

    public sealed class MySqlUserRepository : IUserRepository
    {
        public IList<UserAccount> LoadAll(){var rows=new List<UserAccount>();using(var c=MySqlDatabase.Open())using(var q=new MySqlCommand("SELECT id,username,display_name,role,is_active,password_salt,password_hash,created_at FROM user_accounts",c))using(var r=q.ExecuteReader())while(r.Read())rows.Add(new UserAccount{Id=r.GetString(0),Username=r.GetString(1),DisplayName=r.GetString(2),Role=r.GetString(3),IsActive=r.GetBoolean(4),PasswordSalt=r.GetString(5),PasswordHash=r.GetString(6),CreatedAt=r.GetDateTime(7)});return rows;}
        public void SaveAll(IList<UserAccount> users)
        {
            using(var c=MySqlDatabase.Open())using(var tx=c.BeginTransaction())
            {
                var ids=new HashSet<string>(users.Select(x=>x.Id));var existing=new List<string>();using(var q=new MySqlCommand("SELECT id FROM user_accounts",c,tx))using(var r=q.ExecuteReader())while(r.Read())existing.Add(r.GetString(0));
                foreach(var id in existing.Where(x=>!ids.Contains(x)))using(var q=new MySqlCommand("DELETE FROM user_accounts WHERE id=@id",c,tx)){q.Parameters.AddWithValue("@id",id);q.ExecuteNonQuery();}
                foreach(var u in users)using(var q=new MySqlCommand("INSERT INTO user_accounts(id,username,display_name,role,is_active,password_salt,password_hash,created_at) VALUES(@id,@username,@name,@role,@active,@salt,@hash,@created) ON DUPLICATE KEY UPDATE username=VALUES(username),display_name=VALUES(display_name),role=VALUES(role),is_active=VALUES(is_active),password_salt=VALUES(password_salt),password_hash=VALUES(password_hash)",c,tx)){q.Parameters.AddWithValue("@id",u.Id);q.Parameters.AddWithValue("@username",u.Username);q.Parameters.AddWithValue("@name",u.DisplayName);q.Parameters.AddWithValue("@role",u.Role);q.Parameters.AddWithValue("@active",u.IsActive);q.Parameters.AddWithValue("@salt",u.PasswordSalt);q.Parameters.AddWithValue("@hash",u.PasswordHash);q.Parameters.AddWithValue("@created",u.CreatedAt);q.ExecuteNonQuery();}
                tx.Commit();
            }
        }
    }

    public sealed class MySqlBorrowerRepository : IBorrowerRepository
    {
        public IList<BorrowerProfile> LoadAll(){var rows=new List<BorrowerProfile>();using(var c=MySqlDatabase.Open())using(var q=new MySqlCommand("SELECT b.id,b.account_id,u.username,b.full_name,b.phone,b.email,b.address,b.identification_type,b.identification_number,(b.archived_at IS NOT NULL),b.created_at,b.archived_at FROM borrowers b LEFT JOIN user_accounts u ON u.id=b.account_id",c))using(var r=q.ExecuteReader())while(r.Read())rows.Add(new BorrowerProfile{Id=r.GetString(0),AccountId=r.IsDBNull(1)?null:r.GetString(1),AccountUsername=r.IsDBNull(2)?null:r.GetString(2),FullName=r.GetString(3),Phone=r.IsDBNull(4)?null:CustomerPrivacy.Reveal(r.GetString(0)+"/Phone",r.GetString(4)),Email=r.IsDBNull(5)?null:CustomerPrivacy.Reveal(r.GetString(0)+"/Email",r.GetString(5)),Address=r.IsDBNull(6)?null:CustomerPrivacy.Reveal(r.GetString(0)+"/Address",r.GetString(6)),IdentificationType=r.IsDBNull(7)?null:r.GetString(7),IdentificationNumber=r.IsDBNull(8)?null:CustomerPrivacy.Reveal(r.GetString(0)+"/IdentificationNumber",r.GetString(8)),IsArchived=r.GetBoolean(9),CreatedAt=r.GetDateTime(10),ArchivedAt=r.IsDBNull(11)?(DateTime?)null:r.GetDateTime(11)});return rows;}
        public void SaveAll(IList<BorrowerProfile> borrowers)
        {
            using(var c=MySqlDatabase.Open())
            using(var tx=c.BeginTransaction())
            {
                foreach(var b in borrowers)
                {
                    using(var q=new MySqlCommand("INSERT INTO borrowers(id,account_id,full_name,phone,email,address,identification_type,identification_number,created_at,archived_at) VALUES(@id,@account,@name,@phone,@email,@address,@idtype,@idnumber,@created,@archivedat) ON DUPLICATE KEY UPDATE account_id=VALUES(account_id),full_name=VALUES(full_name),phone=VALUES(phone),email=VALUES(email),address=VALUES(address),identification_type=VALUES(identification_type),identification_number=VALUES(identification_number),archived_at=VALUES(archived_at)",c,tx))
                    {
                        q.Parameters.AddWithValue("@id",b.Id);
                        q.Parameters.AddWithValue("@account",String.IsNullOrWhiteSpace(b.AccountId)?(object)DBNull.Value:b.AccountId);
                        q.Parameters.AddWithValue("@name",b.FullName);
                        q.Parameters.AddWithValue("@phone",CustomerPrivacy.Protect(b.Id+"/Phone", b.Phone));
                        q.Parameters.AddWithValue("@email",CustomerPrivacy.Protect(b.Id+"/Email", b.Email));
                        q.Parameters.AddWithValue("@address",CustomerPrivacy.Protect(b.Id+"/Address", b.Address));
                        q.Parameters.AddWithValue("@idtype",(object)b.IdentificationType??DBNull.Value);
                        q.Parameters.AddWithValue("@idnumber",CustomerPrivacy.Protect(b.Id+"/IdentificationNumber", b.IdentificationNumber));
                        q.Parameters.AddWithValue("@created",b.CreatedAt);
                        q.Parameters.AddWithValue("@archivedat",(object)b.ArchivedAt??DBNull.Value);
                        q.ExecuteNonQuery();
                    }
                }

                tx.Commit();
            }
        }
    }

    public sealed class MySqlLoanApplicationRepository : ILoanApplicationRepository
    {
        public IList<LoanApplication> LoadAll()
        {
            var rows = new List<LoanApplication>();
            using (var c = MySqlDatabase.Open())
            {
                using (var q = new MySqlCommand("SELECT id,reference,borrower_account_id,borrower_name,loan_product,requested_amount,purpose,term_months,desired_release_date,co_maker,collateral_notes,status,submitted_at,review_notes,profile_id,officer_id,loan_product_id FROM loan_application_details", c))
                using (var r = q.ExecuteReader())
                    while (r.Read())
                        rows.Add(new LoanApplication
                        {
                            Id = r.GetString(0), Reference = r.GetString(1), BorrowerAccountId = r.IsDBNull(2) ? null : r.GetString(2),
                            BorrowerName = r.GetString(3), LoanProduct = r.GetString(4), LoanProductId = r.GetString(16), RequestedAmount = r.GetDecimal(5),
                            Purpose = r.GetString(6), TermMonths = r.GetInt32(7), DesiredReleaseDate = r.GetDateTime(8),
                            CoMaker = r.IsDBNull(9) ? null : r.GetString(9), CollateralNotes = r.IsDBNull(10) ? null : r.GetString(10),
                            Status = r.GetString(11), SubmittedAt = r.GetDateTime(12), ProfileId = r.IsDBNull(14) ? null : r.GetString(14), OfficerId = r.IsDBNull(15) ? null : r.GetString(15), ReviewNotes = r.IsDBNull(13) ? null : r.GetString(13)
                        });

                foreach (var application in rows)
                {
                        using (var q = new MySqlCommand("SELECT document_name FROM loan_application_documents WHERE application_id=@id ORDER BY document_name", c))
                    {
                        q.Parameters.AddWithValue("@id", application.Id);
                        using (var r = q.ExecuteReader())
                            while (r.Read()) application.DocumentsProvided.Add(r.GetString(0));
                    }
                }
            }
            return rows;
        }

        public void SetDocumentVerification(string applicationId, string documentName, string status, string notes)
        {
            using (var c = MySqlDatabase.Open())
            using (var q = new MySqlCommand("INSERT INTO loan_application_document_reviews(application_id,document_name,verification_status,verification_notes,verified_at) VALUES(@id,@name,@status,@notes,NOW()) ON DUPLICATE KEY UPDATE verification_status=VALUES(verification_status),verification_notes=VALUES(verification_notes),verified_at=NOW()", c))
            {
                q.Parameters.AddWithValue("@status", status); q.Parameters.AddWithValue("@notes", (object)notes ?? DBNull.Value);
                q.Parameters.AddWithValue("@id", applicationId); q.Parameters.AddWithValue("@name", documentName);
                q.ExecuteNonQuery();
            }
        }
        public IList<string> GetStatusHistory(string applicationId)
        {
            var result = new List<string>();
            using (var c = MySqlDatabase.Open()) using (var q = new MySqlCommand("SELECT previous_status,new_status,changed_at,notes FROM loan_application_status_history WHERE application_id=@id ORDER BY changed_at", c))
            { q.Parameters.AddWithValue("@id", applicationId); using (var r = q.ExecuteReader()) while (r.Read()) result.Add(String.Format("{0:g}  {1} → {2}{3}", r.GetDateTime(2), r.IsDBNull(0) ? "New" : r.GetString(0), r.GetString(1), r.IsDBNull(3) ? "" : " — " + r.GetString(3))); }
            return result;
        }
        public IDictionary<string, string> GetDocumentVerification(string applicationId)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using (var c = MySqlDatabase.Open()) using (var q = new MySqlCommand("SELECT d.document_name,COALESCE(v.verification_status,'Pending') FROM loan_application_documents d LEFT JOIN loan_application_document_reviews v ON v.application_id=d.application_id AND v.document_name=d.document_name WHERE d.application_id=@id ORDER BY d.document_name", c))
            { q.Parameters.AddWithValue("@id", applicationId); using (var r = q.ExecuteReader()) while (r.Read()) result[r.GetString(0)] = r.GetString(1); }
            return result;
        }
        public IList<LoanDisbursement> GetDisbursements()
        {
            var rows = new List<LoanDisbursement>();
            using (var c = MySqlDatabase.Open())
            using (var q = new MySqlCommand("SELECT id,reference,application_id,(SELECT a.reference FROM loan_applications a WHERE a.id=loan_disbursements.application_id),borrower_name,loan_product,interest_type,principal,annual_interest_rate,service_charge,monthly_installment,total_payable,term_months,disbursed_at,recorded_by,calculation_method,daily_penalty_rate,grace_days FROM loan_disbursements ORDER BY disbursed_at DESC", c))
            using (var r = q.ExecuteReader())
                while (r.Read()) rows.Add(new LoanDisbursement
                {
                    Id = r.GetString(0), Reference = r.GetString(1), ApplicationId = r.GetString(2),
                    ApplicationReference = r.GetString(3), BorrowerName = r.GetString(4), LoanProduct = r.GetString(5), InterestType = r.GetString(6),
                    Principal = r.GetDecimal(7), AnnualInterestRate = r.GetDecimal(8), ServiceCharge = r.GetDecimal(9),
                    MonthlyInstallment = r.GetDecimal(10), TotalPayable = r.GetDecimal(11), TermMonths = r.GetInt32(12),
                    DisbursedAt = r.GetDateTime(13), RecordedBy = r.GetString(14), CalculationMethod = r.GetString(15), DailyPenaltyRate = r.IsDBNull(16) ? (decimal?)null : r.GetDecimal(16), GraceDays = r.GetInt32(17)
                });
            return rows;
        }
        public void RecordDisbursement(LoanDisbursement disbursement, string previousStatus, string notes)
        {
            using (var c = MySqlDatabase.Open())
            using (var tx = c.BeginTransaction())
            {
                string currentStatus;
                using (var q = new MySqlCommand("SELECT status FROM loan_applications WHERE id=@id FOR UPDATE", c, tx))
                {
                    q.Parameters.AddWithValue("@id", disbursement.ApplicationId);
                    var value = q.ExecuteScalar();
                    if (value == null || value == DBNull.Value) throw new InvalidOperationException("The loan application no longer exists.");
                    currentStatus = Convert.ToString(value);
                }
                if ((currentStatus != "Approved" && currentStatus != "Approved with Conditions") || currentStatus != previousStatus)
                    throw new InvalidOperationException("The application's approval changed. Refresh the disbursement list and prepare the release again.");
                using (var q = new MySqlCommand("INSERT INTO loan_disbursements(id,reference,application_id,borrower_name,loan_product,interest_type,principal,annual_interest_rate,service_charge,monthly_installment,total_payable,term_months,disbursed_at,recorded_by,calculation_method,daily_penalty_rate,grace_days) VALUES(@id,@reference,@application,@borrower,@product,@interesttype,@principal,@rate,@fee,@monthly,@total,@term,@date,@staff,@calc,@daily,@days)", c, tx))
                {
                    q.Parameters.AddWithValue("@id", disbursement.Id); q.Parameters.AddWithValue("@reference", disbursement.Reference);
                    q.Parameters.AddWithValue("@application", disbursement.ApplicationId);
                    q.Parameters.AddWithValue("@borrower", disbursement.BorrowerName); q.Parameters.AddWithValue("@product", disbursement.LoanProduct);
                    q.Parameters.AddWithValue("@daily", disbursement.DailyPenaltyRate);
                    q.Parameters.AddWithValue("@days", disbursement.GraceDays);
                    q.Parameters.AddWithValue("@calc", disbursement.CalculationMethod);
                    q.Parameters.AddWithValue("@interesttype", disbursement.InterestType);
                    q.Parameters.AddWithValue("@principal", disbursement.Principal); q.Parameters.AddWithValue("@rate", disbursement.AnnualInterestRate);
                    q.Parameters.AddWithValue("@fee", disbursement.ServiceCharge); q.Parameters.AddWithValue("@monthly", disbursement.MonthlyInstallment);
                    q.Parameters.AddWithValue("@total", disbursement.TotalPayable);
                    q.Parameters.AddWithValue("@term", disbursement.TermMonths); q.Parameters.AddWithValue("@date", disbursement.DisbursedAt);
                    q.Parameters.AddWithValue("@staff", disbursement.RecordedBy); q.ExecuteNonQuery();
                }
                using (var q = new MySqlCommand("UPDATE loan_applications SET status='Active' WHERE id=@id AND status=@previous", c, tx))
                {
                    q.Parameters.AddWithValue("@id", disbursement.ApplicationId); q.Parameters.AddWithValue("@previous", previousStatus);
                    if (q.ExecuteNonQuery() != 1) throw new InvalidOperationException("The application status changed before release could be saved.");
                }
                using (var q = new MySqlCommand("INSERT INTO loan_application_status_history(application_id,previous_status,new_status,changed_at,notes) VALUES(@id,@previous,'Active',NOW(),@notes)", c, tx))
                {
                    q.Parameters.AddWithValue("@id", disbursement.ApplicationId); q.Parameters.AddWithValue("@previous", previousStatus);
                    q.Parameters.AddWithValue("@notes", notes); q.ExecuteNonQuery();
                }
                var plan = LoanComputationService.Calculate(disbursement.Principal, disbursement.AnnualInterestRate,
                    0, disbursement.TermMonths, disbursement.CalculationMethod);
                MySqlPaymentRepository.InsertSchedule(c, tx, plan.Schedule.Select(row => new LoanInstallment
                {
                    Id = Guid.NewGuid().ToString("N"), LoanApplicationId = disbursement.ApplicationId,
                    InstallmentNumber = row.Installment, DueDate = disbursement.DisbursedAt.Date.AddMonths(row.Installment),
                    PrincipalDue = row.Principal, InterestDue = row.Interest,
                    ChargesDue = row.Installment == 1 ? disbursement.ServiceCharge : 0m
                }));
                tx.Commit();
            }
        }
        public void SaveAll(IList<LoanApplication> apps)
        {
            using(var c=MySqlDatabase.Open())
            using(var tx=c.BeginTransaction())
            {
                foreach(var a in apps)
                {
                    // Registration can precede the first visit to Customer Management.
                    if (a.ProfileId == null && !String.IsNullOrEmpty(a.BorrowerAccountId))
                    {
                        using (var ensure = new MySqlCommand(@"INSERT INTO borrowers(id,account_id,full_name,created_at)
                            SELECT @id,u.id,u.display_name,UTC_TIMESTAMP() FROM user_accounts u
                            WHERE u.id=@account AND u.role='Borrower' AND u.is_active=1
                            ON DUPLICATE KEY UPDATE account_id=VALUES(account_id)", c, tx))
                        {
                            ensure.Parameters.AddWithValue("@id", Guid.NewGuid().ToString("N"));
                            ensure.Parameters.AddWithValue("@account", a.BorrowerAccountId);
                            ensure.ExecuteNonQuery();
                        }
                    }
                    using (var lookup = new MySqlCommand(@"SELECT b.id,(b.archived_at IS NOT NULL),x.borrower_id
                        FROM borrowers b LEFT JOIN borrower_blacklist x ON x.borrower_id=b.id
                        WHERE (@profile IS NULL OR b.id=@profile) AND (b.account_id <=> @account) AND (@profile IS NOT NULL OR @account IS NOT NULL) FOR UPDATE", c, tx))
                    {
                        lookup.Parameters.AddWithValue("@profile",(object)a.ProfileId ?? DBNull.Value);
                        lookup.Parameters.AddWithValue("@account",(object)a.BorrowerAccountId ?? DBNull.Value);
                        using (var r = lookup.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                if (r.GetBoolean(1) || !r.IsDBNull(2))
                                    throw new InvalidOperationException("This borrower is not eligible for a new application. Contact the administrator.");
                                a.ProfileId = r.GetString(0);
                                if (r.Read()) throw new InvalidOperationException("Borrower identifiers do not match.");
                            }
                            else
                                throw new InvalidOperationException("Select a valid customer.");
                        }
                    }
                    using(var q=new MySqlCommand("INSERT INTO loan_applications(id,reference,name_at_submission,loan_product_id,requested_amount,purpose,term_months,desired_release_date,co_maker,collateral_notes,status,submitted_at,review_notes,profile_id) VALUES(@id,@ref,@name,@product,@amount,@purpose,@term,@release,@comaker,@collateral,@status,@submitted,@notes,@profile)",c,tx))
                    {
                        q.Parameters.AddWithValue("@id",a.Id);
                        q.Parameters.AddWithValue("@profile",(object)a.ProfileId ?? DBNull.Value);
                        q.Parameters.AddWithValue("@ref",a.Reference);
                        q.Parameters.AddWithValue("@name",a.BorrowerName);
                        q.Parameters.AddWithValue("@product",a.LoanProductId);
                        q.Parameters.AddWithValue("@amount",a.RequestedAmount);
                        q.Parameters.AddWithValue("@purpose",a.Purpose);
                        q.Parameters.AddWithValue("@term",a.TermMonths);
                        q.Parameters.AddWithValue("@release",a.DesiredReleaseDate.Date);
                        q.Parameters.AddWithValue("@comaker",(object)a.CoMaker??DBNull.Value);
                        q.Parameters.AddWithValue("@collateral",(object)a.CollateralNotes??DBNull.Value);
                        q.Parameters.AddWithValue("@status",a.Status);
                        q.Parameters.AddWithValue("@submitted",a.SubmittedAt);
                        q.Parameters.AddWithValue("@notes",(object)a.ReviewNotes??DBNull.Value);
                        q.ExecuteNonQuery();
                    }

                    using (var history = new MySqlCommand(@"INSERT INTO loan_application_status_history
                        (application_id,new_status,changed_at,notes) VALUES(@id,'Pending',NOW(),'Application submitted.')",c,tx))
                    {
                        history.Parameters.AddWithValue("@id", a.Id);
                        history.ExecuteNonQuery();
                    }
                    foreach(var document in a.DocumentsProvided ?? new List<string>())
                    {
                        using(var q=new MySqlCommand("INSERT IGNORE INTO loan_application_documents(application_id,document_name) VALUES(@id,@document)",c,tx))
                        {
                            q.Parameters.AddWithValue("@id",a.Id);
                            q.Parameters.AddWithValue("@document",document);
                            q.ExecuteNonQuery();
                        }
                    }
                }

                tx.Commit();
            }
        }
    }

    public sealed class MySqlPaymentRepository : IPaymentRepository
    {
        public IList<PaymentRecord> GetForBorrower(string accountId)
        {
            return Load("a.borrower_account_id=@owner", "@owner", accountId);
        }

        public IList<PaymentRecord> GetForApplication(string applicationId)
        {
            return Load("p.loan_application_id=@application", "@application", applicationId);
        }

        private static IList<PaymentRecord> Load(string filter, string parameter, string value)
        {
            var rows = new List<PaymentRecord>();
            var sql = "SELECT p.id,p.reference,p.loan_application_id,a.reference,a.borrower_name,p.amount,p.payment_method,p.paid_at,p.recorded_by,p.payment_type,COALESCE(x.interest_amount,0),COALESCE(x.principal_amount,0),COALESCE(x.penalty_amount,0),COALESCE(x.charges_amount,0) FROM loan_payments p JOIN loan_application_details a ON a.id=p.loan_application_id LEFT JOIN (SELECT payment_id,SUM(interest_amount) interest_amount,SUM(principal_amount) principal_amount,SUM(penalty_amount) penalty_amount,SUM(charges_amount) charges_amount FROM loan_payment_allocations GROUP BY payment_id) x ON x.payment_id=p.id WHERE " + filter + " ORDER BY p.paid_at DESC";
            using (var c = MySqlDatabase.Open())
            using (var q = new MySqlCommand(sql, c))
            {
                q.Parameters.AddWithValue(parameter, value);
                using (var r = q.ExecuteReader())
                    while (r.Read()) rows.Add(new PaymentRecord
                    {
                        Id = r.GetString(0), Reference = r.GetString(1), LoanApplicationId = r.GetString(2),
                        LoanReference = r.GetString(3), BorrowerName = r.GetString(4), Amount = r.GetDecimal(5),
                        Method = r.GetString(6), PaidAt = r.GetDateTime(7), RecordedBy = r.GetString(8), PaymentType = r.GetString(9),
                        InterestAllocated = r.GetDecimal(10), PrincipalAllocated = r.GetDecimal(11),
                        PenaltyAllocated = r.GetDecimal(12), ChargesAllocated = r.GetDecimal(13)
                    });
            }
            return rows;
        }

        public IList<LoanInstallment> GetSchedule(string applicationId)
        {
            var result = new List<LoanInstallment>();
            using (var c = MySqlDatabase.Open())
            using (var q = new MySqlCommand("SELECT id,loan_application_id,installment_no,due_date,principal_due,interest_due,penalty_due,charges_due,principal_paid,interest_paid,penalty_paid,charges_paid,status,carried_penalty FROM loan_installment_balances WHERE loan_application_id=@application ORDER BY installment_no", c))
            {
                q.Parameters.AddWithValue("@application", applicationId);
                using (var r = q.ExecuteReader()) while (r.Read()) result.Add(new LoanInstallment
                {
                    Id = r.GetString(0), LoanApplicationId = r.GetString(1), InstallmentNumber = r.GetInt32(2), DueDate = r.GetDateTime(3),
                    PrincipalDue = r.GetDecimal(4), InterestDue = r.GetDecimal(5), PenaltyDue = r.GetDecimal(6), ChargesDue = r.GetDecimal(7),
                    PrincipalPaid = r.GetDecimal(8), InterestPaid = r.GetDecimal(9), PenaltyPaid = r.GetDecimal(10), ChargesPaid = r.GetDecimal(11),
                    Status = r.GetString(12), CarriedPenalty = r.GetDecimal(13)
                });
            }
            if (result.Count > 0)
            {
                var byId = result.ToDictionary(i => i.Id);
                using (var c = MySqlDatabase.Open())
                using (var q = new MySqlCommand(@"SELECT x.installment_id,p.paid_at,
                    x.principal_amount+x.interest_amount+x.charges_amount
                    FROM loan_payment_allocations x JOIN loan_payments p ON p.id=x.payment_id
                    WHERE p.loan_application_id=@id", c))
                {
                    q.Parameters.AddWithValue("@id", applicationId);
                    using (var r = q.ExecuteReader()) while (r.Read())
                        byId[r.GetString(0)].Portions.Add(new PaymentPortion { Date = r.GetDateTime(1), Amount = r.GetDecimal(2) });
                }
            }
            return result;
        }

        public LoanDisbursement GetDisbursement(string applicationId)
        {
            using (var c = MySqlDatabase.Open())
            using (var q = new MySqlCommand("SELECT id,reference,application_id,(SELECT a.reference FROM loan_applications a WHERE a.id=loan_disbursements.application_id),borrower_name,loan_product,interest_type,principal,annual_interest_rate,service_charge,monthly_installment,total_payable,term_months,disbursed_at,recorded_by,calculation_method,daily_penalty_rate,grace_days FROM loan_disbursements WHERE application_id=@application LIMIT 1", c))
            {
                q.Parameters.AddWithValue("@application", applicationId);
                using (var r = q.ExecuteReader())
                    if (r.Read()) return new LoanDisbursement
                    {
                        Id = r.GetString(0), Reference = r.GetString(1), ApplicationId = r.GetString(2), ApplicationReference = r.GetString(3),
                        BorrowerName = r.GetString(4), LoanProduct = r.GetString(5), InterestType = r.GetString(6), Principal = r.GetDecimal(7),
                        AnnualInterestRate = r.GetDecimal(8), ServiceCharge = r.GetDecimal(9), MonthlyInstallment = r.GetDecimal(10),
                        TotalPayable = r.GetDecimal(11), TermMonths = r.GetInt32(12), DisbursedAt = r.GetDateTime(13), RecordedBy = r.GetString(14), CalculationMethod = r.GetString(15), DailyPenaltyRate = r.IsDBNull(16) ? (decimal?)null : r.GetDecimal(16), GraceDays = r.GetInt32(17)
                    };
            }
            return null;
        }

        internal static void InsertSchedule(MySqlConnection c, MySqlTransaction tx, IEnumerable<LoanInstallment> schedule)
        {
                foreach (var item in schedule)
                    using (var q = new MySqlCommand("INSERT IGNORE INTO loan_payment_schedule(id,loan_application_id,installment_no,due_date,principal_due,interest_due,penalty_due,charges_due) VALUES(@id,@application,@number,@date,@principal,@interest,0,@charges)", c, tx))
                    {
                        q.Parameters.AddWithValue("@id", item.Id); q.Parameters.AddWithValue("@application", item.LoanApplicationId);
                        q.Parameters.AddWithValue("@number", item.InstallmentNumber); q.Parameters.AddWithValue("@date", item.DueDate.Date);
                        q.Parameters.AddWithValue("@principal", item.PrincipalDue); q.Parameters.AddWithValue("@interest", item.InterestDue);
                        q.Parameters.AddWithValue("@charges", item.ChargesDue); q.ExecuteNonQuery();
                    }
        }

        public void CreateScheduleIfMissing(IList<LoanInstallment> schedule)
        {
            if (schedule == null || schedule.Count == 0) return;
            using (var c = MySqlDatabase.Open())
            using (var tx = c.BeginTransaction())
            {
                InsertSchedule(c, tx, schedule);
                tx.Commit();
            }
        }

        public void UpdateScheduleState(IList<LoanInstallment> schedule)
        {
            if (schedule.Count == 0) return;
            using (var c = MySqlDatabase.Open())
            using (var tx = c.BeginTransaction())
            {
                using (var q = new MySqlCommand("SELECT status FROM loan_applications WHERE id=@id FOR UPDATE", c, tx))
                {
                    q.Parameters.AddWithValue("@id", schedule[0].LoanApplicationId);
                    if (Convert.ToString(q.ExecuteScalar()) != "Active") return;
                }
                SaveScheduleState(c, tx, schedule, false);
                tx.Commit();
            }
        }

        private static void SaveScheduleState(MySqlConnection c, MySqlTransaction tx, IList<LoanInstallment> schedule, bool posting)
        {
            // All payment and deferral writers lock the application first. Check the
            // preview against the allocation ledger before changing any assessments.
            var items = schedule.ToDictionary(item => item.Id);
            var changes = new List<LoanInstallment>();
            using (var q = new MySqlCommand(@"SELECT s.id,s.due_date,s.penalty_due,
                COALESCE(x.principal_paid+x.interest_paid+x.charges_paid+x.penalty_paid,0)
                FROM loan_payment_schedule s LEFT JOIN installment_payments x ON x.installment_id=s.id
                WHERE s.loan_application_id=@application FOR UPDATE", c, tx))
            {
                q.Parameters.AddWithValue("@application", schedule[0].LoanApplicationId);
                using (var r = q.ExecuteReader())
                {
                    while (r.Read())
                    {
                        LoanInstallment item;
                        if (!items.TryGetValue(r.GetString(0), out item) || item.DueDate.Date != r.GetDateTime(1).Date
                            || item.TotalPaid != r.GetDecimal(3))
                        {
                            if (posting) throw new InvalidOperationException("Schedule changed. Reload the loan.");
                            return;
                        }
                        items.Remove(item.Id);
                        if (item.PenaltyDue != r.GetDecimal(2)) changes.Add(item);
                    }
                }
            }
            if (items.Count > 0)
            {
                if (posting) throw new InvalidOperationException("Refresh the installment schedule.");
                return;
            }
            foreach (var item in changes)
            {
                using (var q = new MySqlCommand("UPDATE loan_payment_schedule SET penalty_due=@penalty WHERE id=@id", c, tx))
                {
                    q.Parameters.AddWithValue("@penalty", item.PenaltyDue);
                    q.Parameters.AddWithValue("@id", item.Id);
                    q.ExecuteNonQuery();
                }
            }
        }

        public void Record(PaymentRecord payment, IList<PaymentAllocation> allocations, IList<LoanInstallment> schedule)
        {
            using (var c = MySqlDatabase.Open())
            using (var tx = c.BeginTransaction())
            {
                string status;
                using (var q = new MySqlCommand("SELECT status FROM loan_applications WHERE id=@application FOR UPDATE", c, tx))
                {
                    q.Parameters.AddWithValue("@application", payment.LoanApplicationId);
                    var result = q.ExecuteScalar();
                    if (result == null || result == DBNull.Value) throw new InvalidOperationException("The selected loan no longer exists.");
                    status = Convert.ToString(result);
                }
                if (status != "Active") throw new InvalidOperationException("Payments can only be posted to an active loan.");
                if (schedule.Count == 0 || schedule.Any(item => item.LoanApplicationId != payment.LoanApplicationId))
                    throw new InvalidOperationException("Refresh the installment schedule.");
                SaveScheduleState(c, tx, schedule, true);
                decimal currentBalance;
                using (var q = new MySqlCommand("SELECT COALESCE(SUM((principal_due-principal_paid)+(interest_due-interest_paid)+(penalty_due-penalty_paid)+(charges_due-charges_paid)),0) FROM loan_installment_balances WHERE loan_application_id=@application", c, tx))
                {
                    q.Parameters.AddWithValue("@application", payment.LoanApplicationId); currentBalance = Convert.ToDecimal(q.ExecuteScalar());
                }
                if (payment.Amount + payment.BalanceAfter != currentBalance || payment.Amount > currentBalance || Decimal.Round(allocations.Sum(a => a.Total), 2, MidpointRounding.AwayFromZero) != payment.Amount)
                    throw new InvalidOperationException("The loan schedule changed. Refresh the balance and prepare the payment again.");
                var receiptYear = DateTime.Today.Year;
                using (var q = new MySqlCommand("INSERT INTO loan_receipt_sequences(receipt_year,last_number) VALUES(@year,1) ON DUPLICATE KEY UPDATE last_number=last_number+1", c, tx))
                { q.Parameters.AddWithValue("@year", receiptYear); q.ExecuteNonQuery(); }
                using (var q = new MySqlCommand("SELECT last_number FROM loan_receipt_sequences WHERE receipt_year=@year FOR UPDATE", c, tx))
                {
                    q.Parameters.AddWithValue("@year", receiptYear);
                    payment.Reference = "OR-" + receiptYear + "-" + Convert.ToInt64(q.ExecuteScalar()).ToString("D6");
                }
                using (var q = new MySqlCommand("INSERT INTO loan_payments(id,reference,loan_application_id,amount,payment_method,paid_at,recorded_by,payment_type) VALUES(@id,@reference,@application,@amount,@method,@paid,@staff,@type)", c, tx))
                {
                    q.Parameters.AddWithValue("@id", payment.Id); q.Parameters.AddWithValue("@reference", payment.Reference);
                    q.Parameters.AddWithValue("@application", payment.LoanApplicationId); q.Parameters.AddWithValue("@amount", payment.Amount);
                    q.Parameters.AddWithValue("@type", payment.PaymentType);
                    q.Parameters.AddWithValue("@method", payment.Method); q.Parameters.AddWithValue("@paid", payment.PaidAt);
                    q.Parameters.AddWithValue("@staff", payment.RecordedBy); q.ExecuteNonQuery();
                }
                foreach (var allocation in allocations)
                {
                    using (var q = new MySqlCommand(@"SELECT COUNT(*) FROM loan_installment_balances
                        WHERE id=@installment AND loan_application_id=@application
                        AND interest_paid+@interest<=interest_due AND principal_paid+@principal<=principal_due
                        AND penalty_paid+@penalty<=penalty_due AND charges_paid+@charges<=charges_due", c, tx))
                    {
                        q.Parameters.AddWithValue("@interest", allocation.Interest); q.Parameters.AddWithValue("@principal", allocation.Principal);
                        q.Parameters.AddWithValue("@penalty", allocation.Penalty); q.Parameters.AddWithValue("@charges", allocation.Charges);
                        q.Parameters.AddWithValue("@installment", allocation.InstallmentId); q.Parameters.AddWithValue("@application", payment.LoanApplicationId);
                        if (Convert.ToInt32(q.ExecuteScalar()) != 1) throw new InvalidOperationException("The payment schedule changed while posting. Refresh and try again.");
                    }
                    using (var q = new MySqlCommand("INSERT INTO loan_payment_allocations(payment_id,installment_id,interest_amount,principal_amount,penalty_amount,charges_amount) VALUES(@payment,@installment,@interest,@principal,@penalty,@charges)", c, tx))
                    {
                        q.Parameters.AddWithValue("@payment", payment.Id); q.Parameters.AddWithValue("@installment", allocation.InstallmentId);
                        q.Parameters.AddWithValue("@interest", allocation.Interest); q.Parameters.AddWithValue("@principal", allocation.Principal);
                        q.Parameters.AddWithValue("@penalty", allocation.Penalty); q.Parameters.AddWithValue("@charges", allocation.Charges); q.ExecuteNonQuery();
                    }
                }
                decimal remainingAfterPayment;
                using (var q = new MySqlCommand("SELECT COALESCE(SUM((principal_due-principal_paid)+(interest_due-interest_paid)+(penalty_due-penalty_paid)+(charges_due-charges_paid)),0) FROM loan_installment_balances WHERE loan_application_id=@application", c, tx))
                {
                    q.Parameters.AddWithValue("@application", payment.LoanApplicationId); remainingAfterPayment = Convert.ToDecimal(q.ExecuteScalar());
                }
                if (remainingAfterPayment <= 0m)
                {
                    using (var q = new MySqlCommand("UPDATE loan_applications SET status='Paid' WHERE id=@application AND status='Active'", c, tx))
                    { q.Parameters.AddWithValue("@application", payment.LoanApplicationId); q.ExecuteNonQuery(); }
                    using (var q = new MySqlCommand("INSERT INTO loan_application_status_history(application_id,previous_status,new_status,changed_at,notes) VALUES(@application,'Active','Paid',NOW(),@notes)", c, tx))
                    {
                        q.Parameters.AddWithValue("@application", payment.LoanApplicationId); q.Parameters.AddWithValue("@notes", "Loan balance settled by receipt " + payment.Reference + "."); q.ExecuteNonQuery();
                    }
                }
                tx.Commit();
            }
        }
    }

    public sealed class MySqlLoanProductRepository : ILoanProductRepository
    {
        public IList<LoanProduct> LoadAll(){var rows=new Dictionary<string,LoanProduct>();using(var c=MySqlDatabase.Open())using(var q=new MySqlCommand("SELECT id,name,interest_type,annual_interest_rate,processing_fee,minimum_amount,maximum_amount,collateral_required,grace_period_days,late_penalty_rate,is_active,calculation_method FROM loan_products",c))using(var r=q.ExecuteReader())while(r.Read())rows.Add(r.GetString(0),new LoanProduct{Id=r.GetString(0),Name=r.GetString(1),InterestType=r.GetString(2),AnnualInterestRate=r.GetDecimal(3),ProcessingFee=r.GetDecimal(4),MinimumAmount=r.GetDecimal(5),MaximumAmount=r.GetDecimal(6),CollateralRequired=r.GetBoolean(7),GracePeriodDays=r.GetInt32(8),LatePenaltyRate=r.GetDecimal(9),IsActive=r.GetBoolean(10),CalculationMethod=r.GetString(11)});using(var c=MySqlDatabase.Open())foreach(var p in rows.Values){using(var q=new MySqlCommand("SELECT term_months FROM loan_product_terms WHERE product_id=@id ORDER BY term_months",c)){q.Parameters.AddWithValue("@id",p.Id);using(var r=q.ExecuteReader())while(r.Read())p.TermsMonths.Add(r.GetInt32(0));}using(var q=new MySqlCommand("SELECT document_name FROM loan_product_documents WHERE product_id=@id ORDER BY document_name",c)){q.Parameters.AddWithValue("@id",p.Id);using(var r=q.ExecuteReader())while(r.Read())p.RequiredDocuments.Add(r.GetString(0));}}return rows.Values.ToList();}
        public void SaveAll(IList<LoanProduct> products)
        {
            using(var c=MySqlDatabase.Open())
            using(var tx=c.BeginTransaction())
            {
                foreach(var p in products)
                {
                    using(var find=new MySqlCommand("SELECT id FROM loan_products WHERE name=@name AND id<>@id LIMIT 1",c,tx))
                    {
                        find.Parameters.AddWithValue("@name",p.Name);
                        find.Parameters.AddWithValue("@id",p.Id);
                        var existing=find.ExecuteScalar();
                        if (existing != null && existing != DBNull.Value)
                            throw new InvalidOperationException("Another product already uses this name. Refresh the product list.");
                    }
                    using(var q=new MySqlCommand("INSERT INTO loan_products(id,name,interest_type,annual_interest_rate,processing_fee,minimum_amount,maximum_amount,collateral_required,grace_period_days,late_penalty_rate,is_active,calculation_method) VALUES(@id,@name,@type,@rate,@fee,@min,@max,@collateral,@grace,@penalty,@active,@calc) ON DUPLICATE KEY UPDATE calculation_method=VALUES(calculation_method), name=VALUES(name),interest_type=VALUES(interest_type),annual_interest_rate=VALUES(annual_interest_rate),processing_fee=VALUES(processing_fee),minimum_amount=VALUES(minimum_amount),maximum_amount=VALUES(maximum_amount),collateral_required=VALUES(collateral_required),grace_period_days=VALUES(grace_period_days),late_penalty_rate=VALUES(late_penalty_rate),is_active=VALUES(is_active)",c,tx))
                    {
                        q.Parameters.AddWithValue("@id",p.Id);
                        q.Parameters.AddWithValue("@name",p.Name);
                        q.Parameters.AddWithValue("@type",p.InterestType);
                        q.Parameters.AddWithValue("@calc",p.CalculationMethod);
                        q.Parameters.AddWithValue("@rate",p.AnnualInterestRate);
                        q.Parameters.AddWithValue("@fee",p.ProcessingFee);
                        q.Parameters.AddWithValue("@min",p.MinimumAmount);
                        q.Parameters.AddWithValue("@max",p.MaximumAmount);
                        q.Parameters.AddWithValue("@collateral",p.CollateralRequired);
                        q.Parameters.AddWithValue("@grace",p.GracePeriodDays);
                        q.Parameters.AddWithValue("@penalty",p.LatePenaltyRate);
                        q.Parameters.AddWithValue("@active",p.IsActive);
                        q.ExecuteNonQuery();
                    }
                    foreach(var table in new[]{"loan_product_terms","loan_product_documents"})
                    {
                        using(var q=new MySqlCommand("DELETE FROM "+table+" WHERE product_id=@id",c,tx))
                        {
                            q.Parameters.AddWithValue("@id",p.Id);
                            q.ExecuteNonQuery();
                        }
                    }
                    foreach(var term in p.TermsMonths)
                    {
                        using(var q=new MySqlCommand("INSERT INTO loan_product_terms(product_id,term_months) VALUES(@id,@term)",c,tx))
                        {
                            q.Parameters.AddWithValue("@id",p.Id);
                            q.Parameters.AddWithValue("@term",term);
                            q.ExecuteNonQuery();
                        }
                    }
                    foreach(var doc in p.RequiredDocuments)
                    {
                        using(var q=new MySqlCommand("INSERT INTO loan_product_documents(product_id,document_name) VALUES(@id,@doc)",c,tx))
                        {
                            q.Parameters.AddWithValue("@id",p.Id);
                            q.Parameters.AddWithValue("@doc",doc);
                            q.ExecuteNonQuery();
                        }
                    }
                }

                tx.Commit();
            }
        }
    }
}
