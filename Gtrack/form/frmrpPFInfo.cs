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
    public partial class frmrpPFInfo : Form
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

        public frmrpPFInfo()
        {
            InitializeComponent();
        }

        private void frmrpPFInfoName_Load(object sender, EventArgs e)
        {

            Cboname.Enabled = false;
            query = "SELECT    MainBuyerName  FROM  New_Buyer ORDER BY MainBuyerName";
            Cboname.DataSource = dc.selectquery(query);
            Cboname.ValueMember = "MainBuyerName";
            Cboname.DisplayMember = "MainBuyerName";
            // cboTransactionID.Text = "";
            Cboname.SelectedIndex = -1;

            //this.Cboname.SelectedIndexChanged += new System.EventHandler(this.Cboname_SelectedIndexChanged);

        }

        private void btnpreview_Click(object sender, EventArgs e)
        {

            ReportViwer RP;

            DataTable dt = new DataTable();
            //if (optAllpf.Checked == true)
            //{
            //    if (Cboname.Text == "")
            //    {
            //        MessageBox.Show("Select Buyer Name");
            //        Cboname.Focus();
            //        return;
            //    }
            //    if (txtFromDate.Text == "" )
            //    {
            //        MessageBox.Show("Type From Date");
            //        txtFromDate.Focus();
            //        return;
            //    }

            //    if (txtToDate.Text == "")
            //    {
            //        MessageBox.Show("Type To Date");
            //        txtToDate.Focus();
            //        return;
            //    }
            //}
            if (optBuyerNameWise.Checked == false && optAllpf.Checked == false)
            {
                MessageBox.Show("Select Pf Type");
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

            if ((txtFromDate.Text != "") && (txtFromDate.Text != ""))
            {
                if (optBuyerNameWise.Checked == true)
                {
                    query = "SELECT  * FROM  dbo.New_PFNo WHERE dbo.New_PFNo.BuyerName ='" + Cboname.Text + "' AND Cr_Date BETWEEN '" + txtFromDate.Text + "' AND '" + txtToDate.Text + "' AND New_PFNo.SIGN=1";
                    dt = dc.selectquery(query);
                    RPT = "rptAllPFInformationDateWise.rpt";
                }
                if (optAllpf.Checked == true)
                {
                    query = "SELECT  * FROM  dbo.New_PFNo WHERE Cr_Date BETWEEN '" + txtFromDate.Text + "' AND '" + txtToDate.Text + "' AND New_PFNo.SIGN=1";
                    dt = dc.selectquery(query);
                    RPT = "rptAllPFInformationDateWise.rpt";
                }
            }
            else
            {
                if (optBuyerNameWise.Checked == true)
                {
                    query = "SELECT  PFNo, Qty, Description, Ref, Merchandiser FROM  dbo.New_PFNo WHERE BuyerName ='" + Cboname.Text + "' AND New_PFNo.SIGN=1";
                    dt = dc.selectquery(query);
                    RPT = "rptPFInformation.rpt";
                }
                if (optAllpf.Checked == true)
                {
                    query = "SELECT  * FROM  dbo.New_PFNo WHERE New_PFNo.SIGN=1  ORDER BY CAST(SUBSTRING(New_PFNo.PFNo, 4, 8) AS INTEGER)";
                    dt = dc.selectquery(query);
                    RPT = "rptAllPFInformation.rpt";
                }
            }
            //query = "Select Permission FROM Challan_User_Permission WHERE Userid='" + com.UserInfo.Rows[0]["UserID"].ToString() + "'";
            //dt = dc.selectquery(query);

            


          
                RP = new ReportViwer("Pf Infromation", dt, RPT,"");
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

        private void optAllpf_Click(object sender, EventArgs e)
        {
            Cboname.Enabled = false;
            //txtFromDate.Enabled = false;
            //txtToDate.Enabled = false;
        }

        private void optBuyerNameWise_Click(object sender, EventArgs e)
        {
            Cboname.Enabled = true;
            //txtFromDate.Enabled = true;
            //txtToDate.Enabled = true;

        }


       
    }
}
