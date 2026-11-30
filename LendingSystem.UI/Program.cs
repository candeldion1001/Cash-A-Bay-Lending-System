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
            var userService = new UserService(new UserXmlRepository());
            Application.Run(new LoginForm(userService));
        }
    }
}
