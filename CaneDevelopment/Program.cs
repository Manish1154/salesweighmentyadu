using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Windows.Forms;
using VibrantLib;
using System.Diagnostics;
using System.Threading;


namespace CaneDevelopment
{
    static class Program
    {

        public static frmMain mainform = new frmMain();
        private static string appGuid = "c0a76b5a-12ab-45c5-b9d9-d693faa6e7b7";  
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Mutex mutex = new Mutex(false, "Global\\" + appGuid);
            if (!mutex.WaitOne(0, false))
            {
                MessageBox.Show("Instance already running");
                return;
            }
            else
            {
                Application.EnableVisualStyles();
                //Application.SetCompatibleTextRenderingDefault(false);  
                Application.Run(mainform);   
            }
                
        }
    }
}


