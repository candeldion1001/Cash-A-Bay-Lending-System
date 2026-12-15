# Connect Cash-A-Bay to MySQL with SQLyog

1. Start your local MySQL Server. SQLyog is the database client; the MySQL server must also be installed and running.
2. For a new database, run [cashabay_seed.sql](cashabay_seed.sql) once. It includes the changes through 007. For an existing database, follow the upgrade steps below. Neither path creates an administrator.
3. Open `LendingSystem.UI/App.config` and replace `CHANGE_ME` in `CashABayMySql` with your MySQL password. Change the server, port, or user if your local MySQL setup differs.
4. Restore the NuGet packages for the solution in Visual Studio. `LendingSystem.Data/packages.config` includes Oracle's MySql.Data Connector/NET and its required packages.
5. Build and run the app. This branch now uses MySQL directly; the one-time XML import has already been confirmed. If the database has no administrator account, create the first Admin in the app.

The active repositories used by sign-in and the customer, loan product, application, disbursement, payment, and collection screens read and write MySQL. Disbursements save the release record, update the application to `Active`, and add status history in one database transaction.

## Existing installations

### Upgrade from migration 006 to 007

1. Close all Cash-A-Bay clients. Export the database **structure and data** in SQLyog. Keep the backup outside Git and verify that it can be restored to a separate database.
2. If your database predates 006, apply only the missing migrations from 002 through [006](migrations/006_lending_workflows.sql) in numerical order first. Check their `USE` statements before running them on a copy. Never apply older scripts after 007.
3. In SQLyog select the database you intend to upgrade. Run `SELECT DATABASE();` and check the result. Run the **entire** [007_database_normalization.sql](migrations/007_database_normalization.sql), including the delimiter lines, on the copy first. The script uses the selected database. The upgrading account needs routine, view and schema modification privileges.
4. Refresh the table list. Compare the counts, balances, release references and receipts with your backup. After verifying the copy, repeat steps 3 and 4 for the intended installation. Deploy the updated app and schema together.

```sql
SELECT migration_key, completed_at FROM app_migrations
WHERE migration_key = '007_database_normalization';

SELECT COUNT(*) AS applications FROM loan_application_details;
SELECT COUNT(*) AS receipts, SUM(amount) AS collected FROM loan_payments;

SELECT loan_application_id, COUNT(*) AS installments,
       SUM(principal_due + interest_due + penalty_due + charges_due
         - principal_paid - interest_paid - penalty_paid - charges_paid) AS balance
FROM loan_installment_balances GROUP BY loan_application_id;
```

**If the upgrade stops**, read the first error. Before changing tables, 007 checks borrower ownership, product matches, archive dates, release references, allocation links, receipt types and accounting totals. Reconcile conflicting rows against the original records. Never infer ownership from a display name. A payment with no allocations needs reconciliation even if it predates migration 004.

Schema changes commit independently. If any table change has started and the upgrade fails, restore the backup before retrying. A completed upgrade has a marker and skips on repeat. To roll back, restore the backup and the matching application version. The fresh-install seed is unsuitable for upgrading existing installations.

For custom SQLyog queries, read `loan_application_details` for application names and ownership, `loan_installment_balances` for paid amounts and status, and `loan_payments.payment_type` for receipt type. See the [3NF design and ER diagram](../docs/Database.md).

Review the daily penalty percentage on every product before releasing a new loan. The previous default of 2 means 2% **per late day** for new releases. Older releases keep their prior penalty calculation. Existing schedules are not regenerated. Customer records link by saved account ID, never by display name. Older staff-entered records without an account may require manual reconciliation.

## Optional contact and ID protection

After migration 006, configure CASHABAY_CUSTOMER_KEY outside source control on each client before launching Visual Studio. Use the same Base64-encoded 64 cryptographically random bytes on every authorized client. Keep a separate secure backup of the key. Do not commit it or put it in the SQL export. Losing the key prevents decryption.

When configured, the borrower repository protects phone, email, address and ID number on save with AES-CBC and HMAC-SHA256 using independent keys. Old plain text remains readable. Existing rows are protected when saved again. With no key configured, new plain-text records remain possible. This is partial field protection, not whole-database encryption. Verify restored records with the key before retiring any backup.

See [the requirements review](../docs/Requirements.md) for the release checklist, calculations and remaining work.
