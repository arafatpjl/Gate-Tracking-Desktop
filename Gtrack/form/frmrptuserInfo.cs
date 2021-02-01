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
    public partial class frmrptuserInfo : Form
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

        public frmrptuserInfo()
        {
            InitializeComponent();
        }

        private void frmrptuserInfoName_Load(object sender, EventArgs e)
        {
            cboChallanNo.Enabled = false;
            cbousername.Enabled = false;
            cbocompany.Enabled = false;
            

            query = "SELECT CompID,CompName FROM Company_Information ORDER BY compid";
            cbocompany.DataSource = dc.selectquery(query);
            cbocompany.ValueMember = "CompID";
            cbocompany.DisplayMember = "CompName";
            cbocompany.SelectedIndex = -1;
            //this.cbocompany.SelectedIndexChanged += new System.EventHandler(this.cbocompany_SelectedIndexChanged);


            query = "SELECT Userid,UserName FROM Sys_User_Name_UP Where YsnActive=0 AND compid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' order by UserName";
            cbousername.DataSource = dc.selectquery(query);
            cbousername.ValueMember = "Userid";
            cbousername.DisplayMember = "UserName";
            cbousername.SelectedIndex = -1;
            this.cbousername.SelectedIndexChanged += new System.EventHandler(this.cbousername_SelectedIndexChanged);
            

        }
        private void cbousername_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboChallanNo.Enabled = true;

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
            if (optReceivedchallan.Checked == false && optSendChallan.Checked == false)
            {
                MessageBox.Show("Select Challan  Type");
                //itmtype.Focus();
                return;
            }
          

            cboChallanNo.Enabled = true;
            cboChallanNo.Text = "";
            if (optSendChallan.Checked == true)
            {
                query = "SELECT distinct gpno,GPID  FROM VIEW_GP_NO Where compid='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' and Userid=" + cbousername.SelectedValue + " and Entrydate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";

                cboChallanNo.DataSource = dc.selectquery(query);
                cboChallanNo.ValueMember = "gpno";
                cboChallanNo.DisplayMember = "gpno";
                cboChallanNo.SelectedIndex = -1;

            }
            else if ((optReceivedchallan.Checked == true))
            {
                query = "SELECT distinct GPID,gpno FROM VIEW_GP_NO Where compid=" + cbocompany.SelectedValue + " and RUserid=" + cbousername.SelectedValue + " and Entrydate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' ";
                cboChallanNo.DataSource = dc.selectquery(query);
                cboChallanNo.ValueMember = "gpno";
                cboChallanNo.DisplayMember = "gpno";
                cboChallanNo.SelectedIndex = -1;
            }



        }

        private void btnpreview_Click(object sender, EventArgs e)
        {

            ReportViwer RP;

            DataTable dt = new DataTable();

            if (optSendChallan.Checked == false && optReceivedchallan.Checked == false)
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
            if (cbousername.Text == "")
            {
                MessageBox.Show("Select User Name");
                cbousername.Focus();
                return;
            }
            if (cboChallanNo.SelectedIndex == -1)
            {
                MessageBox.Show("Select Challan No");
                return;
            }
            if (optSendChallan.Checked == true)
            {
                if ((cboChallanNo.Text == "") && (cbousername.SelectedValue == "") && (txtFromDate.Text == "") && (txtToDate.Text == ""))
                {
                    MessageBox.Show("Data Blank");
                    //itmtype.Focus();
                    return;
                }
               
            }
            if (optReceivedchallan.Checked == true)
            {
                if ( (cbocompany.Text == "") || (cbousername.SelectedValue == "") && (txtFromDate.Text == "") && (txtToDate.Text == ""))
                {
                    MessageBox.Show("Data Blank");
                    //itmtype.Focus();
                    return;
                }
            }
            
               

                   if (optSendChallan.Checked == true)
                   {
                       if (cbousername.Text != "" && cboChallanNo.Text == "")
                       {

                           query = "Select * from VIEW_UserWiseSdrRcvr_Challan_Report  WHERE SdrCompId='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                                   + "' AND gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' AND UserID=" + cbousername.SelectedValue + "  ORDER BY GPNO";
                           dt = dc.selectquery(query);

                           RPT = "rptUserWiseSend.rpt";
                         
                       }
                       else if ((cbousername.Text != "") && (cboChallanNo.Text != ""))
                       {
                           query = "Select * from AdviceofDespatch_Report_UP  WHERE COMPID='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'  and gpno='" + cboChallanNo.SelectedValue + "'";
                           dt = dc.selectquery(query);

                           RPT = "rptAdviceofDespatch_TEMP_UP.rpt";
                       }
                   }
                       else if (optReceivedchallan.Checked == true)
                       {
                           if (cbocompany.Text == "")
                           {
                               MessageBox.Show("Select User Name");
                               cbocompany.Focus();
                               return;
                           }
                           if (cbousername.Text != "" && cboChallanNo.Text == "")
                           {

                               query = "Select * from VIEW_UserWiseSdrRcvr_Challan_Report  WHERE SdrCompId=" + cbocompany.SelectedValue
                                       + " AND gpdate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "' AND RUserID=" + cbousername.SelectedValue + "  and MSID=" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "";
                               dt = dc.selectquery(query);

                               RPT = "rptUserWiseRCVR.rpt";

                           }
                           else if ((cbousername.Text != "") && (cboChallanNo.Text != ""))
                           {
                               query = "Select * from AdviceofDespatch_Report_UP  WHERE MSID=" + com.CompanyInfo.Rows[0]["CompID"].ToString() + " AND   and gpno='" + cboChallanNo.SelectedValue + "' ";
                               dt = dc.selectquery(query);

                               RPT = "rptAdviceofDespatch_TEMP_UP.rpt";
                           }




                           //RPT = "rptAdviceofDespatch_TEMP.rpt";
                       

         
                   }
                   //else if (optReceivedchallan.Checked == true)
                   //{
                   //    RPT = "rptAdviceofDespatch_TEMP.rpt";
                   //}

                   

                RP = new ReportViwer("All User Challan Info", dt, RPT,"");
                RP.Show();



            
        }
        private void optSendChallan_Click(object sender, EventArgs e)
        {
            cbocompany.SelectedItem = null;
            cbocompany.Enabled = false;
            cboChallanNo.DataSource = null;
            cboChallanNo.Enabled = true;
            cbousername.Enabled = true;
        }

        private void optReceivedchallan_Click(object sender, EventArgs e)
        {
            cbocompany.Enabled = true;
            cboChallanNo.Enabled = true;
            cbousername.Enabled = true;

            cboChallanNo.DataSource = null;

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
