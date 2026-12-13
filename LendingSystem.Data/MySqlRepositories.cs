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
        public IList<BorrowerProfile> LoadAll(){var rows=new List<BorrowerProfile>();using(var c=MySqlDatabase.Open())using(var q=new MySqlCommand("SELECT id,account_id,account_username,full_name,phone,email,address,identification_type,identification_number,is_archived,created_at,archived_at FROM borrowers",c))using(var r=q.ExecuteReader())while(r.Read())rows.Add(new BorrowerProfile{Id=r.GetString(0),AccountId=r.IsDBNull(1)?null:r.GetString(1),AccountUsername=r.IsDBNull(2)?null:r.GetString(2),FullName=r.GetString(3),Phone=r.IsDBNull(4)?null:r.GetString(4),Email=r.IsDBNull(5)?null:r.GetString(5),Address=r.IsDBNull(6)?null:r.GetString(6),IdentificationType=r.IsDBNull(7)?null:r.GetString(7),IdentificationNumber=r.IsDBNull(8)?null:r.GetString(8),IsArchived=r.GetBoolean(9),CreatedAt=r.GetDateTime(10),ArchivedAt=r.IsDBNull(11)?(DateTime?)null:r.GetDateTime(11)});return rows;}
        public void SaveAll(IList<BorrowerProfile> borrowers)
        {
            using(var c=MySqlDatabase.Open())
            using(var tx=c.BeginTransaction())
            {
                foreach(var b in borrowers)
                {
                    using(var q=new MySqlCommand("INSERT INTO borrowers(id,account_id,account_username,full_name,phone,email,address,identification_type,identification_number,is_archived,created_at,archived_at) VALUES(@id,@account,@username,@name,@phone,@email,@address,@idtype,@idnumber,@archived,@created,@archivedat) ON DUPLICATE KEY UPDATE account_id=VALUES(account_id),account_username=VALUES(account_username),full_name=VALUES(full_name),phone=VALUES(phone),email=VALUES(email),address=VALUES(address),identification_type=VALUES(identification_type),identification_number=VALUES(identification_number),is_archived=VALUES(is_archived),archived_at=VALUES(archived_at)",c,tx))
                    {
                        q.Parameters.AddWithValue("@id",b.Id);
                        q.Parameters.AddWithValue("@account",String.IsNullOrWhiteSpace(b.AccountId)?(object)DBNull.Value:b.AccountId);
                        q.Parameters.AddWithValue("@username",(object)b.AccountUsername??DBNull.Value);
                        q.Parameters.AddWithValue("@name",b.FullName);
                        q.Parameters.AddWithValue("@phone",(object)b.Phone??DBNull.Value);
                        q.Parameters.AddWithValue("@email",(object)b.Email??DBNull.Value);
                        q.Parameters.AddWithValue("@address",(object)b.Address??DBNull.Value);
                        q.Parameters.AddWithValue("@idtype",(object)b.IdentificationType??DBNull.Value);
                        q.Parameters.AddWithValue("@idnumber",(object)b.IdentificationNumber??DBNull.Value);
                        q.Parameters.AddWithValue("@archived",b.IsArchived);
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
                using (var q = new MySqlCommand("SELECT id,reference,borrower_account_id,borrower_name,loan_product,requested_amount,purpose,term_months,desired_release_date,co_maker,collateral_notes,status,submitted_at,review_notes FROM loan_applications", c))
                using (var r = q.ExecuteReader())
                    while (r.Read())
                        rows.Add(new LoanApplication
                        {
                            Id = r.GetString(0), Reference = r.GetString(1), BorrowerAccountId = r.IsDBNull(2) ? null : r.GetString(2),
                            BorrowerName = r.GetString(3), LoanProduct = r.GetString(4), RequestedAmount = r.GetDecimal(5),
                            Purpose = r.GetString(6), TermMonths = r.GetInt32(7), DesiredReleaseDate = r.GetDateTime(8),
                            CoMaker = r.IsDBNull(9) ? null : r.GetString(9), CollateralNotes = r.IsDBNull(10) ? null : r.GetString(10),
                            Status = r.GetString(11), SubmittedAt = r.GetDateTime(12), ReviewNotes = r.IsDBNull(13) ? null : r.GetString(13)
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
        public void AddStatusHistory(string applicationId, string previousStatus, string newStatus, string notes)
        {
            using (var c = MySqlDatabase.Open()) using (var q = new MySqlCommand("INSERT INTO loan_application_status_history(application_id,previous_status,new_status,changed_at,notes) VALUES(@id,@previous,@next,NOW(),@notes)", c))
            { q.Parameters.AddWithValue("@id", applicationId); q.Parameters.AddWithValue("@previous", (object)previousStatus ?? DBNull.Value); q.Parameters.AddWithValue("@next", newStatus); q.Parameters.AddWithValue("@notes", (object)notes ?? DBNull.Value); q.ExecuteNonQuery(); }
        }
        public IList<LoanDisbursement> GetDisbursements()
        {
            var rows = new List<LoanDisbursement>();
            using (var c = MySqlDatabase.Open())
            using (var q = new MySqlCommand("SELECT id,reference,application_id,application_reference,borrower_name,loan_product,interest_type,principal,annual_interest_rate,service_charge,monthly_installment,total_payable,term_months,disbursed_at,recorded_by FROM loan_disbursements ORDER BY disbursed_at DESC", c))
            using (var r = q.ExecuteReader())
                while (r.Read()) rows.Add(new LoanDisbursement
                {
                    Id = r.GetString(0), Reference = r.GetString(1), ApplicationId = r.GetString(2),
                    ApplicationReference = r.GetString(3), BorrowerName = r.GetString(4), LoanProduct = r.GetString(5), InterestType = r.GetString(6),
                    Principal = r.GetDecimal(7), AnnualInterestRate = r.GetDecimal(8), ServiceCharge = r.GetDecimal(9),
                    MonthlyInstallment = r.GetDecimal(10), TotalPayable = r.GetDecimal(11), TermMonths = r.GetInt32(12),
                    DisbursedAt = r.GetDateTime(13), RecordedBy = r.GetString(14)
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
                using (var q = new MySqlCommand("INSERT INTO loan_disbursements(id,reference,application_id,application_reference,borrower_name,loan_product,interest_type,principal,annual_interest_rate,service_charge,monthly_installment,total_payable,term_months,disbursed_at,recorded_by) VALUES(@id,@reference,@application,@appref,@borrower,@product,@interesttype,@principal,@rate,@fee,@monthly,@total,@term,@date,@staff)", c, tx))
                {
                    q.Parameters.AddWithValue("@id", disbursement.Id); q.Parameters.AddWithValue("@reference", disbursement.Reference);
                    q.Parameters.AddWithValue("@application", disbursement.ApplicationId); q.Parameters.AddWithValue("@appref", disbursement.ApplicationReference);
                    q.Parameters.AddWithValue("@borrower", disbursement.BorrowerName); q.Parameters.AddWithValue("@product", disbursement.LoanProduct);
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
                    using(var q=new MySqlCommand("INSERT INTO loan_applications(id,reference,borrower_account_id,borrower_name,loan_product,requested_amount,purpose,term_months,desired_release_date,co_maker,collateral_notes,status,submitted_at,review_notes) VALUES(@id,@ref,@account,@name,@product,@amount,@purpose,@term,@release,@comaker,@collateral,@status,@submitted,@notes) ON DUPLICATE KEY UPDATE status=VALUES(status),review_notes=VALUES(review_notes)",c,tx))
                    {
                        q.Parameters.AddWithValue("@id",a.Id);
                        q.Parameters.AddWithValue("@ref",a.Reference);
                        q.Parameters.AddWithValue("@account",String.IsNullOrWhiteSpace(a.BorrowerAccountId)?(object)DBNull.Value:a.BorrowerAccountId);
                        q.Parameters.AddWithValue("@name",a.BorrowerName);
                        q.Parameters.AddWithValue("@product",a.LoanProduct);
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
            var sql = "SELECT p.id,p.reference,p.loan_application_id,a.reference,a.borrower_name,p.amount,p.payment_method,p.paid_at,p.recorded_by FROM loan_payments p JOIN loan_applications a ON a.id=p.loan_application_id WHERE " + filter + " ORDER BY p.paid_at DESC";
            using (var c = MySqlDatabase.Open())
            using (var q = new MySqlCommand(sql, c))
            {
                q.Parameters.AddWithValue(parameter, value);
                using (var r = q.ExecuteReader())
                    while (r.Read()) rows.Add(new PaymentRecord
                    {
                        Id = r.GetString(0), Reference = r.GetString(1), LoanApplicationId = r.GetString(2),
                        LoanReference = r.GetString(3), BorrowerName = r.GetString(4), Amount = r.GetDecimal(5),
                        Method = r.GetString(6), PaidAt = r.GetDateTime(7), RecordedBy = r.GetString(8)
                    });
            }
            return rows;
        }

        public decimal GetTotalPaid(string applicationId)
        {
            using (var c = MySqlDatabase.Open())
            using (var q = new MySqlCommand("SELECT COALESCE(SUM(amount),0) FROM loan_payments WHERE loan_application_id=@application", c))
            {
                q.Parameters.AddWithValue("@application", applicationId);
                return Convert.ToDecimal(q.ExecuteScalar());
            }
        }

        public decimal GetLoanTotalPayable(string applicationId, decimal calculatedFallback)
        {
            using (var c = MySqlDatabase.Open())
            using (var q = new MySqlCommand("SELECT total_payable FROM loan_disbursements WHERE application_id=@application LIMIT 1", c))
            {
                q.Parameters.AddWithValue("@application", applicationId);
                var value = q.ExecuteScalar();
                return value == null || value == DBNull.Value ? calculatedFallback : Convert.ToDecimal(value);
            }
        }

        public void Record(PaymentRecord payment, decimal totalPayable)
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
                decimal alreadyPaid;
                using (var q = new MySqlCommand("SELECT COALESCE(SUM(amount),0) FROM loan_payments WHERE loan_application_id=@application", c, tx))
                {
                    q.Parameters.AddWithValue("@application", payment.LoanApplicationId);
                    alreadyPaid = Convert.ToDecimal(q.ExecuteScalar());
                }
                if (payment.Amount > totalPayable - alreadyPaid)
                    throw new InvalidOperationException("The remaining balance changed. Refresh the payment and enter an amount no greater than " + Math.Max(0m, totalPayable - alreadyPaid).ToString("C2") + ".");
                using (var q = new MySqlCommand("INSERT INTO loan_payments(id,reference,loan_application_id,amount,payment_method,paid_at,recorded_by) VALUES(@id,@reference,@application,@amount,@method,@paid,@staff)", c, tx))
                {
                    q.Parameters.AddWithValue("@id", payment.Id); q.Parameters.AddWithValue("@reference", payment.Reference);
                    q.Parameters.AddWithValue("@application", payment.LoanApplicationId); q.Parameters.AddWithValue("@amount", payment.Amount);
                    q.Parameters.AddWithValue("@method", payment.Method); q.Parameters.AddWithValue("@paid", payment.PaidAt);
                    q.Parameters.AddWithValue("@staff", payment.RecordedBy); q.ExecuteNonQuery();
                }
                tx.Commit();
            }
        }
    }

    public sealed class MySqlLoanProductRepository : ILoanProductRepository
    {
        public IList<LoanProduct> LoadAll(){var rows=new Dictionary<string,LoanProduct>();using(var c=MySqlDatabase.Open())using(var q=new MySqlCommand("SELECT id,name,interest_type,annual_interest_rate,processing_fee,minimum_amount,maximum_amount,collateral_required,grace_period_days,late_penalty_rate,is_active FROM loan_products",c))using(var r=q.ExecuteReader())while(r.Read())rows.Add(r.GetString(0),new LoanProduct{Id=r.GetString(0),Name=r.GetString(1),InterestType=r.GetString(2),AnnualInterestRate=r.GetDecimal(3),ProcessingFee=r.GetDecimal(4),MinimumAmount=r.GetDecimal(5),MaximumAmount=r.GetDecimal(6),CollateralRequired=r.GetBoolean(7),GracePeriodDays=r.GetInt32(8),LatePenaltyRate=r.GetDecimal(9),IsActive=r.GetBoolean(10)});using(var c=MySqlDatabase.Open())foreach(var p in rows.Values){using(var q=new MySqlCommand("SELECT term_months FROM loan_product_terms WHERE product_id=@id ORDER BY term_months",c)){q.Parameters.AddWithValue("@id",p.Id);using(var r=q.ExecuteReader())while(r.Read())p.TermsMonths.Add(r.GetInt32(0));}using(var q=new MySqlCommand("SELECT document_name FROM loan_product_documents WHERE product_id=@id ORDER BY document_name",c)){q.Parameters.AddWithValue("@id",p.Id);using(var r=q.ExecuteReader())while(r.Read())p.RequiredDocuments.Add(r.GetString(0));}}return rows.Values.ToList();}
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
                        if(existing!=null&&existing!=System.DBNull.Value)p.Id=System.Convert.ToString(existing);
                    }
                    using(var q=new MySqlCommand("INSERT INTO loan_products(id,name,interest_type,annual_interest_rate,processing_fee,minimum_amount,maximum_amount,collateral_required,grace_period_days,late_penalty_rate,is_active) VALUES(@id,@name,@type,@rate,@fee,@min,@max,@collateral,@grace,@penalty,@active) ON DUPLICATE KEY UPDATE name=VALUES(name),interest_type=VALUES(interest_type),annual_interest_rate=VALUES(annual_interest_rate),processing_fee=VALUES(processing_fee),minimum_amount=VALUES(minimum_amount),maximum_amount=VALUES(maximum_amount),collateral_required=VALUES(collateral_required),grace_period_days=VALUES(grace_period_days),late_penalty_rate=VALUES(late_penalty_rate),is_active=VALUES(is_active)",c,tx))
                    {
                        q.Parameters.AddWithValue("@id",p.Id);
                        q.Parameters.AddWithValue("@name",p.Name);
                        q.Parameters.AddWithValue("@type",p.InterestType);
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
