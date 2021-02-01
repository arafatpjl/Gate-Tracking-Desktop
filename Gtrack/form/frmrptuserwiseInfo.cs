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
    public partial class frmrptuserwiseInfo : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        int userid;
        string RPT;
        DataTable dt ;
       


        public frmrptuserwiseInfo()
        {
            InitializeComponent();
        }

        private void frmrptuserwiseInfoName_Load(object sender, EventArgs e)
        {
            cboChallanNo.Enabled = false;
            userid = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");
 

        }

        private void cboChallanNo_Click(object sender, EventArgs e)
        {
            if (txtFromDate.Text == "" && txtToDate.Text == "")
            {
                MessageBox.Show("Blank Date");
                txtFromDate.Focus();
                return;
            }
            if (OptChallanNo.Checked==false)
            {
                MessageBox.Show("Select Challan no wise");
                return;
            }
            cboChallanNo.SelectedIndex = -1;

            query = " SELECT distinct gpid,gpno FROM VIEW_GP_NO Where compid='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                        + "' AND Userid=" + userid + " and Entrydate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";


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

                //string query_Delete = "Delete from  Temp_report";
                //dc.nonselcetquery(query_Delete);

                //query = "Insert into Temp_UserwiseSend_Report  SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode,'" 
                //        + "' SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept,RcvrSec, itemName, SendQty FROM  VIEW_UserWiseSdrRcvr_Challan_Report  where gpdate between '" 
                //        + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                //        + "' AND Userid=" + userid + "";

                //dc.nonselcetquery(query);

                query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode,"
                        + " SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept,RcvrSec, itemName, SendQty FROM  VIEW_UserWiseSdrRcvr_Challan_Report  where gpdate between '"
                        + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                        + "' AND Userid=" + userid + "";

                dt=dc.selectquery(query);

                RPT = "rptUserWiseSend.rpt";
              

            }
            if (OptChallanNo.Checked == true)
            {
                if (cboChallanNo.SelectedIndex == -1)
                {
                    MessageBox.Show("Select Challan No");
                    return;
                }
                //string query_Delete = "Delete from  Temp_report";
                //dc.nonselcetquery(query_Delete);

                //query = "insert into Temp_report (gpid,gp_year) values (" + cboChallanNo.SelectedValue + ",'" + Gtrack.Extra.call.Year + "')";

                //dc.nonselcetquery(query);

                query = "Select * from AdviceofDespatch_Report_UP where gpno= '" + cboChallanNo.SelectedValue + "' and  compid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                dt = dc.selectquery(query);

                RPT = "rptAdviceofDespatch_TEMP_UP.rpt";
            }


          
                RP = new ReportViwer("User Wise Send Challan", dt, RPT,"");
                RP.Show();

            
        }


        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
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

       

        private void optChallanNo_Click(object sender, EventArgs e)
        {
            cboChallanNo.Enabled = true;
        }

        private void OptAll_Click(object sender, EventArgs e)
        {
            cboChallanNo.Enabled = false;
        }

       

        

        


       
    }
}
