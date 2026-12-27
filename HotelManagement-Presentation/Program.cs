using HotelManagement_BusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.User;

namespace WindowsFormsApp1
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (clsUser.CountUsers() == 0)
            {
                frmCreateFirstUser setupForm = new frmCreateFirstUser();

                if (setupForm.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            frmLogin loginForm = new frmLogin();

            if (loginForm.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            Application.Run(new MainForm());
        }
    }
}
