using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Gtrack.conn;
using System.Configuration;

namespace Gtrack
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Gtrack.Extra.call.DatabaseName = "Gtrack";
           // Application.Run(new frmsplash());
            ConfigurationManager.AppSettings["Database"] = "Gtrack";
            ConfigurationManager.AppSettings["User"] = "SA";
            ConfigurationManager.AppSettings["Password"] = "SOFT2ooo";
            ConfigurationManager.AppSettings["ReportPath"] = @"\\172.16.220.30\export$\Reports\Gtrack\";

             Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();


             if (Mssqlconnect.sqlconnectopen())
             {
                 Application.Run(new frmsplash());
             }
             else
             {
                 MessageBox.Show("Connection Fail");
             }

            
             

           
        }
    }
}
