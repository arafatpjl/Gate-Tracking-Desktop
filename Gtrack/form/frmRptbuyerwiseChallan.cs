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
    public partial class frmRptbuyerwiseChallan : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string iteamname = "";
        int lngLastID;
        int challantypeNO;
        string rptname;
        DataTable dt = null;
        string RPT;
       

       

        public frmRptbuyerwiseChallan()
        {
            InitializeComponent();
        }

        private void frmRptbuyerwiseChallanName_Load(object sender, EventArgs e)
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

                query = "SELECT  DISTINCT MainBuyerName FROM New_Buyer WHERE SIGN=1 ORDER BY MainBuyerName";

                cbobuyer.DataSource = dc.selectquery(query);
                cbobuyer.ValueMember = "MainBuyerName";
                cbobuyer.DisplayMember = "MainBuyerName";
                // cboTransactionID.Text = "";
                cbobuyer.SelectedIndex = -1;

            }

            catch
            {

            }

        }


        private void btnpreview_Click(object sender, EventArgs e)
        {

            ReportViwer RP;

            DataTable dt = new DataTable();
            if (OptGarments.Checked == false && OptShipment.Checked == false && OptOthgoods.Checked == false)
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

            if (cbobuyer.Text == "")
            {
                MessageBox.Show("Select Buyer Name");
                cbobuyer.Focus();
                return;
            }


            // Challan Type------------------
            if (OptShipment.Checked == true)
            {
                challantypeNO = 1;


            }
            else if
            (OptGarments.Checked == true)
            {
                challantypeNO = 2;


            }
            else if
            (OptOthgoods.Checked == true)
            {
                challantypeNO = 3;


            }

            //query = "Truncate Table Temp_Buyer_Challan_Report";
            //dc.nonselcetquery(query);


            //query = "Insert into Temp_Buyer_Challan_Report  SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName,BuyerName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
            //            + " RcvrSec, itemName, SendQty,PFNO  FROM  View_Buyer_challan_Details where SdrCompId=" + com.CompanyInfo.Rows[0]["CompID"].ToString() + " and RcvrCompName='" + cbocomname.Text + "' "
            //            + " and gpdate between '" + txtfromdate.Text + "' and '" + txttodate.Text + "' and BuyerID= '" + IS.findBuyerid(cbobuyer.SelectedValue.ToString()) + "' and ctype= " + challantypeNO + " ";
            //dc.nonselcetquery(query);

            query = "SELECT SdrCompName,RcvrCompName, GPDate, GPNo, SdrName,BuyerName, SdrEMPCode, SdrDept, SdrSec, RcvrName, RcvrEMPCode, RcvrDept, "
                        + " RcvrSec, itemName, SendQty,PFNO  FROM  View_Buyer_challan_Details where SdrCompId=" + com.CompanyInfo.Rows[0]["CompID"].ToString() + " and RcvrCompName='" + cbocomname.Text + "' "
                        + " and gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and BuyerID= '" + IS.findBuyerid(cbobuyer.SelectedValue.ToString()) + "' and ctype= " + challantypeNO + " ";
            dt = dc.selectquery(query);


            RPT = "rptBuyer_Challan_Report_UP.rpt";

            //rptname=
            RP = new ReportViwer("Buyer Challan Report", dt, RPT, "");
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

       
       
    }
}
