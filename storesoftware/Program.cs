using System;
using System.Windows.Forms;

namespace storesoftware
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DatabaseInit.Initialize();   // MUST

            Application.Run(new LoginForm());

            // 🔒 FINAL SAFETY: process kill
            Environment.Exit(0);
        }
    }
}
