using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace LendingSystem.Data
{
    public static class Reports
    {
        private static readonly Dictionary<string,string> Queries = new Dictionary<string,string>
        {
            { "Active loans", @"SELECT a.reference Loan,a.borrower_name Customer,a.loan_product Product,d.disbursed_at Released,COALESCE(s.maturity,DATE_ADD(d.disbursed_at,INTERVAL d.term_months MONTH)) Maturity,d.principal-IFNULL(s.paid,0) Principal
                FROM loan_disbursements d
                JOIN loan_application_details a ON a.id=d.application_id
                LEFT JOIN (SELECT loan_application_id,SUM(principal_paid) paid,MIN(CASE WHEN principal_due+interest_due+charges_due+penalty_due>principal_paid+interest_paid+charges_paid+penalty_paid THEN due_date END) oldest,MAX(due_date) maturity
                FROM loan_installment_balances
                GROUP BY loan_application_id) s ON s.loan_application_id=a.id
                LEFT JOIN loan_products l ON l.id=a.loan_product_id
                WHERE a.status='Active'" },
            { "Released loans", @"SELECT a.reference Loan,a.borrower_name Customer,a.loan_product Product,d.disbursed_at Released,d.principal Principal
                FROM loan_disbursements d
                JOIN loan_application_details a ON a.id=d.application_id
                LEFT JOIN (SELECT loan_application_id,SUM(principal_paid) paid,MIN(CASE WHEN principal_due+interest_due+charges_due+penalty_due>principal_paid+interest_paid+charges_paid+penalty_paid THEN due_date END) oldest,MAX(due_date) maturity
                FROM loan_installment_balances
                GROUP BY loan_application_id) s ON s.loan_application_id=a.id
                LEFT JOIN loan_products l ON l.id=a.loan_product_id
                WHERE d.disbursed_at>=@start AND d.disbursed_at<@end
                ORDER BY Released" },
            { "Matured loans", @"SELECT a.reference Loan,a.borrower_name Customer,a.loan_product Product,COALESCE(s.maturity,DATE_ADD(d.disbursed_at,INTERVAL d.term_months MONTH)) Maturity,a.status Status,d.principal-IFNULL(s.paid,0) Principal
                FROM loan_disbursements d
                JOIN loan_application_details a ON a.id=d.application_id
                LEFT JOIN (SELECT loan_application_id,SUM(principal_paid) paid,MIN(CASE WHEN principal_due+interest_due+charges_due+penalty_due>principal_paid+interest_paid+charges_paid+penalty_paid THEN due_date END) oldest,MAX(due_date) maturity
                FROM loan_installment_balances
                GROUP BY loan_application_id) s ON s.loan_application_id=a.id
                LEFT JOIN loan_products l ON l.id=a.loan_product_id
                WHERE DATE(COALESCE(s.maturity,DATE_ADD(d.disbursed_at,INTERVAL d.term_months MONTH)))<=CURDATE() AND (a.status='Active' OR EXISTS(SELECT 1
                FROM loan_payments p
                WHERE p.loan_application_id=a.id AND DATE(p.paid_at)>=DATE(COALESCE(s.maturity,DATE_ADD(d.disbursed_at,INTERVAL d.term_months MONTH)))))" },
            { "Pre-terminated loans", @"SELECT a.reference Loan,a.borrower_name Customer,a.loan_product Product,COALESCE(s.maturity,DATE_ADD(d.disbursed_at,INTERVAL d.term_months MONTH)) Maturity,(SELECT MAX(p.paid_at)
                FROM loan_payments p
                WHERE p.loan_application_id=a.id) Settled
                FROM loan_disbursements d
                JOIN loan_application_details a ON a.id=d.application_id
                LEFT JOIN (SELECT loan_application_id,SUM(principal_paid) paid,MIN(CASE WHEN principal_due+interest_due+charges_due+penalty_due>principal_paid+interest_paid+charges_paid+penalty_paid THEN due_date END) oldest,MAX(due_date) maturity
                FROM loan_installment_balances
                GROUP BY loan_application_id) s ON s.loan_application_id=a.id
                LEFT JOIN loan_products l ON l.id=a.loan_product_id
                WHERE a.status='Paid' HAVING DATE(Settled)<DATE(Maturity)" },
            { "Loan aging", @"SELECT a.reference Loan,a.borrower_name Customer,a.loan_product Product,s.oldest `Next unpaid`,GREATEST(0,DATEDIFF(CURDATE(),s.oldest)-IF(d.daily_penalty_rate IS NULL,IFNULL(l.grace_period_days,0),d.grace_days)) `Days beyond grace`,d.principal-IFNULL(s.paid,0) Principal
                FROM loan_disbursements d
                JOIN loan_application_details a ON a.id=d.application_id
                LEFT JOIN (SELECT loan_application_id,SUM(principal_paid) paid,MIN(CASE WHEN principal_due+interest_due+charges_due+penalty_due>principal_paid+interest_paid+charges_paid+penalty_paid THEN due_date END) oldest,MAX(due_date) maturity
                FROM loan_installment_balances
                GROUP BY loan_application_id) s ON s.loan_application_id=a.id
                LEFT JOIN loan_products l ON l.id=a.loan_product_id
                WHERE a.status='Active'
                ORDER BY 5 DESC" },
            { "Daily collections", @"SELECT DATE(p.paid_at) DayCollected,p.recorded_by Cashier,p.payment_method Method,COUNT(*) Receipts,SUM(p.amount) Collected
                FROM loan_payments p
                JOIN loan_application_details a ON a.id=p.loan_application_id
                WHERE p.paid_at>=@start AND p.paid_at<@end
                GROUP BY 1,2,3
                ORDER BY 1" },
            { "Payment history by customer", @"SELECT a.borrower_name Customer,a.profile_id Profile,a.reference Loan,p.reference Receipt,p.paid_at Paid,p.amount Collected
                FROM loan_payments p
                JOIN loan_application_details a ON a.id=p.loan_application_id
                ORDER BY Paid DESC" },
            { "Expected vs actual", @"SELECT (SELECT COALESCE(SUM(principal_due+interest_due+charges_due),0)
                FROM loan_installment_balances
                WHERE due_date>=@start AND due_date<@end) Expected,(SELECT COALESCE(SUM(amount),0)
                FROM loan_payments
                WHERE paid_at>=@start AND paid_at<@end) Collected" },
            { "Overdue accounts", @"SELECT a.reference Loan,a.borrower_name Customer,a.loan_product Product,s.oldest DueDate,GREATEST(0,DATEDIFF(CURDATE(),s.oldest)-IF(d.daily_penalty_rate IS NULL,IFNULL(l.grace_period_days,0),d.grace_days)) `Days beyond grace`,d.principal-IFNULL(s.paid,0) Principal
                FROM loan_disbursements d
                JOIN loan_application_details a ON a.id=d.application_id
                LEFT JOIN (SELECT loan_application_id,SUM(principal_paid) paid,MIN(CASE WHEN principal_due+interest_due+charges_due+penalty_due>principal_paid+interest_paid+charges_paid+penalty_paid THEN due_date END) oldest,MAX(due_date) maturity
                FROM loan_installment_balances
                GROUP BY loan_application_id) s ON s.loan_application_id=a.id
                LEFT JOIN loan_products l ON l.id=a.loan_product_id
                WHERE a.status='Active' AND GREATEST(0,DATEDIFF(CURDATE(),s.oldest)-IF(d.daily_penalty_rate IS NULL,IFNULL(l.grace_period_days,0),d.grace_days))>0" },
            { "Outstanding principal", @"SELECT a.reference Loan,a.borrower_name Customer,a.loan_product Product,d.principal-IFNULL(s.paid,0) Principal
                FROM loan_disbursements d
                JOIN loan_application_details a ON a.id=d.application_id
                LEFT JOIN (SELECT loan_application_id,SUM(principal_paid) paid,MIN(CASE WHEN principal_due+interest_due+charges_due+penalty_due>principal_paid+interest_paid+charges_paid+penalty_paid THEN due_date END) oldest,MAX(due_date) maturity
                FROM loan_installment_balances
                GROUP BY loan_application_id) s ON s.loan_application_id=a.id
                LEFT JOIN loan_products l ON l.id=a.loan_product_id
                WHERE a.status='Active'" },
            { "Portfolio at risk (PAR30)", @"SELECT SUM(d.principal-IFNULL(s.paid,0)) Principal,SUM(IF(GREATEST(0,DATEDIFF(CURDATE(),s.oldest)-IF(d.daily_penalty_rate IS NULL,IFNULL(l.grace_period_days,0),d.grace_days))>30,d.principal-IFNULL(s.paid,0),0)) AtRisk,ROUND(100*SUM(IF(GREATEST(0,DATEDIFF(CURDATE(),s.oldest)-IF(d.daily_penalty_rate IS NULL,IFNULL(l.grace_period_days,0),d.grace_days))>30,d.principal-IFNULL(s.paid,0),0))/NULLIF(SUM(d.principal-IFNULL(s.paid,0)),0),2) `PAR30 %`
                FROM loan_disbursements d
                JOIN loan_application_details a ON a.id=d.application_id
                LEFT JOIN (SELECT loan_application_id,SUM(principal_paid) paid,MIN(CASE WHEN principal_due+interest_due+charges_due+penalty_due>principal_paid+interest_paid+charges_paid+penalty_paid THEN due_date END) oldest,MAX(due_date) maturity
                FROM loan_installment_balances
                GROUP BY loan_application_id) s ON s.loan_application_id=a.id
                LEFT JOIN loan_products l ON l.id=a.loan_product_id
                WHERE a.status='Active'" },
            { "Loan loss provision", @"SELECT a.reference Loan,a.borrower_name Customer,a.loan_product Product,d.principal-IFNULL(s.paid,0) AtRisk,@rate `Rate %`,ROUND((d.principal-IFNULL(s.paid,0))*@rate/100,2) Provision
                FROM loan_disbursements d
                JOIN loan_application_details a ON a.id=d.application_id
                LEFT JOIN (SELECT loan_application_id,SUM(principal_paid) paid,MIN(CASE WHEN principal_due+interest_due+charges_due+penalty_due>principal_paid+interest_paid+charges_paid+penalty_paid THEN due_date END) oldest,MAX(due_date) maturity
                FROM loan_installment_balances
                GROUP BY loan_application_id) s ON s.loan_application_id=a.id
                LEFT JOIN loan_products l ON l.id=a.loan_product_id
                WHERE a.status='Active' AND GREATEST(0,DATEDIFF(CURDATE(),s.oldest)-IF(d.daily_penalty_rate IS NULL,IFNULL(l.grace_period_days,0),d.grace_days))>30" },
            { "Top borrowers", @"SELECT MAX(a.borrower_name) Customer,a.profile_id Profile,COUNT(*) Loans,SUM(d.principal) Borrowed
                FROM loan_disbursements d
                JOIN loan_application_details a ON a.id=d.application_id
                LEFT JOIN (SELECT loan_application_id,SUM(principal_paid) paid,MIN(CASE WHEN principal_due+interest_due+charges_due+penalty_due>principal_paid+interest_paid+charges_paid+penalty_paid THEN due_date END) oldest,MAX(due_date) maturity
                FROM loan_installment_balances
                GROUP BY loan_application_id) s ON s.loan_application_id=a.id
                LEFT JOIN loan_products l ON l.id=a.loan_product_id
                GROUP BY 2
                ORDER BY Borrowed DESC LIMIT 10" },
            { "Blacklisted customers", @"SELECT b.full_name Customer,b.id Borrower,x.listed_at Listed,x.reason Reason
                FROM borrower_blacklist x
                JOIN borrowers b ON b.id=x.borrower_id
                ORDER BY Listed DESC" },
            { "Customer payment behavior", @"SELECT a.reference Loan,a.borrower_name Customer,a.loan_product Product,COUNT(*) Installments,SUM(IF(t.status='Paid',1,0)) Paid,SUM(IF(DATE(z.lastpaid)>t.due_date,1,0)) LatePayments,SUM(IF(t.status<>'Paid' AND t.due_date<CURDATE(),1,0)) PastDue
                FROM loan_application_details a
                JOIN loan_installment_balances t ON t.loan_application_id=a.id
                LEFT JOIN (SELECT x.installment_id,MAX(p.paid_at) lastpaid
                FROM loan_payment_allocations x
                JOIN loan_payments p ON p.id=x.payment_id
                GROUP BY 1) z ON z.installment_id=t.id
                GROUP BY 1,2,3" },
            { "Interest income", @"SELECT DATE(p.paid_at) CollectedOn,SUM(x.interest_amount) Income
                FROM loan_payments p
                JOIN loan_application_details a ON a.id=p.loan_application_id
                JOIN loan_payment_allocations x ON x.payment_id=p.id
                WHERE p.paid_at>=@start AND p.paid_at<@end
                GROUP BY 1
                ORDER BY 1" },
            { "Service charge income", @"SELECT DATE(p.paid_at) CollectedOn,SUM(x.charges_amount) Income
                FROM loan_payments p
                JOIN loan_application_details a ON a.id=p.loan_application_id
                JOIN loan_payment_allocations x ON x.payment_id=p.id
                WHERE p.paid_at>=@start AND p.paid_at<@end
                GROUP BY 1
                ORDER BY 1" },
        };

        public static IEnumerable<string> Names { get { return Queries.Keys; } }
        public static bool UsesPeriod(string name) { return Queries[name].Contains("@start"); }

        public static bool Allowed(string role, string name)
        {
            if (role == "Admin") return Queries.ContainsKey(name);
            if (role == "Loan Officer")
                return name == "Active loans" || name == "Released loans" || name == "Loan aging" ||
                    name == "Matured loans" || name == "Pre-terminated loans" || name == "Overdue accounts" ||
                    name == "Top borrowers" || name == "Blacklisted customers" || name == "Customer payment behavior";
            return role == "Cashier" && (name == "Daily collections" || name == "Payment history by customer" ||
                name == "Expected vs actual" || name == "Overdue accounts" || name == "Released loans");
        }

        public static DataTable Read(string accountId, string name, DateTime start, DateTime end, decimal rate)
        {
            using (var connection = MySqlDatabase.Open())
            using (var command = new MySqlCommand(Queries[name], connection))
            {
                using (var check = new MySqlCommand("SELECT role FROM user_accounts WHERE id=@id AND is_active=1", connection))
                {
                    check.Parameters.AddWithValue("@id", accountId);
                    if (!Allowed(Convert.ToString(check.ExecuteScalar()), name)) throw new UnauthorizedAccessException();
                }
                command.Parameters.AddWithValue("@start", start);
                command.Parameters.AddWithValue("@end", end);
                command.Parameters.AddWithValue("@rate", rate);
                using (var reader = command.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);
                    return table;
                }
            }
        }
    }
}
