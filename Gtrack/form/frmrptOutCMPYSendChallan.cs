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
    public partial class frmrptOutCMPYSendChallan : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string iteamname = "";
        int lngLastID;
        int challantypeNO;
        int IntUserId;
        int Permission;
        string rptname;
        string UserDept;
        string RPT;
        DataTable dt = null;
       

        DataGridViewRow rowuser;

        public frmrptOutCMPYSendChallan()
        {
            InitializeComponent();
        }

        private void frmrptOutCMPYSendChallanName_Load(object sender, EventArgs e)
        {


            //cbocompany.Enabled = false;

            try
            {
                //this.cmbname.SelectedIndexChanged -= new System.EventHandler(this.cmbname_SelectedIndexChanged);

                string squery = "SELECT Distinct DeptName FROM Dept_Name Where CompID='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' And Status=0";

                cbodept.DataSource = dc.selectquery(squery);
                cbodept.ValueMember = "DeptName";
                cboChallanNo.DisplayMember = "DeptName";
                // cboTransactionID.Text = "";
                cbodept.SelectedIndex = -1;

                this.cbodept.SelectedIndexChanged += new System.EventHandler(this.cbodept_SelectedIndexChanged);

            }

            catch
            {

            }

        }
        private void btnpreview_Click(object sender, EventArgs e)
        {
            IntUserId = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");

            ReportViwer RP;

            DataTable dt = new DataTable();
           
            if (OptChallanNo.Checked == false && OptAll.Checked == false )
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

            //if (cbodept.Text == "")
            //{
            //    MessageBox.Show("Select Company Name");
            //    cbodept.Focus();
            //    return;
            //}

            if (cbodept.Text == "")
            {
                MessageBox.Show("Select Department Name");
                cbodept.Focus();
                return;
            }
            if (OptAll.Checked == true)
            {
                //string query_Delete = "TRUNCATE TABLE Temp_UserwiseOUTCMPYSend_Report";
                //dc.nonselcetquery(query_Delete);


                query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode,'"
                          + "' SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept,RcvrSec, itemName, SendQty FROM  VIEWOUTCMPYChallanSdrSend  where gpdate between '"
                          + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                          + "' AND SdrDept='" + cbodept.SelectedValue + "'";

                dt = dc.selectquery(query);
                RPT = "rptUserWiseOUTCMPYSend_UP.rpt";
            }

            if (OptChallanNo.Checked == true)
            {
                //string query_Delete = "Delete from  OutCmpy_Temp_report";
                //dc.nonselcetquery(query_Delete);
                if (cboChallanNo.SelectedIndex == -1)
                {
                    MessageBox.Show("Select Challan No");
                    return;
                }

                query = "Select * from OutCmpy_AdviceofDespatch_Report_up where gpno= '" + cboChallanNo.SelectedValue + "'  and  compid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                dt = dc.selectquery(query);

                RPT = "rptOutCmpy_AdviceofDespatch_Report.rpt";
            }



            RP = new ReportViwer("Outcompany Send Challan", dt, RPT,"");
            RP.Show();

        }
        private void cboChallanNo_Click(object sender, EventArgs e)
        {
            cboChallanNo.SelectedValue = "";
            if (OptChallanNo.Checked == false && OptAll.Checked == false)
            {
                MessageBox.Show("Select Challan  Type");
                //itmtype.Focus();
                return;
            }
            if ((txtFromDate.Text == "") && (txtToDate.Text == ""))
            {
                MessageBox.Show("Blank Date");
                txtFromDate.Focus();
                return;
            }
            if (cbodept.Text == "")
            {
                MessageBox.Show("Select Department Name");
                cbodept.Focus();
                return;
            }

            query = "SELECT distinct gpno FROM VIEW_OutCmpy_GP_NO Where compid='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                                   + "' AND Entrydate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and DEPT='" + cbodept.SelectedValue + "' ORDER BY GPNO";
            dt = dc.selectquery(query);

            cboChallanNo.DataSource = dc.selectquery(query);
            cboChallanNo.ValueMember = "gpno";
            cboChallanNo.DisplayMember = "gpno";
            cboChallanNo.SelectedIndex = -1;


          

        }

        private void cbodept_SelectedIndexChanged(object sender, EventArgs e)
        {
            //this.cmbname.SelectedIndexChanged -= new System.EventHandler(this.cmbname_SelectedIndexChanged);
            //IS.addname(cmbname,cbodept.SelectedValue.ToString() );

        }
        private void cboItem_Click(object sender, EventArgs e)
        {

        }


      

   

       

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      

        private void cbobuyer_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cmbname.Text = (cmbname.Text.ToUpper());
            //txtEditItem.Text = cmbname.Text;
            //cbomain.Text = IS.findBuyername(cbobuyer.Text);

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


        private void cmbname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void optSdr_Click(object sender, EventArgs e)
        {
            OptChallanNo.Enabled = true;
            OptAll.Enabled = true;
            OptAll.Enabled = true;
        }

        private void optRcvr_Click(object sender, EventArgs e)
        {
            OptChallanNo.Enabled = true;
            OptAll.Enabled = true;
            OptAll.Enabled = true;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void OptAll_Click(object sender, EventArgs e)
        {
            cboChallanNo.Enabled = false;
        }

        private void OptChallanNo_Click(object sender, EventArgs e)
        {
            cboChallanNo.Enabled = true;
        }

        
       
       
    }
}
