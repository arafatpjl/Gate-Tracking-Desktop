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
    public partial class frmrptuserwisereturnsend : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        int userid;

        
        string UserDept;
        string RPT;
        DataTable dt = null;
       


        public frmrptuserwisereturnsend()
        {
            InitializeComponent();
        }

        private void frmrptuserwisereturnsendName_Load(object sender, EventArgs e)
        {
            userid = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");
            cboChallanNo.Enabled = false;
 

        }

        private void cboChallanNo_Click(object sender, EventArgs e)
        {

            if (txtFromDate.Text == "" && txtToDate.Text == "")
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
            cboChallanNo.SelectedIndex = -1;

            query = "SELECT distinct gpno,GPID  FROM VIEW_RETURN_GP_NO Where compid='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                  + "' and Userid=" + userid + " and GPdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                cboChallanNo.DataSource = dt;
                cboChallanNo.ValueMember = "GPID";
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
                query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode,"
                        + " SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept,RcvrSec, itemName, SendQty FROM  VIEW_UserWiseSdrRcvr_Return_Challan_Report  where gpdate between '"
                        + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                        + "' AND Userid=" + userid + "";

                dt = dc.selectquery(query);

                RPT = "rptUserWiseReturnSend.rpt";
            }
            else 
            {
                if (cboChallanNo.SelectedIndex == -1)
                {
                    MessageBox.Show("Select Challan No");
                    return;
                }
                query = "Select * from Return_AdviceofDespatch_Report_UP  WHERE GPID='" + cboChallanNo.SelectedValue + "'ORDER BY GPNO";
                dt = dc.selectquery(query);

                RPT = "rptReturnAdviceofDespatch_UP.rpt";
            }

            
                RP = new ReportViwer("User Return Send Challan", dt, RPT,"");
                RP.Show();
            
        }


        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public string FindUserDept(int userid)
        {
            query = "Select Department from Challan_User_Permission where UserId=" + userid + "";
            dt = dc.selectquery(query);
            if ((dt.Rows.Count > 0))
            {
                UserDept = dt.Rows[0]["Department"].ToString();
            }
            return UserDept;

        }

        private void txttodate_Leave(object sender, EventArgs e)
        {
            IS.txtDate(sender, e);
            //OptChallanNo_CheckedChanged(sender, e);
        }

        private void txtfromdate_Leave(object sender, EventArgs e)
        {
            IS.txtDate(sender, e);
            //OptChallanNo_CheckedChanged(sender, e);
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

        private void OptChallanNo_Click(object sender, EventArgs e)
        {
            cboChallanNo.Enabled = true;
        }

        private void OptAll_Click(object sender, EventArgs e)
        {
            cboChallanNo.Enabled = false;
        }

        

        

     

     


       
    }
}
