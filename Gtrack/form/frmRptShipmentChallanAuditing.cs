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
    public partial class frmRptShipmentChallanAuditing : Form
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
       



        public frmRptShipmentChallanAuditing()
        {
            InitializeComponent();
        }

        private void frmRptShipmentChallanAuditingName_Load(object sender, EventArgs e)
        {
            UserId = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");

          

        }
        private void btnpreview_Click(object sender, EventArgs e)
        {
            UserId = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");

            ReportViwer RP;

            DataTable dt = new DataTable();
            if (optOuter.Checked == false && optInner.Checked == false)
            {
                MessageBox.Show("Select Host  Type");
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

                if (optInner.Checked == true)
                {
                    //query = "Truncate Table Temp_SdrPending_Report";
                    //dc.nonselcetquery(query);

                    if (Permission == 0)
                    {


                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept,  "
                                   + "  ItDesc,Remarks,itemName, SendQty FROM  VIEW_ShipmentChallan_Report  WHERE gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                        dt = dc.selectquery(query);

                    }
                    else if (Permission == 1)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept,  "
                                    + "  ItDesc,Remarks,itemName, SendQty FROM  VIEW_ShipmentChallan_Report  WHERE gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  ";
                        dt = dc.selectquery(query);
                    }
                    else
                    {
                        MessageBox.Show("You have no permission");
                        return;
                    }
                    RPT = "rptShipment_OUTCMPYChallan_SND_UP.rpt";

                }

                else if (optOuter.Checked == true)
                {
                    //query = "Truncate Table Temp_RcvrPending_Report";
                    //dc.nonselcetquery(query);

                    if (Permission == 0)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, "
                                  + " ItDesc,Remarks, itemName, SendQty FROM  VIEW_OutShipmentChallan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  ";
                        dt = dc.selectquery(query);
                    }
                    else if (Permission == 1)
                    {
                        query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, "
                                  + " ItDesc,Remarks, itemName, SendQty FROM  VIEW_OutShipmentChallan_Report  where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'   ";
                        dt = dc.selectquery(query);
                    }

                    else
                    {
                        MessageBox.Show("You have no permission");
                        return;
                    }
                    RPT = "rptShipment_OUTCMPYChallan_SND_UP.rpt";
                }
                //-----------------Send Challan Show Korer jnno


                else
                {
                    MessageBox.Show("You have no permission");
                    return;
                }
                
                    //string Report_header="";
                    Report_header = " " + txtFromDate.Text + " to " + txtToDate.Text;
                {
                    RP = new ReportViwer("Shipment Challan Auditing", dt, RPT, "", Report_header);
                    RP.Show();
                }

                //RP = new ReportViwer("Challan Auditing", dt, RPT,"");
                //RP.Show();

            }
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
            
        }

        private void optRcvr_Click(object sender, EventArgs e)
        {
           
        }

       


     
       
    }
}
