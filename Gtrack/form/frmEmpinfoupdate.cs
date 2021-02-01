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
    public partial class frmEmpinfoupdate : Form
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
        //string rptname;
        string UserDept;
        string UserFullName;
        string RPT;
        DataTable dt = null;
       

        DataGridViewRow rowuser;

        public frmEmpinfoupdate()
        {
            InitializeComponent();
        }

        private void frmEmpinfoupdateName_Load(object sender, EventArgs e)
        {


            try
            {
                query = "SELECT CompID,CompName FROM Company_Information ORDER BY compid";

                cbocomname.DataSource = dc.selectquery(query);
                cbocomname.ValueMember = "CompName";
                cbocomname.DisplayMember = "CompName";
                // cboTransactionID.Text = "";
                cbocomname.SelectedIndex = -1;

                //this.cbocomname.SelectedIndexChanged += new System.EventHandler(this.cbocomname_SelectedIndexChanged);

                //query = "SELECT  DISTINCT MainBuyerName FROM New_Buyer WHERE SIGN=1 ORDER BY MainBuyerName";

               

            }

            catch
            {

            }

        }

        private void btnpreview_Click(object sender, EventArgs e)
        {
            if (optSdr.Checked == false && optRcvr.Checked == false )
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
            if (cbocomname.Text == "")
            {
                MessageBox.Show("Select Company Name");
                cbocomname.Focus();
                return;
            }

            IntUserId = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");

            ReportViwer RP;

            DataTable dt = new DataTable();
            if (optRcvr.Checked == false && optSdr.Checked == false)
            {
                MessageBox.Show("Select Host  Type");
                //itmtype.Focus();
                return;
            }
          
              

                if (optSdr.Checked == true)
                {
                    query = "Truncate Table Temp_SdrPending_Report";
                    dc.nonselcetquery(query);

                   

                       
                            query = "Insert into Temp_SdrPending_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                   + " RcvrSec, itemName, SendQty FROM  View_companywise_dateWise_Allchallan  WHERE gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                                   + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and sdrcompid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  and SdrDept='" + FindUserDept(IntUserId) + "' and RcvrCompName='" + cbocomname.Text + "' ";
                            dc.nonselcetquery(query);


                            RPT = "rptCompany_Challan_SND.rpt";

                }
                else if (optRcvr.Checked == true)
                {
                    query = "Truncate Table Temp_RcvrPending_Report";
                    dc.nonselcetquery(query);

                   

                       
                            query = "Insert into Temp_SdrPending_Report   SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                                   + " RcvrSec, itemName, SendQty FROM  View_companywise_dateWise_Allchallan  WHERE gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and sdrcompid='"
                                   + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and  RcvrName='" + FindRcvrName(IntUserId) + "' and SdrCompName='" + cbocomname.Text + "' ";
                            dc.nonselcetquery(query);

                            RPT = "rptCompany_Challan_RCV.rpt";

                }

     

            RP = new ReportViwer("Challan All Company", dt, RPT,"");
            RP.Show();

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
        public string FindRcvrName(int userid)
        {
            query = "Select UserFullName from  Sys_User_Name_UP Where UserId=" + userid + " AND YsnActive=0 ";
            dt = dc.selectquery(query);
            if ((dt.Rows.Count > 0))
            {
                UserFullName = dt.Rows[0]["UserFullName"].ToString();
            }
            return UserFullName;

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

       
       
    }
}
