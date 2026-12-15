# Connect Cash-A-Bay to MySQL with SQLyog

1. Start your local MySQL Server. SQLyog is the database client; the MySQL server must also be installed and running.
2. In SQLyog, connect to your server and execute `cashabay_seed.sql` for a new database. For an existing database, execute migrations `002_loan_disbursements.sql`, `003_loan_payments.sql`, `004_payment_schedule_and_allocation.sql`, `005_borrower_blacklist.sql`, and `006_lending_workflows.sql` in order. These migrations are safe to re-run and do not remove existing rows. They do not seed an administrator account.
3. Open `LendingSystem.UI/App.config` and replace `CHANGE_ME` in `CashABayMySql` with your MySQL password. Change the server, port, or user if your local MySQL setup differs.
4. Restore the NuGet packages for the solution in Visual Studio. `LendingSystem.Data/packages.config` includes Oracle's MySql.Data Connector/NET and its required packages.
5. Build and run the app. This branch now uses MySQL directly; the one-time XML import has already been confirmed. If the database has no administrator account, create the first Admin in the app.

The active repositories used by sign-in and the customer, loan product, application, disbursement, payment, and collection screens read and write MySQL. Disbursements save the release record, update the application to `Active`, and add status history in one database transaction.

## Existing installations

Close the app. In SQLyog, export cashabay_lending with structure and data and keep that backup outside Git. Restore a separate development copy before upgrading. These scripts select cashabay_lending, so use a separate MySQL instance or change the USE line in the copy before running it. MySQL schema changes can commit independently.

If migrations 002 through 005 are already installed, run only [006_lending_workflows.sql](migrations/006_lending_workflows.sql). Refresh the SQLyog table list. Check borrower_details, lending_settings and staff_audit, plus calculation_method on loan_products and loan_disbursements. Confirm the application connection points to the upgraded database. To roll back, restore the backup together with the previous app version.

Review the daily penalty percentage on every product before releasing a new loan. The previous default of 2 means 2% **per late day** for new releases. Older releases keep their prior penalty calculation. Existing schedules are not regenerated. Customer records link by saved account ID, never by display name. Older staff-entered records without an account may require manual reconciliation.

## Optional contact and ID protection

After migration 006, configure CASHABAY_CUSTOMER_KEY outside source control on each client before launching Visual Studio. Use the same Base64-encoded 64 cryptographically random bytes on every authorized client. Keep a separate secure backup of the key. Do not commit it or put it in the SQL export. Losing the key prevents decryption.

When configured, the borrower repository protects phone, email, address and ID number on save with AES-CBC and HMAC-SHA256 using independent keys. Old plain text remains readable. Existing rows are protected when saved again. With no key configured, new plain-text records remain possible. This is partial field protection, not whole-database encryption. Verify restored records with the key before retiring any backup.

See [the requirements review](../docs/Requirements.md) for the release checklist, calculations and remaining work.
