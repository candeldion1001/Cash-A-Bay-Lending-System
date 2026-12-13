# Connect Cash-A-Bay to MySQL with SQLyog

1. Start your local MySQL Server. SQLyog is the database client; the MySQL server must also be installed and running.
2. In SQLyog, connect to your server and execute `cashabay_seed.sql` for a new database. For an existing database, execute `migrations/002_loan_disbursements.sql` and `migrations/003_loan_payments.sql` to add the loan release and payment ledger tables. These migrations are safe to re-run and do not remove existing rows. They do not seed an administrator account.
3. Open `LendingSystem.UI/App.config` and replace `CHANGE_ME` in `CashABayMySql` with your MySQL password. Change the server, port, or user if your local MySQL setup differs.
4. Restore the NuGet packages for the solution in Visual Studio. `LendingSystem.Data/packages.config` includes Oracle's MySql.Data Connector/NET and its required packages.
5. Build and run the app. This branch now uses MySQL directly; the one-time XML import has already been confirmed. If the database has no administrator account, create the first Admin in the app.

The active repositories used by sign-in and the customer, loan product, application, disbursement, and payment screens read and write MySQL. Disbursements save the release record, update the application to `Active`, and add status history in one database transaction. Payments are recorded against active loans, and borrower history is scoped to the signed-in account. SQL connection settings are read from the WinForms executable configuration file. Original XML data files are kept as local backups; the application no longer reads or writes them.
