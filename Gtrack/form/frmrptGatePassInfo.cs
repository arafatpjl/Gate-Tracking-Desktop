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
    public partial class frmrptGatePassInfo : Form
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

        public frmrptGatePassInfo()
        {
            InitializeComponent();
        }

        private void frmrptGatePassInfoName_Load(object sender, EventArgs e)
        {

 

        }

        private void btnpreview_Click(object sender, EventArgs e)
        {

            ReportViwer RP;

            DataTable dt = new DataTable();
            if (optBalance.Checked == false && optChallanNo.Checked == false)
            {
                MessageBox.Show("Select Host  Type");
                //itmtype.Focus();
                return;
            }
            if (optDailyShip.Checked == false && optDailyShipSum.Checked == false)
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

                if (optChallanNo.Checked == true && optDailyShip.Checked == true)
                {
                    query = "Truncate Table Temp_SdrReturnPending_Report";
                    dc.nonselcetquery(query);

                    if (Permission == 0)
                    {

                            query = "Insert into Temp_SdrReturnPending_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                    + " RcvrSec, itemName, SendQty FROM  VIEWReturnChallanSdrPending  WHERE gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                            dc.nonselcetquery(query);
                        
                    }
                    else if (Permission == 1)
                    {
                        query = "Insert into Temp_SdrReturnPending_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                    + " RcvrSec, itemName, SendQty FROM  VIEWReturnChallanSdrPending  WHERE gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  and SdrSec='" + FindUserDept(IntUserId) + "'  ";
                        dc.nonselcetquery(query);
                    }
                    RPT = "rptPending_ReturnChallan_SND.rpt";

                }

                else if (optBalance.Checked == true && optDailyShip.Checked == true)
                {
                    query = "Truncate Table Temp_ReturnRcvrPending_Report";
                    dc.nonselcetquery(query);

                    if (Permission == 0)
                    {
                        query = "Insert into Temp_ReturnRcvrPending_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEW_ReturnRcvrPending_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='" 
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  ";
                        dc.nonselcetquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "Insert into Temp_ReturnRcvrPending_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEW_ReturnRcvrPending_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  and RcvrSec='" + FindUserDept(IntUserId) + "'  ";
                        dc.nonselcetquery(query);
                    }
                    RPT = "rptPending_ReturnChallan_RCV.rpt";
                }

                else if (optChallanNo.Checked == true && optDailyShipSum.Checked == true)
                {

                    query = "Truncate Table Temp_Rcvd_Return_Challan_Report";
                    dc.nonselcetquery(query);
                    if (Permission == 0)
                    {
                        query = "Insert into Temp_Rcvd_Return_Challan_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                 + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_Return_Challan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" 
                                 + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                        dc.nonselcetquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "Insert into Temp_Rcvd_Return_Challan_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                 + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_Return_Challan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                                 + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and SdrSec='" + FindUserDept(IntUserId) + "' ";
                        dc.nonselcetquery(query);
                    }
                    else if (Permission == 2)
                    {
                        query = "Insert into Temp_Rcvd_Return_Challan_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                 + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_Return_Challan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                                 + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and Userid='" + com.UserInfo.Rows[0]["UserID"].ToString() + "' ";
                        dc.nonselcetquery(query);
                    }
                    RPT = "rptRcvd_Return_Challan_SND.rpt";
                }


                else if (optBalance.Checked == true && optDailyShipSum.Checked == true)
                {
                    query = "Truncate Table Temp_Rcvd_Return_Challan_Report";
                    dc.nonselcetquery(query);
                    if (Permission == 0)
                    {
                        query = "Insert into Temp_Rcvd_Return_Challan_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_Return_Challan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='" 
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                        dc.nonselcetquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "Insert into Temp_Rcvd_Return_Challan_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_Return_Challan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and RcvrSec='" + FindUserDept(IntUserId) + "'";
                        dc.nonselcetquery(query);
                    }
                    else if (Permission == 2)
                    {
                        query = "Insert into Temp_Rcvd_Return_Challan_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_Return_Challan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and  Userid='" + com.UserInfo.Rows[0]["UserID"].ToString() + "'";
                        dc.nonselcetquery(query);
                    }
                    RPT = "rptRcvd_Return_Challan_RCV.rpt";
                }

               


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


       
    }
}
