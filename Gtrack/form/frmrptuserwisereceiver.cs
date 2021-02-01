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
    public partial class frmrptuserwisereceiver : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string iteamname = "";
        int lngLastID;
        int challantypeNO;
        string rptname;
        int userid;
        int Permission;
        
        string UserDept;
        string RPT;
        DataTable dt = null;
       

        DataGridViewRow rowuser;

        public frmrptuserwisereceiver()
        {
            InitializeComponent();
        }

        private void frmrptuserwisereceiverName_Load(object sender, EventArgs e)
        {
            userid = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");

            //cbocompany.Enabled = false;
            cboChallanNo.Enabled = false;

            query = "SELECT CompID,CompName FROM Company_Information ORDER BY compid";
            cbocompany.DataSource = dc.selectquery(query);
            cbocompany.ValueMember = "CompID";
            cbocompany.DisplayMember = "CompName";
            cbocompany.SelectedIndex = -1;
            this.cbocompany.SelectedIndexChanged += new System.EventHandler(this.cbocompany_SelectedIndexChanged);
           
 

        }

        private void cbocompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtFromDate.Text == "" && txtToDate.Text == "")
            {
                MessageBox.Show("Type  Date");
              
                return;
            }


            query = "SELECT distinct gpno,GPID  FROM VIEW_GP_NO Where compid='" + cbocompany.SelectedValue 
                   + "' and rUserid=" + userid + " and Entrydate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";

            cboChallanNo.DataSource = dc.selectquery(query);
            cboChallanNo.ValueMember = "GPID";
            cboChallanNo.DisplayMember = "gpno";
            cboChallanNo.SelectedIndex = -1;
        }
       

        private void btnpreview_Click(object sender, EventArgs e)
        {

            ReportViwer RP;

            DataTable dt = new DataTable();
            if (OptAll.Checked == false && optChallanNo.Checked == false)
            {
                MessageBox.Show("Select Challan Type");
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
                //string query_Delete = "TRUNCATE TABLE Temp_UserwiseSend_Report";
                //dc.nonselcetquery(query_Delete);


                //query = "Insert into Temp_UserwiseSend_Report  SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode,'"
                //          + "' SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept,RcvrSec, itemName, SendQty FROM  VIEW_UserWiseSdrRcvr_Challan_Report  where gpdate between '"
                //          + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                //          + "' AND RUSERID=" + userid + "";

                //dc.nonselcetquery(query);

                query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode,"
                          + " SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept,RcvrSec, itemName, SendQty FROM  VIEW_UserWiseSdrRcvr_Challan_Report  where gpdate between '"
                          + txtFromDate.Text + "' and '" + txtToDate.Text + "'  AND RUSERID=" + userid + "";

                dt = dc.selectquery(query);

                RPT = "rptUserWiseRCVR.rpt";

            }
            if (optChallanNo.Checked == true)
            {

                if (cbocompany.SelectedIndex == -1)
                {
                MessageBox.Show("Select Comapny Name");
                cbocompany.Focus();
                return;
                }

               if (cboChallanNo.SelectedIndex == -1)
               {
                MessageBox.Show("Select Challan No");
                cboChallanNo.Focus();
                return;
               }

               //string query_Delete = "Delete from  Temp_report";
               //dc.nonselcetquery(query_Delete);

               //query = "Insert into Temp_report (gpid,gp_year) values (" + cboChallanNo.SelectedValue + ",'" + Gtrack.Extra.call.Year + "')";

               //dc.nonselcetquery(query);

               query = "Select * from AdviceofDespatch_Report_UP where gpno= '" + cboChallanNo.Text + "' and  compid='" + cbocompany.SelectedValue + "' ";
               dt = dc.selectquery(query);

               RPT = "rptAdviceofDespatch_TEMP_UP.rpt";
            }

          
                RP = new ReportViwer("User wise Received Challan", dt, RPT,"");
                RP.Show();



            
        }


        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

     
        private void OptAll_Click(object sender, EventArgs e)
        {
            cbocompany.Enabled = false;
            cboChallanNo.Enabled = false;

        }

        private void optChallanNo_Click(object sender, EventArgs e)
        {
            cbocompany.Enabled = true;
            cboChallanNo.Enabled = true;
           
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
