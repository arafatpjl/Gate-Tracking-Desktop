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
    public partial class frmReturnreport : Form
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

        public frmReturnreport()
        {
            InitializeComponent();
        }

        private void frmReturnreportName_Load(object sender, EventArgs e)
        {

 

        }


        private void btnpreview_Click(object sender, EventArgs e)
        {
            ReportViwer RP;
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
            
                query = "Select Returndate,Ittype,Gpdate,GPQty,sCompName,rCompName,GPNo from Challan_info WHERE CompID='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and returnable='YES'  and Returndate <>'1-Jan-1900' And gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                dt = dc.selectquery(query);

                RPT = "rptreturnable.rpt";

                RP = new ReportViwer("Return Challan Report", dt, RPT, query);
                RP.Show();
               
                //txtFromDate.Text = "";
                //txtToDate.Text = "";
                //txtFromDate.Focus();
            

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
