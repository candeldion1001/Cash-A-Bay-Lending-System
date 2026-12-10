# Connect Cash-A-Bay to MySQL with SQLyog

1. Start your local MySQL Server. SQLyog is the database client; the MySQL server must also be installed and running.
2. In SQLyog, connect to your server, open `cashabay_seed.sql`, and execute the entire script. It creates the `cashabay_lending` database, the app tables, and starter loan products. Re-run the script after pulling schema updates; its `CREATE TABLE IF NOT EXISTS` statements add new tables without removing existing data. It does not seed an administrator account.
3. Open `LendingSystem.UI/App.config` and replace `CHANGE_ME` in `CashABayMySql` with your MySQL password. Change the server, port, or user if your local MySQL setup differs.
4. Restore the NuGet packages for the solution in Visual Studio. `LendingSystem.Data/packages.config` includes Oracle's MySql.Data Connector/NET and its required packages.
5. Build and run the app. This branch now uses MySQL directly; the one-time XML import has already been confirmed. If the database has no administrator account, create the first Admin in the app.

The active repositories used by sign-in and the customer, loan product, and application screens read and write MySQL. SQL connection settings are read from the WinForms executable configuration file. Original XML data files are kept as local backups; the application no longer reads or writes them.
