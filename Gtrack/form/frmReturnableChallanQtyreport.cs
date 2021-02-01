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
    public partial class frmReturnableChallanQtyreport : Form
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
        string query_Delete;
        string UserDept;
        string RPT;
        DataTable dt = null;
       

        DataGridViewRow rowuser;

        public frmReturnableChallanQtyreport()
        {
            InitializeComponent();
        }

        private void frmReturnableChallanQtyreportName_Load(object sender, EventArgs e)
        {

 

        }

        private void btnpreview_Click(object sender, EventArgs e)
        {

            ReportViwer RP;

            DataTable dt = new DataTable();
            if (OptNotReturn.Checked == false && OptShort.Checked == false && OptAllQtyReturn.Checked == false)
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

            if (OptNotReturn.Checked == true)
            {
                query = "select * from view_NotReturnQty WHERE COMPID='" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                         + "' AND gpdate between '" + txtFromDate + "' and '" + txtToDate + "' ORDER BY GPDate";
                dt = dc.selectquery(query);

                // query_Delete = "Delete from  Temp_ReturnCal";
                // dc.nonselcetquery(query_Delete);

                // //query_Delete = "Delete from  Temp_RecReturnCal";
                // //dc.nonselcetquery(query_Delete);

                //query = "Insert into Temp_ReturnCal  SELECT dbo.New_GP.GPID, dbo.Challan_Main.GPDate, dbo.Challan_Main.ReturnDate,'"
                //        + "'  dbo.Challan_Sub.itemID, SUM(dbo.Challan_Sub.GPQty) AS GPQty FROM  dbo.New_GP INNER JOIN dbo.Challan_Main ON '" 
                //        + "' dbo.New_GP.GPID = dbo.Challan_Main.GPID INNER JOIN  dbo.Challan_Sub ON dbo.New_GP.GPID = dbo.Challan_Sub.GPID '"
                //        + "' WHERE (dbo.Challan_Main.Returnable = 'Yes') AND (dbo.Challan_Main.GPDate between '" + txtFromDate.Text + "' and '" 
                //        + txtToDate.Text + "')   GROUP BY dbo.Challan_Sub.itemID, dbo.New_GP.GPID, dbo.Challan_Main.GPDate, dbo.Challan_Main.ReturnDate";

                //dc.nonselcetquery(query);

                //query = "Insert into Temp_RecReturnCal SELECT dbo.New_GP.GPID, dbo.Return_Challan_Main.GPDate, dbo.Return_Challan_Main.ReturnDate,'"
                //        + "'  dbo.Return_Challan_Sub.itemID, SUM(dbo.Return_Challan_Sub.GPQty) As RGPQty,sum(dbo.Return_Challan_Sub.RecQty) as RecQty FROM  dbo.New_GP INNER JOIN dbo.Return_Challan_Main ON '" 
                //        + "' dbo.New_GP.GPID = dbo.Return_Challan_Main.GPID INNER JOIN  dbo.Return_Challan_Sub ON dbo.New_GP.GPID = dbo.Return_Challan_Sub.GPID '"
                //        + "' WHERE (dbo.Return_Challan_Sub.deleterow=0) AND (dbo.Return_Challan_Main.GPDate between '" + txtFromDate.Text + "' and '" 
                //        + txtToDate.Text + "')   GROUP BY dbo.Return_Challan_Sub.itemID,dbo.New_GP.GPID, dbo.Return_Challan_Main.GPDate, dbo.Return_Challan_Main.ReturnDate";

                //dc.nonselcetquery(query);

                 RPT = "rptnotreturnableQty.rpt";
                
            }
            else if (OptShort.Checked == true)
            {
                query = "select * from View_ReturnChallanQty WHERE COMPID='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' AND (GPQTY -RGPQTY) <> 0 AND RecQty > 0 ORDER BY GpDate ";
                dt = dc.selectquery(query);
                 RPT = "rptreturnableQty.rpt";

            }
            else if (OptAllQtyReturn.Checked == true)
            {
                 query = "select * from View_ReturnChallanQty WHERE COMPID='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' AND (GPQTY -RGPQTY)=0 AND RecQty > 0 ORDER BY GpDate ";
                 dt = dc.selectquery(query);
                 RPT = "rptreturnableQty.rpt";
            }

    
                RP = new ReportViwer("Return Challan Qty Report", dt, RPT,"");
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
