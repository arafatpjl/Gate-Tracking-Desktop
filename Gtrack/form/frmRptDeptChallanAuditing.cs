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
    public partial class frmRptDeptChallanAuditing : Form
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
        
        string UserDept;
        string RPT;
        DataTable dt = null;
       

        DataGridViewRow rowuser;

        public frmRptDeptChallanAuditing()
        {
            InitializeComponent();
        }

        private void frmRptDeptChallanAuditingName_Load(object sender, EventArgs e)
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

            //ReportViwer RP;

            //DataTable dt = new DataTable();
            //if (optRcvr.Checked == false && optSdr.Checked == false)
            //{
            //    MessageBox.Show("Select Host  Type");
            //    //itmtype.Focus();
            //    return;
            //}
            //if (OptPend.Checked == false )
            //{
            //    MessageBox.Show("Select Challan  Type");
            //    //itmtype.Focus();
            //    return;
            //}
            //if (txtFromDate.Text == "")
            //{
            //    MessageBox.Show("Type From Date");
            //    txtFromDate.Focus();
            //    return;
            //}

            //if (txtToDate.Text == "")
            //{
            //    MessageBox.Show("Type To Date");
            //    txtToDate.Focus();
            //    return;
            //}




            //if (optSdr.Checked == true && OptPend.Checked == true)
            //    {
            //        query = "Truncate Table Temp_SdrPending_Report";
            //        dc.nonselcetquery(query);

            //        if (ChkAll.Checked == true)
            //        {


            //            query = "Insert into Temp_SdrPending_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
            //                   + " RcvrSec, itemName, SendQty FROM  VIEWChallanSdrPending   where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
            //                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  and SdrSec='" + FindUserDept(IntUserId) + "'";
            //            dc.nonselcetquery(query);
            //        }
            //        else
            //        {
            //            query = "Insert into Temp_SdrPending_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
            //                   + " RcvrSec, itemName, SendQty FROM  VIEWChallanSdrPending   where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
            //                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  and Userid='" + com.UserInfo.Rows[0]["UserID"].ToString() + "'";
            //            dc.nonselcetquery(query);
            //        }

            //        RPT = "rptPending_Challan_SND.rpt";
            //    }


            //else if (optRcvr.Checked == true && OptPend.Checked == true)
            //    {
            //        query = "Truncate Table Temp_RcvrPending_Report";
            //        dc.nonselcetquery(query);

            //        if (ChkAll.Checked == true)
            //        {


            //            query = "Insert into Temp_RcvrPending_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
            //                   + " RcvrSec, itemName, SendQty FROM  VIEW_RcvrPending_Report   where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
            //                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  and RcvrDept='" + FindUserDept(IntUserId) + "'";
            //            dc.nonselcetquery(query);
            //        }
            //        else
            //        {
            //            query = "Insert into Temp_RcvrPending_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
            //                   + " RcvrSec, itemName, SendQty FROM  VIEW_RcvrPending_Report   where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
            //                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  and RUserId='" + com.UserInfo.Rows[0]["UserID"].ToString() + "'";
            //            dc.nonselcetquery(query);
            //        }
            //        RPT = "rptPending_Challan_RCV.rpt";
            //    }


            //RP = new ReportViwer("Department Challan Auditing", dt, RPT,"");
            //RP.Show();
            IntUserId = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");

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
                          + "' SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept,RcvrSec, itemName, SendQty FROM  VIEW_UserWiseSdrRcvr_Challan_Report  where gpdate between '"
                          + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                          + "' AND SdrDept='" + cbodept.SelectedValue + "'";

                dt = dc.selectquery(query);
                RPT = "rptUserWiseSend.rpt";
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

                query = "Select * from AdviceofDespatch_Report_UP where gpno= '" + cboChallanNo.SelectedValue + "'  and  compid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                dt = dc.selectquery(query);

                RPT = "rptAdviceofDespatch_TEMP_UP.rpt";
            }



            RP = new ReportViwer("Outcompany Send Challan", dt, RPT, "");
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

            query = "SELECT distinct gpno FROM VIEW_GP_NO Where compid='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                                   + "' AND Entrydate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and DEPT='" + cbodept.SelectedValue + "' ORDER BY GPNO";
            dt = dc.selectquery(query);

            cboChallanNo.DataSource = dc.selectquery(query);
            cboChallanNo.ValueMember = "gpno";
            cboChallanNo.DisplayMember = "gpno";
            cboChallanNo.SelectedIndex = -1;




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

        private void cbodept_SelectedIndexChanged(object sender, EventArgs e)
        {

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
