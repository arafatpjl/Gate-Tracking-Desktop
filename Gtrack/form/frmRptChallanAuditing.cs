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
    public partial class frmRptChallanAuditing : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        int UserId;
        int Permission;
        string UserDept;
        string RPT;
        DataTable dt = null;
        string Report_header = "";
       



        public frmRptChallanAuditing()
        {
            InitializeComponent();
        }

        private void frmRptChallanAuditingName_Load(object sender, EventArgs e)
        {
            UserId = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");

            OptPend.Enabled = false;
            OptShort.Enabled = false;
            OptRcvd.Enabled = false;
            optsend.Enabled = false;

        }
        private void btnpreview_Click(object sender, EventArgs e)
        {
            UserId = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");

            ReportViwer RP;

            DataTable dt = new DataTable();
            if (optRcvr.Checked == false && optSdr.Checked == false)
            {
                MessageBox.Show("Select Host  Type");
                //itmtype.Focus();
                return;
            }
            if (OptPend.Checked == false && OptShort.Checked == false && OptRcvd.Checked == false && optsend.Checked == false)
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
            

            query = "Select Permission FROM Challan_User_Permission WHERE Userid=" + UserId + "";
            dt = dc.selectquery(query);

            if ((dt.Rows.Count > 0))
            {

                Permission = int.Parse(dt.Rows[0]["Permission"].ToString());


                //------------Pending Challan show er jnno

                if (optSdr.Checked == true && OptPend.Checked == true)
                {
                    //query = "Truncate Table Temp_SdrPending_Report";
                    //dc.nonselcetquery(query);

                    if (Permission == 0)
                    {

                      
                         query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                    + " RcvrSec, itemName, SendQty FROM  VIEWChallanSdrPending  WHERE gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                         dt = dc.selectquery(query);
                       
                    }
                    else if (Permission == 1)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                    + " RcvrSec, itemName, SendQty FROM  VIEWChallanSdrPending  WHERE gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  and SdrSec='" + FindUserDept(UserId) + "' ";
                        dt = dc.selectquery(query);
                    }
                    RPT = "rptPending_Challan_SND_UP.rpt";

                }

                else if (optRcvr.Checked == true && OptPend.Checked == true)
                {
                    //query = "Truncate Table Temp_RcvrPending_Report";
                    //dc.nonselcetquery(query);

                    if (Permission == 0)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEWChallanRcvrPending  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  ";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEWChallanRcvrPending  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  and RcvrSec='" + FindUserDept(UserId) + "'  ";
                        dt = dc.selectquery(query);
                    }
                    RPT = "rptPending_Challan_RCV_UP.rpt";
                }
                    //-----------------Send Challan Show Korer jnno

                else if (optSdr.Checked == true && optsend.Checked == true)
                {

                    //query = "Truncate Table Temp_Rcvd_Challan_Report";
                    //dc.nonselcetquery(query);
                    if (Permission == 0)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                 + " RcvrSec, itemName, SendQty FROM  VIEWChallanSenderSend  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                                 + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                 + " RcvrSec, itemName, SendQty FROM  VIEWChallanSenderSend where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                                 + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and SdrSec='" + FindUserDept(UserId) + "' ";
                        dt = dc.selectquery(query);
                    }
                    
                    RPT = "rptSend_Challan_SND_UP.rpt";
                }


                else if (optRcvr.Checked == true && optsend.Checked == true)
                {
                    //query = "Truncate Table Temp_Rcvd_Challan_Report";
                    //dc.nonselcetquery(query);
                    if (Permission == 0)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEWChallanSenderRCVD  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEWChallanSenderRCVD where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and RcvrSec='" + FindUserDept(UserId) + "'";
                        dt = dc.selectquery(query);
                    }
                    
                    RPT = "rptSend_Challan_RCV_UP.rpt";
                }
                //-----------------received Challan Show Korer jnno

                else if (optSdr.Checked == true && OptRcvd.Checked == true)
                {

                    //query = "Truncate Table Temp_Rcvd_Challan_Report";
                    //dc.nonselcetquery(query);
                    if (Permission == 0)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                 + " RcvrSec, itemName, SendQty FROM  VIEWChallanRcvrSend  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                                 + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                 + " RcvrSec, itemName, SendQty FROM  VIEWChallanRcvrSend where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                                 + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and SdrSec='" + FindUserDept(UserId) + "' ";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 2)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                 + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_ChallanSdrGate_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                                 + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and Userid='" + com.UserInfo.Rows[0]["UserID"].ToString() + "' ";
                        dt = dc.selectquery(query);
                    }
                    RPT = "rptRcvd_Challan_SND_UP.rpt";
                }


                else if (optRcvr.Checked == true && OptRcvd.Checked == true)
                {
                    //query = "Truncate Table Temp_Rcvd_Challan_Report";
                    //dc.nonselcetquery(query);
                    if (Permission == 0)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEWChallanRcvrReceived  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEWChallanRcvrReceived  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and RcvrSec='" + FindUserDept(UserId) + "'";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 2)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                  + " RcvrSec, itemName, SendQty FROM  VIEW_Rcvd_ChallanRcvrGate_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and MSID='"
                                  + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and  Userid='" + com.UserInfo.Rows[0]["UserID"].ToString() + "'";
                        dt = dc.selectquery(query);
                    }
                    RPT = "rptRcvd_Challan_RCV_UP.rpt";
                }
                //-----------------Short Challan Show Korer jnno

                else if (optSdr.Checked == true && OptShort.Checked == true)
                {
                    query = "Truncate Table Temp_Qty_Short_Report";
                    dc.nonselcetquery(query);
                    if (Permission == 0)
                    {
                        query = "EXEC SP_SDRCHALLAN_QTY_SHORT_REPORT '" + txtFromDate.Text + "' , '" + txtToDate.Text + "', '" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "','" + FindUserDept(UserId) + "',0";
                        dc.nonselcetquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "EXEC SP_SDRCHALLAN_QTY_SHORT_REPORT '" + txtFromDate.Text + "' , '" + txtToDate.Text + "', '" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "','" + FindUserDept(UserId) + "',1";
                        dc.nonselcetquery(query);
                    }
                    RPT = "rptShort_Challan_SND.rpt";
                }

                else if (optRcvr.Checked == true && OptShort.Checked == true)
                {
                    query = "Truncate Table Temp_Qty_Short_Report";
                    dc.nonselcetquery(query);
                    if (Permission == 0)
                    {
                        query = "EXEC SP_SDRCHALLAN_QTY_SHORT_REPORT '" + txtFromDate.Text + "' , '" + txtToDate.Text + "', '" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "','" + FindUserDept(UserId) + "',0";
                        dc.nonselcetquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "EXEC SP_SDRCHALLAN_QTY_SHORT_REPORT '" + txtFromDate.Text + "' , '" + txtToDate.Text + "', '" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "','" + FindUserDept(UserId) + "',1";
                        dc.nonselcetquery(query);
                    }
                    RPT = "rptShort_Challan_RCV.rpt";
                }


            }
            else
            {
                MessageBox.Show("You have no permission");
                return;
            }
            if (OptShort.Checked == true)
            {
                
                Report_header = " " + txtFromDate.Text + " to " + txtToDate.Text;
                RP = new ReportViwer("Short Challan Auditing", dt, RPT, "", Report_header);
                RP.Show();
            }
            else
                //string Report_header="";
                Report_header = " " + txtFromDate.Text + " to " + txtToDate.Text;
            {
                RP = new ReportViwer("Challan Auditing", dt, RPT, "", Report_header);
                RP.Show();
            }

            //RP = new ReportViwer("Challan Auditing", dt, RPT,"");
            //RP.Show();

        }

      
        private void cboItem_Click(object sender, EventArgs e)
        {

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


        private void cmbname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void optSdr_Click(object sender, EventArgs e)
        {
            OptPend.Enabled = true;
            OptShort.Enabled = true;
            OptRcvd.Enabled = true;
            optsend.Enabled = true;
        }

        private void optRcvr_Click(object sender, EventArgs e)
        {
            OptPend.Enabled = true;
            OptShort.Enabled = true;
            OptRcvd.Enabled = true;
            optsend.Enabled = true;
        }

       


     
       
    }
}
