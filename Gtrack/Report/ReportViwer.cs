using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Configuration;

namespace Gtrack.Report
{
    public partial class ReportViwer : Form
    {
        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        ReportDocument rpt = new ReportDocument();



        DataTable dt = null;
        string ReportName = "";
        string Param;
        string rptname = "";
        string query = "";
        string Report_header = "";

            //.CompanyInfo.Rows[0]["ReportPath"].ToString();
        


        public ReportViwer()
        {
            InitializeComponent();
        }


        public ReportViwer(string ReportName_, DataTable dt_, string rptname_, string query_)
        {
            ReportName = ReportName_;
            dt = dt_;
            rptname = rptname_;
            query = query_;

            

            InitializeComponent();
        }

        public ReportViwer(string ReportName_, DataTable dt_, string rptname_, string query_, string Report_header_)
        {
            ReportName = ReportName_;
            dt = dt_;
            rptname = rptname_;
            query = query_;

            Report_header = Report_header_;

            InitializeComponent();
        }

        private void ReportViewer_Load(object sender, EventArgs e)
        {
            try
            {
               // string Reportpath = Gtrack.Properties.Settings.Default.ReportPath ;
               //// rpt.Load(ReportName);

               // string serverName = @Gtrack.Properties.Settings.Default.ServerName;
               //// rpt.SetDatabaseLogon("SVR2010", "soft2o11", serverName, Gtrack.Extra.call.DatabaseName);
                //if (Report_header != "")


                string Reportpath = ConfigurationManager.AppSettings["ReportPath"].ToString();
                string serverName = ConfigurationManager.AppSettings["Server"].ToString();



                string Server = ConfigurationManager.AppSettings["Server"].ToString();
                string Database = ConfigurationManager.AppSettings["Database"].ToString();
                string User = ConfigurationManager.AppSettings["User"].ToString();
                string Password = ConfigurationManager.AppSettings["Password"].ToString();



                switch (ReportName)
                {

                case "Regular Challan":


                ReportName = Reportpath + "rptAdviceofDespatch_" + rptname + "_TEMP.rpt";

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);
                rpt.Refresh();
                //rpt.SetDataSource(dt);
                break ;


                case "Return Challan":


                ReportName = Reportpath + "rptReturnAdviceofDespatch_" + rptname + "_TEMP.rpt";

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                //rpt.SetDataSource(dt);
                break ;

                case "OutCompany Challan":


                ReportName = Reportpath +rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                //rpt.SetDataSource(dt);
                break;

                case "Buyer Challan Report":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);
                break;

                case "Challan Auditing":



                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.Refresh();
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.SetDataSource(dt);
                rpt.SetParameterValue("@Report_header", Report_header);
                break;

                case "Shipment Challan Auditing":



                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();

                rpt.SetDataSource(dt);
                //rpt.SetParameterValue("@Report_header", Report_header);
                break;

                case "Short Challan Auditing":



                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                //rpt.SetDataSource(dt);
                break;

                case "Challan Gate Auditing":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName); 
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);
                break;
                case "Challan All Company":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);
                break;
                case "Department Challan Auditing":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                //rpt.SetDataSource(dt);
                break;

                case "OutCompany Challan Auditing":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);
                break;

                case "OutCompany Gate Challan Auditing":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);
                break;
                case "Return Challan Auditing":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);
                break;
                case "Return Gate Challan Auditing":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);
                break;
                case "Return Challan Report":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);
                        

                //rpt.;
                break;
                case "Pf Infromation":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);


                //rpt.;
                break;
                case "Challan Details":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);


                //rpt.;
                break;

                case "Short Challan Details":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);


                //rpt.;
                break;
                case "All User Challan Info":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);


                //rpt.;
                break;
                case "User Wise Send Challan":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);


                //rpt.;
                break;
                case "User wise Received Challan":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);


                //rpt.;
                break;

                case "User Return Send Challan":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);


                //rpt.;
                break;
                case "User Return Received Challan":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);


                //rpt.;
                break;
                case "Return Challan Qty Report":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);


                //rpt.;
                break;


                case "Outcompany Send Challan":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);


                //rpt.;
                break;
                case "Outcompany Send user Challan":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);


                //rpt.;
                break;
                case "All Challan":


                ReportName = Reportpath + rptname;

                rpt.Load(ReportName);
                rpt.SetDatabaseLogon(User, Password, Server, Database);

                rpt.Refresh();
                rpt.SetDataSource(dt);


                //rpt.;
                break;


                }


                
                ReportViewer1.ReportSource = rpt;
               
            }

            catch(Exception EX)
            {
                MessageBox.Show(EX.ToString());
            }
            
        }
    }
}
