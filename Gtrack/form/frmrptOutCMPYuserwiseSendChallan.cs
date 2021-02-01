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
    public partial class frmrptOutCMPYuserwiseSendChallan : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string iteamname = "";
        int lngLastID;
        int challantypeNO;
        int userid;
        int Permission;
        string rptname;
        string UserDept;
        string RPT;
        int OptSign;
        int Newgpid;
        DataTable dt = null;


        DataGridViewRow rowuser;

        public frmrptOutCMPYuserwiseSendChallan()
        {
            InitializeComponent();
        }

     
        private void frmrptOutCMPYuserwiseSendChallan_Load(object sender, EventArgs e)
        {
            cboChallanNo.Enabled = false;
            userid = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");
            
        }

        private void cboChallanNo_Click(object sender, EventArgs e)
        {
            //cboChallanNo.SelectedValue = "";
            if ((txtFromDate.Text == "") && (txtToDate.Text == ""))
            {
                MessageBox.Show("Blank Date");
                txtFromDate.Focus();
                return;
            }
            if (OptChallanNo.Checked == false)
            {
                MessageBox.Show("Select Challan no wise");
                return;
            }

            query = "SELECT distinct gpno FROM VIEW_OutCmpy_GP_NO Where compid=" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                                   + " AND Entrydate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' AND Userid=" + userid + " ORDER BY GPNO";
            dt = dc.selectquery(query);

            if (dt.Rows.Count > 0)
            {
                cboChallanNo.DataSource = dt;
                cboChallanNo.ValueMember = "gpno";
                cboChallanNo.DisplayMember = "gpno";
                cboChallanNo.SelectedIndex = -1;
            }
            else
            {

                MessageBox.Show("Record not found");
                return;
            }




        }
        private void btnpreview_Click(object sender, EventArgs e)
        {
            

            ReportViwer RP;

            DataTable dt = new DataTable();

            if (OptChallanNo.Checked == false && OptAll.Checked == false)
            {
                MessageBox.Show("Select Challan  Type");
                //itmtype.Focus();
                return;
            }
            if (txtFromDate.Text == "")
            {
                MessageBox.Show("Type From Date");
                txtFromDate.Focus();
                return;
            }

            if (txtToDate.Text == "")
            {
                MessageBox.Show("Type To Date");
                txtToDate.Focus();
                return;
            }

       
            if (OptAll.Checked == true)
            {
                //string query_Delete = "TRUNCATE TABLE Temp_UserwiseOUTCMPYSend_Report";
                //dc.nonselcetquery(query_Delete);


                //query = "Insert into Temp_UserwiseOUTCMPYSend_Report  SELECT SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode,'"
                //          + "' SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept,RcvrSec, itemName, SendQty FROM  VIEW_OUTCMPYSdr_Challan_Report  where gpdate between '"
                //          + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                //          + "' AND SdrDept='" + cboChallanNo.SelectedValue + "'";

                //dc.nonselcetquery(query);
                query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode,"
                          + " SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept,RcvrSec, itemName, SendQty FROM  VIEW_OUTCMPYSdr_Challan_Report  where gpdate between '"
                          + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' AND Userid=" + userid + " ";
                dt = dc.selectquery(query);
                RPT = "rptUserWiseOUTCMPYSend.rpt";
            }

            if (OptChallanNo.Checked == true)
            {

                if (cboChallanNo.SelectedIndex == -1)
                {
                    MessageBox.Show("Select Challan No");
                    return;
                }
               
               Newgpid = IS.findGpid(cboChallanNo.Text);

               
                //string query_Delete = "Delete from  OutCmpy_Temp_report";
                //dc.nonselcetquery(query_Delete);
                //query = "insert into Temp_report (gpid,gp_year) values (" + cboChallanNo.SelectedValue + ",'" + Gtrack.Extra.call.Year + "')";
                //dc.nonselcetquery(query);
                

                query = "SELECT Optsign FROM OutCmpy_Challan_Main WHERE gpid =" + Newgpid + " ";

                DataTable dt1 = dc.selectquery(query);
                if ((dt1.Rows.Count > 0))
                {

                    OptSign = int.Parse(dt1.Rows[0]["Optsign"].ToString());

                }
                if (OptSign == 0)
                    
                {
                    query = "Select * from OutCmpy_AdviceofDespatch_Report_IN where gpno= '" + cboChallanNo.SelectedValue + "' and  compid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                    dt = dc.selectquery(query);

                    RPT = "rptOutCmpy_AdviceofDespatch_Report_IN.rpt";
                }
                else
                {
                    query = "Select * from OutCmpy_AdviceofDespatch_Report_up where gpno= '" + cboChallanNo.SelectedValue + "' and  compid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                    dt = dc.selectquery(query);
                    RPT = "rptOutCmpy_AdviceofDespatch_Report.rpt";
                }

                //RPT = "rptOutCmpy_AdviceofDespatch_Report.rpt";
            }



            RP = new ReportViwer("Outcompany Send user Challan", dt, RPT, "");
            RP.Show();

        }
      

      

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void optChallanNo_Click(object sender, EventArgs e)
        {
            cboChallanNo.Enabled = true;
        }

        private void OptAll_Click(object sender, EventArgs e)
        {
            cboChallanNo.Enabled = false;
        }




        private void txttodate_Leave(object sender, EventArgs e)
        {
            IS.txtDate(sender, e);
        }

        private void txtfromdate_Leave(object sender, EventArgs e)
        {
            IS.txtDate(sender, e);
        }

        private void txtfromdate_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }

        private void txttodate_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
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
