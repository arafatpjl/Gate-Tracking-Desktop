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
    public partial class frmRptOutCmpyReturnChallanAuditing : Form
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

        public frmRptOutCmpyReturnChallanAuditing()
        {
            InitializeComponent();
        }

        private void frmRptOutCmpyReturnChallanAuditingName_Load(object sender, EventArgs e)
        {
            optsend.Enabled = false;
            OptPend.Enabled = false;
            optrcvd.Enabled = false;

 

        }

        private void btnpreview_Click(object sender, EventArgs e)
        {

            ReportViwer RP;

            DataTable dt = new DataTable();
            if ( optSdr.Checked == false)
            {
                MessageBox.Show("Select Host  Type");
                //itmtype.Focus();
                return;
            }
            if (OptPend.Checked == false && optsend.Checked == false && optrcvd.Checked == false)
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




                if (optSdr.Checked == true && OptPend.Checked == true)
                {
                    

                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                               + " RcvrSec, itemName, SendQty FROM  VIEWOUTCMPYReturnChallanSdrPending   where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                              + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  ";

                        dt = dc.selectquery(query);


                        RPT = "rptPending_OUTCMPY_Return_Challan_SND.rpt";
                }
                else if (optSdr.Checked == true && optsend.Checked == true)
                {
                    


                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                               + " RcvrSec, itemName, SendQty FROM  VIEWOUTCMPYReturnChallanSdrSend   where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                              + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  ";
                        dt = dc.selectquery(query);


                        RPT = "rptUserWiseReturnOUTCMPYSend.rpt";
                }
                else if (optSdr.Checked == true && optrcvd.Checked == true)
                {



                    query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                           + " RcvrSec, itemName, SendQty FROM  VIEWOUTCMPYReturnChallanSdrReceived   where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                          + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  ";
                    dt = dc.selectquery(query);


                    RPT = "rptSending_OUTCMPY_Return_Challan_Received.rpt";
                }




                RP = new ReportViwer("OutCompany Challan Auditing", dt, RPT,"");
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

        private void optSdr_Click(object sender, EventArgs e)
        {
            OptPend.Enabled = true;
            optrcvd.Enabled = true;
            optsend.Enabled = true;
        }


       
    }
}
