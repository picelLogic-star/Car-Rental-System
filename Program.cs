using System;
using System.Windows.Forms;

namespace CarRentalDB_project
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start the program with the LoginForm
            Application.Run(new LoginForm());
        }
    }
}