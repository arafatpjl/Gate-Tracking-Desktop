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
    public partial class frmcnfupdate : Form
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

        public frmcnfupdate()
        {
            InitializeComponent();
        }

        private void frmcnfupdateName_Load(object sender, EventArgs e)
        {

 

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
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
            DialogResult YesNO = MessageBox.Show("Do you want to Update ?", "confirmation !", MessageBoxButtons.YesNo);
            if (YesNO.ToString() == "Yes")
            {

                query = "UPDATE receiver_gate SET receiver_gate.RGSIGN=1  where receiver_gate.rggpid in(select gpid from Challan_Main inner join Receiver_Gate on Challan_main.MSID=Receiver_Gate.RGCompid and Challan_main.GPID = Receiver_Gate.RGGPID "
                       + " INNER JOIN SENDER_GATE ON SENDER_GATE.SGGPID=Receiver_Gate.RGGPID where gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' and Challan_main.MSID=9 AND  SENDER_GATE.SGSIGN=1)";
                dc.nonselcetquery(query);
                MessageBox.Show("Data Successfully Update");
                txtFromDate.Text = "";
                txtToDate.Text = "";
                txtFromDate.Focus();
            }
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
