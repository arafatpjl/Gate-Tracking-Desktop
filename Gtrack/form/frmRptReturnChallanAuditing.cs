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
    public partial class frmRptReturnChallanAuditing : Form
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

        public frmRptReturnChallanAuditing()
        {
            InitializeComponent();
        }

        private void frmRptReturnChallanAuditingName_Load(object sender, EventArgs e)
        {
            OptPend.Enabled = false;
            OptRcvd.Enabled = false;

 

        }

        private void btnpreview_Click(object sender, EventArgs e)
        {

            ReportViwer RP;

            DataTable dt = new DataTable();
            if (optRcvr.Checked == false && optSdr.Checked == false)
            {
                MessageBox.Show("Select Host  Type");
                //itmtype.Focus();
                return;
            }
            if (OptPend.Checked == false && OptRcvd.Checked == false)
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

            query = "Select Permission FROM Challan_User_Permission WHERE Userid='" + com.UserInfo.Rows[0]["UserID"].ToString() + "'";
            dt = dc.selectquery(query);

            if ((dt.Rows.Count > 0))
            {

                Permission = int.Parse (dt.Rows[0]["Permission"].ToString());

                if (optSdr.Checked == true && OptPend.Checked == true)
                {
                    //query = "Truncate Table Temp_SdrReturnPending_Report";
                    //dc.nonselcetquery(query);

                    if (Permission == 0)
                    {

                            query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                    + " RcvrSec, itemName, SendQty FROM  VIEWReturnChallanSdrPending  WHERE gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                            dt = dc.selectquery(query);
                        
                    }
                    else if (Permission == 1)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                    + " RcvrSec, itemName, SendQty FROM  VIEWReturnChallanSdrPending  WHERE gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  and SdrSec='" + FindUserDept(IntUserId) + "'  ";
                        dt = dc.selectquery(query);
                    }
                    RPT = "rptPending_ReturnChallan_SND_UP.rpt";

                }

                else if (optRcvr.Checked == true && OptPend.Checked == true)
                {
                    //query = "Truncate Table Temp_ReturnRcvrPending_Report";
                    //dc.nonselcetquery(query);

                    if (Permission == 0)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEW_ReturnRcvrPending_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='" 
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  ";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEW_ReturnRcvrPending_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  and RcvrSec='" + FindUserDept(IntUserId) + "'  ";
                        dt = dc.selectquery(query);
                    }
                    RPT = "rptPending_ReturnChallan_RCV_UP.rpt";
                }

                else if (optSdr.Checked == true && OptRcvd.Checked == true)
                {

                    //query = "Truncate Table Temp_Rcvd_Return_Challan_Report";
                    //dc.nonselcetquery(query);
                    if (Permission == 0)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                 + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_Return_Challan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" 
                                 + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                 + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_Return_Challan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                                 + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and SdrSec='" + FindUserDept(IntUserId) + "' ";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 2)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                 + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_Return_Challan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                                 + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and Userid='" + com.UserInfo.Rows[0]["UserID"].ToString() + "' ";
                        dt = dc.selectquery(query);
                    }
                    RPT = "rptRcvd_Return_Challan_SND_UP.rpt";
                }


                else if (optRcvr.Checked == true && OptRcvd.Checked == true)
                {
                    //query = "Truncate Table Temp_Rcvd_Return_Challan_Report";
                    //dc.nonselcetquery(query);
                    if (Permission == 0)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_Return_Challan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='" 
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_Return_Challan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and RcvrSec='" + FindUserDept(IntUserId) + "'";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 2)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_Return_Challan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and  Userid='" + com.UserInfo.Rows[0]["UserID"].ToString() + "'";
                        dt = dc.selectquery(query);
                    }
                    RPT = "rptRcvd_Return_Challan_RCV_UP.rpt";
                }

               


            }
            else
            {
                MessageBox.Show("You have no permission");
                return;
            }


          
                RP = new ReportViwer("Return Challan Auditing", dt, RPT,"");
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
            OptRcvd.Enabled = true;

        }

        private void OptPend_Click(object sender, EventArgs e)
        {
            
        }

        private void optRcvr_Click(object sender, EventArgs e)
        {
            OptPend.Enabled = true;
            OptRcvd.Enabled = true;

        }


       
    }
}
