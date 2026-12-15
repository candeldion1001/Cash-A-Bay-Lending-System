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
            " AND DATEDIFF(CURDATE()," + DueDate + ")>IF(d.daily_penalty_rate IS NULL,IFNULL(l.grace_period_days,0),d.grace_days))";
        private const string Today = " FROM loan_payments WHERE paid_at>=CURDATE() AND paid_at<CURDATE()+INTERVAL 1 DAY)";
        private const string Collections = "(SELECT COALESCE(SUM(amount),0)" + Today;
        private const string Applications = @"SELECT reference,borrower_name,loan_product,status,submitted_at
            FROM loan_applications ORDER BY submitted_at DESC,reference DESC LIMIT 20";
        private const string Transactions = @"SELECT p.reference,a.borrower_name,p.amount,'Payment',p.paid_at
            FROM loan_payments p JOIN loan_applications a ON a.id=p.loan_application_id
            UNION ALL SELECT reference,borrower_name,principal,'Release',disbursed_at FROM loan_disbursements
            ORDER BY 5 DESC,1 DESC LIMIT 20";

        public int[] Aging { get; private set; }
        public int[] ActivityCounts { get; private set; }
        public int AffectedAccounts { get; private set; }

        private static void LoadCharts(MySqlCommand command, Dashboard result, string role)
        {
            bool personal = role == "borrower";
            string scope = personal ? " AND a.borrower_account_id=@account" : "";
            // Use one row per active loan, based on its earliest unpaid installment.
            command.CommandText = @"SELECT
                COUNT(CASE WHEN late_days BETWEEN 1 AND 30 THEN 1 END),
                COUNT(CASE WHEN late_days BETWEEN 31 AND 60 THEN 1 END),
                COUNT(CASE WHEN late_days > 60 THEN 1 END),
                COUNT(DISTINCT CASE WHEN late_days > 0 THEN customer END)
                FROM (SELECT COALESCE(NULLIF(a.borrower_account_id,''),a.profile_id,a.reference) customer,
                DATEDIFF(CURDATE()," + DueDate + ")-IF(d.daily_penalty_rate IS NULL,IFNULL(l.grace_period_days,0),d.grace_days) late_days "
                + DueLoans + scope + ") aging";
            using (var reader = command.ExecuteReader())
            {
                if (!reader.Read()) throw new DataException();
                result.Aging = new[] { reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2) };
                result.AffectedAccounts = reader.GetInt32(3);
            }

            if (role == "cashier")
                command.CommandText = @"SELECT (SELECT COUNT(*)" + Today + @",
                    (SELECT COUNT(*) FROM loan_disbursements WHERE disbursed_at>=CURDATE()
                     AND disbursed_at<CURDATE()+INTERVAL 1 DAY),
                    (SELECT COUNT(*) FROM loan_payments WHERE paid_at>=CURDATE() AND paid_at<CURDATE()+INTERVAL 1 DAY AND id IN (SELECT payment_id FROM loan_payment_allocations WHERE payment_type='Advance'))";
            else
                command.CommandText = @"SELECT COUNT(CASE WHEN a.status='Pending' THEN 1 END),
                    COUNT(CASE WHEN a.status='Under Review' THEN 1 END),
                    COUNT(CASE WHEN a.status='Pending Level 2 Approval' THEN 1 END)
                    FROM loan_applications a WHERE 1=1" + scope;
            using (var reader = command.ExecuteReader())
            {
                if (!reader.Read()) throw new DataException();
                result.ActivityCounts = new[] { reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2) };
            }
        }

        public static Dashboard Load(UserAccount user)
        {
            if (user == null || !user.IsActive || String.IsNullOrWhiteSpace(user.Id)) throw new UnauthorizedAccessException();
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
                    metrics = @"SELECT COUNT(CASE WHEN status='Active' THEN 1 END),
                        COUNT(CASE WHEN status='Under Review' THEN 1 END),
                        COUNT(CASE WHEN status='Pending Level 2 Approval' THEN 1 END),"
                        + Overdue + " FROM loan_applications";
                    activity = Applications;
                    break;
                case "cashier":
                    metrics = "SELECT " + Collections + @",
                        (SELECT COUNT(*) FROM loan_applications WHERE status IN ('Approved','Approved with Conditions')),
                        (SELECT COUNT(*) FROM loan_applications WHERE status='Active')," + Overdue;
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
                command.CommandText = "SELECT role FROM user_accounts WHERE id=@account AND is_active=1";
                if (!String.Equals(Convert.ToString(command.ExecuteScalar()), user.Role, StringComparison.OrdinalIgnoreCase))
                    throw new UnauthorizedAccessException();
                command.CommandText = metrics;
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) throw new DataException();
                    reader.GetValues(result.Metrics);
                }
                command.CommandText = activity;
                using (var reader = command.ExecuteReader()) result.Activity.Load(reader);
                LoadCharts(command, result, user.Role.Trim().ToLowerInvariant());
                transaction.Commit();
            }
            return result;
        }
    }
}
