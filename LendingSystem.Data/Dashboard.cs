using System;
using System.Data;
using LendingSystem.Core;
using MySql.Data.MySqlClient;

namespace LendingSystem.Data
{
    public sealed class Dashboard
    {
        public object[] Metrics { get; private set; }
        public DataTable Activity { get; private set; }

        // Schedules are generated on first access in Collections. Until then
        // the first installment falls one month after release.
        private const string DueLoans = @"
            FROM loan_applications a
            LEFT JOIN loan_disbursements d ON d.application_id=a.id
            LEFT JOIN loan_products l ON l.name=a.loan_product
            LEFT JOIN (
                SELECT loan_application_id, MIN(CASE WHEN
                    principal_due+interest_due+charges_due+penalty_due >
                    principal_paid+interest_paid+charges_paid+penalty_paid
                    THEN due_date END) due
                FROM loan_payment_schedule GROUP BY loan_application_id
            ) s ON s.loan_application_id=a.id
            WHERE a.status='Active' ";
        private const string DueDate = @"IF(s.loan_application_id IS NULL,
            DATE_ADD(DATE(COALESCE(d.disbursed_at,a.desired_release_date)),INTERVAL 1 MONTH),s.due)";
        private const string Overdue = "(SELECT COUNT(*) " + DueLoans +
            " AND DATEDIFF(CURDATE()," + DueDate + ")>IFNULL(l.grace_period_days,0))";
        private const string Today = " FROM loan_payments WHERE paid_at>=CURDATE() AND paid_at<CURDATE()+INTERVAL 1 DAY)";
        private const string Collections = "(SELECT COALESCE(SUM(amount),0)" + Today;
        private const string Applications = @"SELECT reference,borrower_name,loan_product,status,submitted_at
            FROM loan_applications ORDER BY submitted_at DESC,reference DESC LIMIT 20";
        private const string Transactions = @"SELECT p.reference,a.borrower_name,p.amount,'Payment',p.paid_at
            FROM loan_payments p JOIN loan_applications a ON a.id=p.loan_application_id
            UNION ALL SELECT reference,borrower_name,principal,'Release',disbursed_at FROM loan_disbursements
            ORDER BY 5 DESC,1 DESC LIMIT 20";

        public static Dashboard Load(UserAccount user)
        {
            string metrics, activity;
            switch (user.Role.Trim().ToLowerInvariant())
            {
                case "borrower":
                    if (String.IsNullOrWhiteSpace(user.Id)) throw new InvalidOperationException();
                    metrics = @"SELECT COUNT(*),(SELECT MIN(" + DueDate + ")" + DueLoans + @" AND a.borrower_account_id=@account),
                        (SELECT COALESCE(SUM(p.amount),0) FROM loan_payments p JOIN loan_applications b
                         ON b.id=p.loan_application_id WHERE b.borrower_account_id=@account),
                        (SELECT COUNT(*) FROM loan_applications WHERE borrower_account_id=@account
                         AND status IN ('Pending','Under Review','Pending Level 2 Approval'))
                        FROM loan_applications WHERE borrower_account_id=@account AND status='Active'";
                    activity = @"SELECT reference,loan_product,requested_amount,status,submitted_at
                        FROM loan_applications WHERE borrower_account_id=@account ORDER BY submitted_at DESC,reference DESC LIMIT 20";
                    break;
                case "admin":
                    metrics = @"SELECT COUNT(CASE WHEN status='Active' THEN 1 END),
                        COUNT(CASE WHEN status IN ('Pending','Under Review','Pending Level 2 Approval') THEN 1 END),"
                        + Collections + "," + Overdue + " FROM loan_applications";
                    activity = Applications;
                    break;
                case "loan officer":
                    metrics = @"SELECT COUNT(CASE WHEN status='Pending' THEN 1 END),
                        COUNT(CASE WHEN status='Under Review' THEN 1 END),
                        COUNT(CASE WHEN status='Pending Level 2 Approval' THEN 1 END),"
                        + Overdue + " FROM loan_applications";
                    activity = Applications;
                    break;
                case "cashier":
                    metrics = "SELECT " + Collections + @",
                        (SELECT COUNT(*) FROM loan_applications WHERE status IN ('Approved','Approved with Conditions')),
                        (SELECT COUNT(*)" + Today + "," + Overdue;
                    activity = Transactions;
                    break;
                default: throw new UnauthorizedAccessException();
            }
            var result = new Dashboard { Metrics = new object[4], Activity = new DataTable() };
            using (var connection = MySqlDatabase.Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead))
            using (var command = new MySqlCommand(metrics, connection, transaction))
            {
                command.Parameters.AddWithValue("@account", user.Id);
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) throw new DataException();
                    reader.GetValues(result.Metrics);
                }
                command.CommandText = activity;
                using (var reader = command.ExecuteReader()) result.Activity.Load(reader);
                transaction.Commit();
            }
            return result;
        }
    }
}
