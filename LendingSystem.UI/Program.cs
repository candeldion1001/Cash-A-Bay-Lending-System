using System;
using System.Windows.Forms;
using LendingSystem.Core;
using LendingSystem.Data;

namespace LendingSystem.UI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (sender, args) => {
                System.Diagnostics.Trace.TraceError(args.Exception.ToString());
                MessageBox.Show("Check the database settings and migration 006. Refresh the affected screen before retrying."
                    + Environment.NewLine + args.Exception.Message, "Cash-A-Bay", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            try
            {
                var userService = new UserService(new MySqlUserRepository());
                Application.Run(new LoginForm(userService));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot connect to the Cash-A-Bay MySQL database. Run database/cashabay_seed.sql in SQLyog and update the connection string in LendingSystem.UI App.config.\r\n\r\n" + ex.Message,
                    "Database connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
