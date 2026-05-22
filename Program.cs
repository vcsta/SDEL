using System;
using System.Windows.Forms;
using CSFEnrollmentSystem.Forms;

namespace CSFEnrollmentSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
    