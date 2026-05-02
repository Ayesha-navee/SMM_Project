using System;
using System.Windows.Forms;
using SocietiesManagementSystem.Forms;

namespace SocietiesManagementSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Starts the application with the LoginForm
            Application.Run(new LoginForm());
        }
    }
}
