using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Gtrack.Report;
using System.Globalization;
using CrystalDecisions.CrystalReports.Engine;

namespace Gtrack.form
{
    public partial class frmRptAllChallanDetails : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string iteamname = "";
        int lngLastID;
        int challantypeNO;
        string rptname;
        int IntUserId;
        int Permission;
        int cboSign;
        string UserDept;
        string RPT;
        int Newgpid;
        DataTable dt = null;
       

        DataGridViewRow rowuser;

        public frmRptAllChallanDetails()
        {
            InitializeComponent();
        }

        private void frmRptAllChallanDetailsName_Load(object sender, EventArgs e)
        {
            optRegular.Checked = true;
 

        }

        private void btnpreview_Click(object sender, EventArgs e)
        {

            ReportViwer RP;

            DataTable dt = new DataTable();
            if (optReturn.Checked == false && optRegular.Checked == false && optOut.Checked == false)
            {
                MessageBox.Show("Select Host  Type");
                //itmtype.Focus();
                return;
            }
           
            if (txtchallanno.Text == "")
            {
                MessageBox.Show("Please Type Challan-No");
                txtchallanno.Focus();
                return;
            }

            Newgpid = IS.findGpid(txtchallanno.Text);

            if (optRegular.Checked == true)
            {
                query = @"SELECT distinct GPID from Challan_Main where GPID = " + Newgpid + "";
                dt = dc.selectquery(query);
                if (dt.Rows.Count <= 0)
                {
                    MessageBox.Show("Please Type Correct Challan-No");
                    txtchallanno.Focus();
                    return;
                }
            }
            else if (optReturn.Checked == true)
            {
                //query = @"SELECT distinct gpno from AdviceofDespatch_Return_Report_All where gpno = '" + txtchallanno.Text + "'";
                query = @"SELECT distinct GPID from Return_Challan_Main where GPID = " + Newgpid + "";
                dt = dc.selectquery(query);
                if (dt.Rows.Count <= 0)
                {
                    MessageBox.Show("Please Type Correct Challan-No");
                    txtchallanno.Focus();
                    return;
                }
            }
            else if (optOut.Checked == true)
            {
                //query = @"SELECT distinct gpno from AdviceofDespatch_OutCmp_Report_All where gpno = '" + txtchallanno.Text + "'";
                query = @"SELECT distinct GPID from OutCmpy_Challan_Main where GPID = " + Newgpid + ""; 
                dt = dc.selectquery(query);
                if (dt.Rows.Count <= 0)
                {
                    MessageBox.Show("Please Type Correct Challan-No");
                    txtchallanno.Focus();
                    return;
                }
            }




            if (optRegular.Checked == true )
            {
                query = "SELECT * FROM  AdviceofDespatch_Report_All  where gpNO= '" + txtchallanno.Text + "'";
                

                dt = dc.selectquery(query);
                RPT = "rptAdviceofDespatch_All.rpt";
            }
            else if (optReturn.Checked == true)
            {

                query = "SELECT * FROM  AdviceofDespatch_Return_Report_All  where gpNO= '" + txtchallanno.Text + "'";


                 dt = dc.selectquery(query);

                 RPT = "rptAdviceofDespatch_Return_All.rpt";

            }
            else if (optOut.Checked == true)
            {

                query = @"SELECT optsign from OutCmpy_Challan_Main inner join New_GP on OutCmpy_Challan_Main.GPID=New_GP.GPID where New_GP.gpno = '" + txtchallanno.Text + "'";
                dt = dc.selectquery(query);
                 if (dt.Rows.Count > 0)
                {
                    cboSign = int.Parse(dt.Rows[0]["optsign"].ToString());
                }
                 if (cboSign == 0)
                 {

                     query = "SELECT * FROM  AdviceofDespatch_OutCmp_Report_All_IN  where gpNO= '" + txtchallanno.Text + "'";


                     dt = dc.selectquery(query);

                     RPT = "rptAdviceofDespatch_Out_All_IN.rpt";
                 }
                 else
                 {
                     query = "SELECT * FROM  AdviceofDespatch_OutCmp_Report_All_OUT  where gpNO= '" + txtchallanno.Text + "'";


                     dt = dc.selectquery(query);

                     RPT = "rptAdviceofDespatch_Out_All_OUT.rpt";
                 }

            }


          
                RP = new ReportViwer("All Challan", dt, RPT,"");
                RP.Show();



            
        }


        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

      
        public void keyDownNext(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                this.SelectNextControl(this.ActiveControl, true, true, true, true);
            }
        }


       
    }
}
