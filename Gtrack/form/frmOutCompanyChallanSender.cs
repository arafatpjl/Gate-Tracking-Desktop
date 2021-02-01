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
    public partial class frmOutCompanyChallanSender : Form
    {

        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();

        DataTable dt = null;
        DataTable dto = null;

        string query = "";
        string strGPNO = "";
        int userid;
        int RSCompid;
        int intdid;
        int challantypeNO;
        string challantype;
        string strcompid;
        int intEMB;
        string StrEmb = "";
        int IntPack;
        string StrPack = "";
        string StrPalNO = "";
        string Receiver_empid_mail = "";
        string Sender_empid_mail = "";
        string empname;
        string designation;
        string Sender_code;
        string compid;
        string department;
        string section;
        string mailId;
        string HeadmailId;
        string slno;
        int i = 0;
        int RowIndex = 0;
        string query_main = "";
        string rptname;
        string EMBNo = "";
        int Newgpid;
        string Com_short_name = "";
        string emb_pkg = "";
        int inout;
        string Returnable;
        string PurpsComid;
        string query_Challan_Update;
        string query_Challan_Sub_Edit;
        int OptSign;
        string Search_PfId = "";
        string User_dept_name = "";
        string intcompid;

        public frmOutCompanyChallanSender()
        {
            InitializeComponent();
        }


        private void frmOutCompanyChallanSender_Load(object sender, EventArgs e)
        {
            cmdShow.Enabled = false;
            txtGPDate.Text = IS.FindGpdate();
            PurpsComid = " " + com.CompanyInfo.Rows[0]["CompID"].ToString() + " ";
            TxtComid3.Text = " " + com.CompanyInfo.Rows[0]["CompID"].ToString() + " ";
            TxtComid.Text = " " + com.CompanyInfo.Rows[0]["CompID"].ToString() + " ";
            userid = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");
            strcompid = "" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "";
            btncelldelete.Enabled = false;
            btndelete.Enabled = false;
            txtRDate.Enabled = false;
            //optinner.Checked = true;
            TxtIn.Text = " " + DateTime.Now.ToString("hh:mm") + " ";
            IS.addPurposeid(Cbopurpose, PurpsComid, userid);
            optinner.Checked = true;
            TxtIn.Enabled = false;
            chkOthers.Enabled = false;

            query = @"SELECT Sys_User_Name_UP.Others_Active  FROM  Sys_User_Name_UP  where sys_user_name_UP.UserID=" + userid + " and Others_Active=1 ";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                chkOthers.Enabled = true;
            }

            //if (int.Parse(strcompid.ToString()) == 3)
            //{

            query = @"SELECT Sys_User_Name_UP.DEPT  FROM  Sys_User_Name_UP  where sys_user_name_UP.UserID=" + userid + " ";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                User_dept_name = dt.Rows[0]["DEPT"].ToString();
            }
            if (User_dept_name == "EMBROIDERY")
            {
                pal.Visible = true;
                ChkEmb.Enabled = true;
                ChkPak.Enabled = false;
            }
            else if (User_dept_name == "PACKAGING")
            {
                pal.Visible = true;
                ChkPak.Enabled = true;
                ChkEmb.Enabled = false;
            }
            //}



            try
            {


                query = "SELECT CompID,CompName FROM Out_Company_Information  WHERE DELETEROW=0 ORDER BY compName";

                cboofms.DataSource = dc.selectquery(query);
                cboofms.ValueMember = "CompID";
                cboofms.DisplayMember = "CompName";
                cboofms.SelectedIndex = -1;
                this.cboofms.SelectedIndexChanged += new System.EventHandler(this.cboofms_SelectedIndexChanged);


                query = "SELECT AuthID,Name FROM AuthInfo where CompID='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' AND MLEFT=0 ORDER BY authid";

                CboAuth.DataSource = dc.selectquery(query);
                CboAuth.ValueMember = "AuthID";
                CboAuth.DisplayMember = "Name";
                CboAuth.SelectedIndex = -1;



                query = "SELECT Vehicleno FROM INFOVehicle where Sign=1 ORDER BY Vehicleno";
                cbovehicleno.DataSource = dc.selectquery(query);
                cbovehicleno.ValueMember = "Vehicleno";
                cbovehicleno.DisplayMember = "Vehicleno";
                cbovehicleno.SelectedIndex = -1;



                query = "SELECT DID,DNAME FROM INFODRIVER WHERE Sign=1 ORDER BY DNAME";
                cbodname.DataSource = dc.selectquery(query);
                cbodname.ValueMember = "DID";
                cbodname.DisplayMember = "DNAME";
                cbodname.SelectedIndex = -1;

                this.cbodname.SelectedIndexChanged += new System.EventHandler(this.cbodname_SelectedIndexChanged);




                query = "SELECT itemType FROM new_Item_Type where Sign=1 ORDER BY itemType ";
                cboItemType.DataSource = dc.selectquery(query);
                cboItemType.ValueMember = "itemType";
                cboItemType.DisplayMember = "itemType";
                cboItemType.SelectedIndex = -1;

                this.cboItemType.SelectedIndexChanged += new System.EventHandler(this.cboItemType_SelectedIndexChanged);




                query = "SELECT  DISTINCT MainBuyerName FROM New_Buyer WHERE SIGN=1 ORDER BY MainBuyerName";
                cboBuyer.DataSource = dc.selectquery(query);
                cboBuyer.ValueMember = "MainBuyerName";
                cboBuyer.DisplayMember = "MainBuyerName";
                cboBuyer.SelectedIndex = -1;

                this.cboBuyer.SelectedIndexChanged += new System.EventHandler(this.cboBuyer_SelectedIndexChanged);



                query = "SELECT UnitName FROM new_Unit_Name";
                cboUnit.DataSource = dc.selectquery(query);
                cboUnit.ValueMember = "UnitName";
                cboUnit.DisplayMember = "UnitName";
                cboUnit.SelectedIndex = -1;

                cboofms.Focus();



            }

            catch
            {
            }

        }


        private void btnadd_Click(object sender, EventArgs e)
        {

            try
            {
                if (!chektext())
                {

                    return;
                }

                Search_PfId = IS.findPFID(cboPFNo.SelectedValue.ToString());

                if (cmdAdd.Text == "ADD")
                {
                    foreach (DataGridViewRow row in dgvItemEntry.Rows)
                    {
                        //if ((row.Cells["Iteam_name"].Value.ToString() == cboItemName.Text) &&  (row.Cells["Pfno"].Value.ToString() == cboPFNo.Text))

                        if ((row.Cells["Iteam_name"].Value.ToString() == cboItemName.Text) && (row.Cells["Description"].Value.ToString() == (txtDesc.Text)) && (row.Cells["Pfno"].Value.ToString() == cboPFNo.Text))
                        {
                            MessageBox.Show("Already Added this Iteam !");
                            return;
                            cboItemName.Focus();
                        }
                       


                    }
                    if (btnnew.Text == "New")
                    {
                        query = "SELECT max(SLNO) as SLNO FROM OutCmpy_Challan_Sub Where  GPID =" + cboSlno.SelectedValue + " ";

                        dt = dc.selectquery(query);
                        if ((dt.Rows.Count > 0))
                        {

                            i = int.Parse(dt.Rows[0]["SLNO"].ToString());

                        }
                        i = i + 1;
                        dgvItemEntry.Rows.Add(cboItemType.Text, cboItemName.Text, cboBuyer.Text, cboPFNo.SelectedValue.ToString(), txtDesc.Text, cboUnit.Text, txtQty.Text, txtRemarks.Text, i);


                        string query_Challan_Sub = @"INSERT INTO OutCmpy_Challan_Sub(GPID,ittype,ItemID,BuyerID,PFID,ItDesc,QtyUnit,GPQty,Remarks,SLNO,UserID,PCName,EntryDate,
                                                                EntryTime) VALUES ('" + cboSlno.SelectedValue + "','" + cboItemType.SelectedValue.ToString() + "',"
                                                                    + IS.findItemID(cboItemName.SelectedValue.ToString()) + ",'" + IS.findMainBuyerID(Search_PfId) + "',"
                                                                    + IS.findPFID(cboPFNo.SelectedValue.ToString()) + ",'" + txtDesc.Text.ToString().Replace("'", "''") + "','"
                                                                    + cboUnit.Text.ToString() + "'," + txtQty.Text.ToString() + ",'" + txtRemarks.Text.ToString().Replace("'", "''")
                                                                    + "'," + i + "," + com.UserInfo.Rows[0]["UserID"].ToString() + ",'" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),CONVERT(VARCHAR(8), getdate(), 108))";


                        query_Challan_Sub_Edit = @"INSERT INTO OutCmpy_Challan_Sub_Del_Edit(GPID,ittype,ItemID,BuyerID,PFID,ItDesc,QtyUnit,GPQty,Remarks,SLNO,UserID,PCName,EntryDate,
                                                                EntryTime) VALUES ('" + cboSlno.SelectedValue + "','" + cboItemType.SelectedValue.ToString() + "',"
                                                                + IS.findItemID(cboItemName.SelectedValue.ToString()) + "," + IS.findMainBuyerID(Search_PfId) + ","
                                                                + IS.findPFID(cboPFNo.SelectedValue.ToString()) + ",'" + txtDesc.Text.ToString().Replace("'", "''") + "','"
                                                                + cboUnit.Text.ToString() + "'," + txtQty.Text.ToString() + ",'" + txtRemarks.Text.ToString().Replace("'", "''")
                                                                + "'," + i + "," + com.UserInfo.Rows[0]["UserID"].ToString() + ",'" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),CONVERT(VARCHAR(8), getdate(), 108))";


                        query_main = query_Challan_Sub_Edit + query_Challan_Sub;
                        dc.nonselcetquery(query_main);
                        query_Challan_Sub = "";
                        query_Challan_Sub_Edit = "";

                        i = 0;
                    }
                    else
                    {



                        i = i + 1;
                        dgvItemEntry.Rows.Add(cboItemType.Text, cboItemName.Text, cboBuyer.Text, cboPFNo.SelectedValue.ToString(), txtDesc.Text, cboUnit.Text, txtQty.Text, txtRemarks.Text, i);

                    }

                }


                else
                {
                    dgvItemEntry["Iteam_Group", RowIndex].Value = cboItemType.Text;
                    dgvItemEntry["Iteam_name", RowIndex].Value = cboItemName.Text;
                    dgvItemEntry["Buyer", RowIndex].Value = cboBuyer.Text;
                    dgvItemEntry["Pfno", RowIndex].Value = cboPFNo.Text;
                    dgvItemEntry["Description", RowIndex].Value = txtDesc.Text;
                    dgvItemEntry["Unit", RowIndex].Value = cboUnit.Text;
                    dgvItemEntry["Quantity", RowIndex].Value = txtQty.Text;
                    dgvItemEntry["Remark", RowIndex].Value = txtRemarks.Text;
                    dgvItemEntry["SL", RowIndex].Value = slno;
                    cmdAdd.Text = "ADD";

                    query_Challan_Sub_Edit = @"INSERT INTO OutCmpy_Challan_Sub_Del_Edit(GPID,ittype,ItemID,BuyerID,PFID,ItDesc,QtyUnit,GPQty,Remarks,DeleteRow,SLNO,UserID,PCName,EntryDate,
                                               EntryTime) VALUES ('" + cboSlno.SelectedValue + "','" + cboItemType.SelectedValue.ToString() + "',"
                                             + IS.findItemID(cboItemName.SelectedValue.ToString()) + "," + IS.findMainBuyerID(Search_PfId) + ","
                                             + IS.findPFID(cboPFNo.SelectedValue.ToString()) + ",'" + txtDesc.Text.ToString().Replace("'", "''") + "','"
                                             + cboUnit.Text.ToString() + "'," + txtQty.Text.ToString() + ",'" + txtRemarks.Text.ToString().Replace("'", "''")
                                             + "',2," + slno + "," + com.UserInfo.Rows[0]["UserID"].ToString() + ",'" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),CONVERT(VARCHAR(8), getdate(), 108))";
                    dc.nonselcetquery(query_Challan_Sub_Edit);
                    query_Challan_Sub_Edit = "";
                }
                CAL_Total();



            }

            catch
            {

            }

            txtQty.Text = "";
            txtDesc.Text = "";
            txtRemarks.Text = "";
            btncelldelete.Enabled = false;
            Search_PfId = "";
            cboItemName.Focus();
        }




        private void dgvItemEntry_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    RowIndex = e.RowIndex;

            //    DataGridViewRow row = this.dgvItemEntry.Rows[e.RowIndex];
            //    cboItemType.Text = row.Cells["Iteam_Group"].Value.ToString();
            //    cboItemName.Text = row.Cells["Iteam_name"].Value.ToString();
            //    cboBuyer.Text = row.Cells["Buyer"].Value.ToString();
            //    cboPFNo.Text = row.Cells["Pfno"].Value.ToString();
            //    txtDesc.Text = row.Cells["Description"].Value.ToString();
            //    cboUnit.Text = row.Cells["Unit"].Value.ToString();
            //    txtQty.Text = row.Cells["Quantity"].Value.ToString();
            //    txtRemarks.Text = row.Cells["Remark"].Value.ToString();
            //    slno = row.Cells["SL"].Value.ToString();

            //    cmdAdd.Text = "Replace";
            //    if (btnnew.Text == "Edit")
            //    {
            //        btncelldelete.Enabled = true;
            //    }
            //}
        }


        // Selected challan show korer jnno-----------------------------

        private void cmdShow_Click(object sender, EventArgs e)
        {

            show();

        }
        private void show()
        {
            refresh();
            inoute.Enabled = false;
            itmtype.Enabled = false;
            btncelldelete.Enabled = false;
            dgvItemEntry.Rows.Clear();
            cmdAdd.Text = "ADD";
            if (cboSlno.Text == "")
            {
                MessageBox.Show("Select Challan SLNo");
                cboSlno.Focus();
                return;
            }

            query = "SELECT Optsign FROM OutCmpy_Challan_Main WHERE gpid =" + cboSlno.SelectedValue + " ";

            DataTable dt = dc.selectquery(query);
            if ((dt.Rows.Count > 0))
            {

                OptSign = int.Parse(dt.Rows[0]["Optsign"].ToString());

            }
            if (OptSign == 0)
            {


                query = @"SELECT  dbo.OutCmpy_Challan_Main.SenderId, dbo.OutCmpy_Challan_Main.ReceiverId, dbo.InfoEmp.EmpId, dbo.Out_Company_Information.CompName,
                     dbo.Out_Company_Information.CompAdd, dbo.OutCmpy_Challan_Main.Returnable, dbo.OutCmpy_Challan_Main.ReturnDate, dbo.OutCmpy_Challan_Main.CReceiverId,
                     dbo.InfoDriver.Dname, dbo.InfoDriver.Dlicence, dbo.OutCmpy_Challan_Main.AuthId, dbo.OutCmpy_Challan_Main.Vehicleno, dbo.OutCmpy_Challan_Main.CType, 
                     dbo.OutCmpy_Challan_Main.OutTime, dbo.OutCmpy_Challan_Sub.Ittype, dbo.new_Item_Name.itemName, dbo.New_Buyer.BuyerName, dbo.New_PFNo.PFNo, 
                     dbo.OutCmpy_Challan_Main.optsign,dbo.OutCmpy_Challan_Sub.ItDesc, dbo.OutCmpy_Challan_Sub.QtyUnit, dbo.OutCmpy_Challan_Sub.GPQty, dbo.OutCmpy_Challan_Sub.Remarks, dbo.OutCmpy_Challan_Sub.SLNO,
                     dbo.new_purpose.purpose , dbo.OutCmpy_Challan_Main.GPDate,Substring(dbo.OutCmpy_Challan_Main.EMBNO,0,4) AS EMBNO 
                     FROM  dbo.OutCmpy_Challan_Main INNER JOIN 
                     dbo.OutCmpy_Challan_Sub ON dbo.OutCmpy_Challan_Main.GPID = dbo.OutCmpy_Challan_Sub.GPID INNER JOIN 
                     dbo.InfoEmp ON dbo.OutCmpy_Challan_Main.EMPID = dbo.InfoEmp.EMPID INNER JOIN 
                     dbo.Out_Company_Information ON dbo.OutCmpy_Challan_Main.MSID = dbo.Out_Company_Information.CompID INNER JOIN 
                     dbo.InfoDriver ON dbo.OutCmpy_Challan_Main.DriverID = dbo.InfoDriver.DID INNER JOIN 
                     dbo.new_Item_Name ON dbo.OutCmpy_Challan_Sub.itemID = dbo.new_Item_Name.itemID INNER JOIN 
                     dbo.New_Buyer ON dbo.OutCmpy_Challan_Sub.BuyerID = dbo.New_Buyer.BuyerID INNER JOIN 
                     dbo.New_PFNo ON dbo.OutCmpy_Challan_Sub.PFID = dbo.New_PFNo.PFID LEFT OUTER JOIN 
                     dbo.new_purpose ON dbo.OutCmpy_Challan_Main.pid = dbo.new_purpose.pid 
                     WHERE  OutCmpy_Challan_Main.GPID=" + cboSlno.SelectedValue + " And (OutCmpy_Challan_Main.compID = " + strcompid
                         + ") AND (OutCmpy_Challan_Main.DeleteRow = 0) AND (OutCmpy_Challan_Sub.DeleteRow = 0) And (OutCmpy_Challan_Sub.DeleteRowR = 0 or OutCmpy_Challan_Sub.DeleteRowR = 1) ORDER BY OutCmpy_Challan_Sub.SLNO";
            }
            else
            {

                query = @"SELECT  dbo.OutCmpy_Challan_Main.SenderId, dbo.OutCmpy_Challan_Main.ReceiverId, dbo.OutCmpy_InfoEmp.EmpId, dbo.Out_Company_Information.CompName,
                     dbo.Out_Company_Information.CompAdd, dbo.OutCmpy_Challan_Main.Returnable, dbo.OutCmpy_Challan_Main.ReturnDate, dbo.OutCmpy_Challan_Main.CReceiverId,
                     dbo.InfoDriver.Dname, dbo.InfoDriver.Dlicence, dbo.OutCmpy_Challan_Main.AuthId, dbo.OutCmpy_Challan_Main.Vehicleno, dbo.OutCmpy_Challan_Main.CType, 
                     dbo.OutCmpy_Challan_Main.OutTime, dbo.OutCmpy_Challan_Sub.Ittype, dbo.new_Item_Name.itemName, dbo.New_Buyer.BuyerName, dbo.New_PFNo.PFNo, 
                     dbo.OutCmpy_Challan_Main.optsign,dbo.OutCmpy_Challan_Sub.ItDesc, dbo.OutCmpy_Challan_Sub.QtyUnit, dbo.OutCmpy_Challan_Sub.GPQty, dbo.OutCmpy_Challan_Sub.Remarks, dbo.OutCmpy_Challan_Sub.SLNO,
                     dbo.new_purpose.purpose , dbo.OutCmpy_Challan_Main.GPDate,Substring(dbo.OutCmpy_Challan_Main.EMBNO,0,4) AS EMBNO 
                     FROM  dbo.OutCmpy_Challan_Main INNER JOIN 
                     dbo.OutCmpy_Challan_Sub ON dbo.OutCmpy_Challan_Main.GPID = dbo.OutCmpy_Challan_Sub.GPID INNER JOIN 
                     dbo.OutCmpy_InfoEmp ON dbo.OutCmpy_Challan_Main.EMPID = dbo.OutCmpy_InfoEmp.EMPID INNER JOIN 
                     dbo.Out_Company_Information ON dbo.OutCmpy_Challan_Main.MSID = dbo.Out_Company_Information.CompID INNER JOIN 
                     dbo.InfoDriver ON dbo.OutCmpy_Challan_Main.DriverID = dbo.InfoDriver.DID INNER JOIN 
                     dbo.new_Item_Name ON dbo.OutCmpy_Challan_Sub.itemID = dbo.new_Item_Name.itemID INNER JOIN 
                     dbo.New_Buyer ON dbo.OutCmpy_Challan_Sub.BuyerID = dbo.New_Buyer.BuyerID INNER JOIN 
                     dbo.New_PFNo ON dbo.OutCmpy_Challan_Sub.PFID = dbo.New_PFNo.PFID LEFT OUTER JOIN 
                     dbo.new_purpose ON dbo.OutCmpy_Challan_Main.pid = dbo.new_purpose.pid 
                     WHERE  OutCmpy_Challan_Main.GPID=" + cboSlno.SelectedValue + " And (OutCmpy_Challan_Main.compID = " + strcompid
                         + ") AND (OutCmpy_Challan_Main.DeleteRow = 0) AND (OutCmpy_Challan_Sub.DeleteRow = 0) And (OutCmpy_Challan_Sub.DeleteRowR = 0 or OutCmpy_Challan_Sub.DeleteRowR = 1) ORDER BY OutCmpy_Challan_Sub.SLNO";

            }
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {

                cboofms.Text = dt.Rows[0]["CompName"].ToString();
                CboAuth.Text = IS.findauthid(dt.Rows[0]["AuthId"].ToString());
                Cbopurpose.Text = dt.Rows[0]["purpose"].ToString();
                cboSender.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["SenderId"].ToString()));
                cboReceiver.Text = IS.FindOutEmpName(int.Parse(dt.Rows[0]["ReceiverId"].ToString()));
                Cborcv.Text = IS.FindOutEmpName(int.Parse(dt.Rows[0]["CReceiverId"].ToString()));
                Empcode3.Text = IS.FindEmpCODE(int.Parse(dt.Rows[0]["SenderId"].ToString()));
                Empcode4.Text = IS.FindOutEmpCODE(int.Parse(dt.Rows[0]["ReceiverId"].ToString()));
                Empcode2.Text = IS.FindOutEmpCODE(int.Parse(dt.Rows[0]["CReceiverId"].ToString()));
                cbodname.Text = dt.Rows[0]["Dname"].ToString();
                txtdlince.Text = dt.Rows[0]["Dlicence"].ToString();
                cbovehicleno.Text = dt.Rows[0]["Vehicleno"].ToString();
                txtGPDate.Text = DateTime.Parse(dt.Rows[0]["GPDate"].ToString()).ToShortDateString();
                TxtIn.Text = DateTime.Parse(dt.Rows[0]["OutTime"].ToString()).ToShortTimeString();
                EMBNo = dt.Rows[0]["EMBNO"].ToString();

                if (int.Parse(dt.Rows[0]["optsign"].ToString()) == 1)
                {
                    optouter.Checked = true;
                    TxtComid.Text = TxtComid4.Text;
                    Empcode.Text = IS.FindOutEmpCODE(int.Parse(dt.Rows[0]["EmpId"].ToString()));
                    Cboname.Text = IS.FindOutEmpName(int.Parse(dt.Rows[0]["EmpId"].ToString()));

                }
                else
                {
                    optinner.Checked = true;
                    TxtComid.Text = TxtComid3.Text;
                    Cboname.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["EmpId"].ToString()));
                    Empcode.Text = IS.FindEmpCODE(int.Parse(dt.Rows[0]["EmpId"].ToString()));

                }

                if (dt.Rows[0]["Returnable"].ToString() == "YES")
                {
                    chkReturn.Checked = true;
                    txtRDate.Text = DateTime.Parse(dt.Rows[0]["ReturnDate"].ToString()).ToShortDateString();
                }
                else
                {
                    chkReturn.Checked = false;
                    txtRDate.Text = "";
                }





                if (int.Parse(dt.Rows[0]["CType"].ToString()) == 1)
                {
                    OptShipment.Checked = true;
                }
                else if (int.Parse(dt.Rows[0]["CType"].ToString()) == 2)
                {
                    OptGarments.Checked = true;
                }
                else if (int.Parse(dt.Rows[0]["CType"].ToString()) == 3)
                {
                    OptOthgoods.Checked = true;
                }



                foreach (DataRow row in dt.Rows)
                {
                    dgvItemEntry.Rows.Add(row["Ittype"].ToString(), row["itemName"].ToString(),
                    row["BuyerName"].ToString(), row["PFNo"].ToString(),
                    row["ItDesc"].ToString(), row["QtyUnit"].ToString(),
                    row["GPQty"].ToString(), row["Remarks"].ToString()
                    , row["SLNO"].ToString());
                }



            }
            else
            {
                MessageBox.Show("Data Not Found");
                cboSlno.Focus();
                refresh();
                txtGPDate.Text = "";
                TxtIn.Text = "";
                return;
            }
        }

        // SAVE Or update korer jnno

        private void btnsave_Click(object sender, EventArgs e)
        {

            string strcomShort = "";
            int intGPNO;
            int intGPID;
            string StrChallan = "";

            if (dgvItemEntry.RowCount <= 0)
            {
                MessageBox.Show("Record Not Found");
                cmdAdd.Focus();
                return;
            }
            if (!savechektext())
            {
                return;
            }
            if (chkReturn.Checked == true)
            {
                if (txtRDate.Text == "")
                {
                    MessageBox.Show("Enter Return Date");
                    txtRDate.Focus();
                    return;
                }
            }


            {

                try
                {

                    if (btnsave.Text == "&Save")
                    {

                        DialogResult YesNO = MessageBox.Show("Do you want to save ?", "confirmation !", MessageBoxButtons.YesNo);
                        if (YesNO.ToString() == "Yes")
                        {

                            //company short name ber korer jnno--------------------------------------
                            try
                            {
                                query = "SELECT ComShortName FROM Company_Information Where  CompID =" + com.CompanyInfo.Rows[0]["CompID"].ToString() + " ";

                                dt = dc.selectquery(query);

                                if (dt.Rows.Count > 0)
                                {
                                    strcomShort = dt.Rows[0]["ComShortName"].ToString();
                                }
                                else
                                {
                                    strcomShort = "NF";
                                }
                            }
                            catch
                            {
                            }

                            //Max gpno ber korer jnno-------------------------------

                            string squery = "SELECT Max(GP_No) As MaxGPNo FROM New_GP Where CompID =" + com.CompanyInfo.Rows[0]["CompID"].ToString() + " And  GP_Year = '" + Gtrack.Extra.call.Year + "' ";

                            dt = dc.selectquery(squery);


                            if ((dt.Rows.Count > 0) && ((dt.Rows[0]["MaxGPNo"].ToString()) != ""))
                            {

                                {

                                    intGPNO = int.Parse(dt.Rows[0]["MaxGPNo"].ToString()) + 1;
                                }


                            }
                            else
                            {
                                intGPNO = 1;
                            }

                            StrChallan = IS.findGPNO(intGPNO);


                            strGPNO = strcomShort + strcompid + StrChallan + "-" + Gtrack.Extra.call.Year;


                            //max gp id ber korer jnno------------------------------------------

                            string querygpid = "Select  Max(GPID) AS NewID From New_GP  ";

                            dt = dc.selectquery(querygpid);


                            if ((dt.Rows.Count > 0) && ((dt.Rows[0]["NewID"].ToString()) != ""))
                            {

                                {

                                    intGPID = int.Parse(dt.Rows[0]["NewID"].ToString()) + 1;
                                }

                            }
                            else
                            {
                                intGPID = 1;
                            }

                            // Challan Type------------------
                            if (OptShipment.Checked == true)
                            {
                                challantypeNO = 1;
                                challantype = "Shipment";

                            }
                            else if
                            (OptGarments.Checked == true)
                            {
                                challantypeNO = 2;
                                challantype = "Garments";

                            }
                            else if
                            (OptOthgoods.Checked == true)
                            {
                                challantypeNO = 3;
                                challantype = "Other Goods";

                            }


                            // inner or outer challan check


                            if (optinner.Checked == true)
                            {
                                inout = 0;


                            }
                            else if
                            (optouter.Checked == true)
                            {
                                inout = 1;


                            }
                            // returnable Check

                            if (chkReturn.Checked == true)
                            {
                                Returnable = "YES";


                            }
                            else if
                            (chkReturn.Checked == false)
                            {
                                Returnable = "NO";


                            }
                            //Pal aer embroydery department er jnno  -----------------------------

                            if (User_dept_name == "EMBROIDERY" && ChkEmb.Checked == true)
                            {

                                query = "SELECT Max(EMB_No) AS MaxEMBNo FROM EMBOYDARY ";

                                dt = dc.selectquery(query);


                                if ((dt.Rows.Count > 0) && ((dt.Rows[0]["MaxEMBNo"].ToString()) != ""))
                                {

                                    {

                                        intEMB = int.Parse(dt.Rows[0]["MaxEMBNo"].ToString()) + 1;
                                    }

                                }
                                else
                                {
                                    intEMB = 1;
                                }


                                StrEmb = IS.findPalEP(intEMB);
                                StrPalNO = "EMB" + StrEmb + "-" + Gtrack.Extra.call.Year;

                                string query_EMB = "INSERT INTO EMBOYDARY (GPID, EMB_NO, EMBNO, DELETEROW, EMB_Year)values ("
                                                    + intGPID + ",'" + StrEmb + "','" + StrPalNO + "',0,'" + Gtrack.Extra.call.Year + "')";

                                dc.nonselcetquery(query_EMB);
                            }


                            //Pal aer Pacaking department er jnno  -----------------------------

                            else if (User_dept_name == "PACKAGING" && ChkPak.Checked == true)
                            {
                                query = "SELECT Max(PKG_No) As MaxPKGNo FROM PACKEGING";

                                dt = dc.selectquery(query);


                                if ((dt.Rows.Count > 0) && ((dt.Rows[0]["MaxPKGNo"].ToString()) != ""))
                                {

                                    {

                                        IntPack = int.Parse(dt.Rows[0]["MaxPKGNo"].ToString()) + 1;
                                    }


                                }
                                else
                                {
                                    IntPack = 1;
                                }

                                StrPack = IS.findPalEP(IntPack);

                                StrPalNO = "PKG" + StrPack + "-" + Gtrack.Extra.call.Year;

                                string query_Pack = "INSERT INTO PACKEGING (GPID, PKG_NO, PKGNO, DELETEROW, PKG_Year)values ("
                                                    + intGPID + ",'" + StrPack + "','" + StrPalNO + "',0,'" + Gtrack.Extra.call.Year + "')";
                                dc.nonselcetquery(query_Pack);

                            }


                            //insert table new_GP-------------------------------------------------------------------


                            string query_newgp = @"INSERT INTO NEW_GP (GPID,compID,GroupName,GP_No,GP_Year,GPNo,UserID,PCName,EntryDate,EntryTime) values ("
                                                + intGPID + "," + com.CompanyInfo.Rows[0]["CompID"].ToString() + ",'" + cboItemType.Text + "','"
                                                + StrChallan + "','" + Gtrack.Extra.call.Year + "','" + strGPNO + "','"
                                                + com.UserInfo.Rows[0]["UserID"].ToString() + "','" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),CONVERT(VARCHAR(8), getdate(), 108))";


                            //insert table Challan_Main-------------------------------------------------------------------

                            string query_Challan_main = "";

                            if (optinner.Checked == true)
                            {
                                query_Challan_main = @"INSERT INTO OutCmpy_Challan_Main(CompID,GPID,Gpdate,EMPID,MSID,SenderId,ReceiverId,CReceiverId,Driverid,
                                                                authid,pid,Vehicleno,OutTime,CType,Returnable,ReturnDate,UserID,PCName,EntryDate,EntryTime,OptSign,EMBNO) 
                                                                VALUES ( '" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'," + intGPID + ",'" + txtGPDate.Text
                                                             + "','" + IS.findempID(Empcode.Text, TxtComid.Text) + "','" + RSCompid + "','"
                                                             + IS.findempID(Empcode3.Text, TxtComid3.Text) + "','" + IS.findOutempID(Empcode4.Text, TxtComid4.Text) + "','"
                                                             + IS.findOutempID(Empcode2.Text, txtcomid2.Text) + "'," + cbodname.SelectedValue + "," + CboAuth.SelectedValue + ","
                                                             //+ IS.findPurposeid(Cbopurpose.Text) + ",'" + cbovehicleno.Text + "',CONVERT(VARCHAR(8), getdate(), 108)," + challantypeNO + ",'" + Returnable + "','" + txtRDate.Text + "','"
                                                             + IS.findPurposeid(Cbopurpose.Text) + ",'" + cbovehicleno.Text + "',CONVERT(VARCHAR(8), getdate(), 108)," + challantypeNO + ",'" + Returnable + "','" + txtRDate.Text + "','"
                                                             + com.UserInfo.Rows[0]["UserID"].ToString() + "','" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),CONVERT(VARCHAR(8), getdate(), 108),'" + inout + "','" + StrPalNO + "')";

                            }
                            else if (optouter.Checked == true)
                            {
                                query_Challan_main = @"INSERT INTO OutCmpy_Challan_Main(CompID,GPID,Gpdate,EMPID,MSID,SenderId,ReceiverId,CReceiverId,Driverid,
                                                                authid,pid,Vehicleno,OutTime,CType,Returnable,ReturnDate,UserID,PCName,EntryDate,EntryTime,OptSign,EMBNO) 
                                                                VALUES ( '" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "'," + intGPID + ",'" + txtGPDate.Text
                                                             + "','" + IS.findOutempID(Empcode.Text, TxtComid.Text) + "','" + RSCompid + "','"
                                                             + IS.findempID(Empcode3.Text, TxtComid3.Text) + "','" + IS.findOutempID(Empcode4.Text, TxtComid4.Text) + "','"
                                                             + IS.findOutempID(Empcode2.Text, txtcomid2.Text) + "'," + cbodname.SelectedValue + "," + CboAuth.SelectedValue + ","
                                                             + IS.findPurposeid(Cbopurpose.Text) + ",'" + cbovehicleno.Text + "',CONVERT(VARCHAR(8), getdate(), 108)," + challantypeNO + ",'" + Returnable + "','" + txtRDate.Text + "','"
                                                             + com.UserInfo.Rows[0]["UserID"].ToString() + "','" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),CONVERT(VARCHAR(8), getdate(), 108),'" + inout + "','" + StrPalNO + "')";

                            }

                            string query_Challan_Sub = "";


                            //insert table Challan_Sub-------------------------------------------------------------------

                            foreach (DataGridViewRow row in dgvItemEntry.Rows)
                            {
                                query_Challan_Sub = query_Challan_Sub + @"INSERT INTO OutCmpy_Challan_Sub(GPID,ittype,ItemID,BuyerID,PFID,ItDesc,QtyUnit,GPQty,Remarks,SLNO,UserID,PCName,EntryDate,
                                                                EntryTime) VALUES ('" + intGPID + "','" + row.Cells["Iteam_Group"].Value.ToString() + "',"
                                                            + IS.findItemID(row.Cells["Iteam_name"].Value.ToString()) + ",'" + IS.findMainBuyerID(IS.findPFID(row.Cells["Pfno"].Value.ToString())) + "',"
                                                            + IS.findPFID(row.Cells["Pfno"].Value.ToString()) + ",'" + row.Cells["Description"].Value.ToString().Replace("'", "''") + "','"
                                                            + row.Cells["Unit"].Value.ToString() + "'," + row.Cells["Quantity"].Value.ToString() + ",'" + row.Cells["Remark"].Value.ToString()
                                                            + "'," + row.Cells["SL"].Value.ToString() + "," + com.UserInfo.Rows[0]["UserID"].ToString() + ",'" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),CONVERT(VARCHAR(8), getdate(), 108))";



                                query_Challan_Sub_Edit = query_Challan_Sub_Edit + @"INSERT INTO OutCmpy_Challan_Sub_Del_Edit(GPID,ittype,ItemID,BuyerID,PFID,ItDesc,QtyUnit,GPQty,Remarks,SLNO,UserID,PCName,EntryDate,
                                                                EntryTime) VALUES (" + intGPID + ",'" + row.Cells["Iteam_Group"].Value.ToString() + "',"
                                                                + IS.findItemID(row.Cells["Iteam_name"].Value.ToString()) + "," + IS.findMainBuyerID(IS.findPFID(row.Cells["Pfno"].Value.ToString())) + ","
                                                                + IS.findPFID(row.Cells["Pfno"].Value.ToString()) + ",'" + row.Cells["Description"].Value.ToString().Replace("'", "''") + "','"
                                                                + row.Cells["Unit"].Value.ToString() + "'," + row.Cells["Quantity"].Value.ToString() + ",'" + row.Cells["Remark"].Value.ToString()
                                                                + "'," + row.Cells["SL"].Value.ToString() + "," + com.UserInfo.Rows[0]["UserID"].ToString() + ",'" + com.SysConfigInfo.Rows[0]["ComName"].ToString()
                                                                + "',CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),CONVERT(VARCHAR(8), getdate(), 108))";

                            }




                            //insert table Sender_Gate-------------------------------------------------------------------

                            string query_sender_Gate = @"INSERT INTO OutCmpy_Sender_Gate(SGCompID,SGGPID,SGsign) values('" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "',"
                                                        + intGPID + ",0)";



                            cboSlno.Text = strGPNO;

                            //insert table MailSender-------------------------------------------------------------------

                            string query_MailReceiver = @"Insert into  MailSender( Receiver_Name, Receiver_Designation, Receiver_Empcode,  
                                                               Received_ComId, Deleterow, Send_Sign,Challan_Cate, Challan_type, Challan_No, Send_Date,Received_Comname)
                                                              SELECT Empname, Designation,Empcode, compid,0,0,'OUTER COMPANY Challan','" + challantype + "','" + cboSlno.Text + "','" + txtGPDate.Text + "','" + IS.findoutComname(TxtComid4.Text)
                                                          + "' From dbo.OutCmpy_InfoEmp Where (EmpId = " + Receiver_empid_mail + ")";

                            //string query_select_Mailsender_OUT = @"Select compid  From dbo.OutCmpy_InfoEmp Where  EmpId = " + Receiver_empid_mail + " ";
                            
                            //dto = dc.selectquery(query_select_Mailsender_OUT);
                            //if (dt.Rows.Count > 0)
                            //{
                            //    intcompid = dto.Rows[0]["compid"].ToString();
                               

                            //}

                            string query_select_Mailsender = @"SELECT Empname,Designation ,Empcode,compid,department,section,mailId,HeadmailId  From dbo.InfoEmp Where EmpId = " +
                                                                Sender_empid_mail + " ";
                            dt = dc.selectquery(query_select_Mailsender);
                            if (dt.Rows.Count > 0)
                            {
                                empname = dt.Rows[0]["Empname"].ToString();
                                designation = dt.Rows[0]["Designation"].ToString();
                                Sender_code = dt.Rows[0]["Empcode"].ToString();
                                compid = dt.Rows[0]["compid"].ToString();
                                department = dt.Rows[0]["department"].ToString();
                                section = dt.Rows[0]["section"].ToString();
                                mailId = dt.Rows[0]["mailId"].ToString();
                                HeadmailId = dt.Rows[0]["HeadmailId"].ToString();
                            }
                            string query_Mail_sender_Update = @"Update MailSender SET Sender_Name='" + empname + "', Sender_Designation='"
                                                                + designation + "', Sender_Empcode='" + Sender_code + "', Sender_ComName = '"
                                                                + IS.findComname(compid) + "', Sender_Comid='" + compid + "', Sender_Department='"
                                                                + department + "', Sender_Section='" + section + "', Receiver_mailId='" + mailId + "', Receiver_HeadMailId='" + HeadmailId + "' Where (Challan_No = '" + cboSlno.Text + "')";

                            //----------------------------------------------------------------


                            query_main = query_newgp + query_Challan_main + query_Challan_Sub + query_Challan_Sub_Edit + query_sender_Gate + query_MailReceiver + query_Mail_sender_Update;


                            if (dc.nonselcetquery(query_main))
                            {

                                MessageBox.Show("Data Successfually Save");
                            }
                            else
                            {
                                MessageBox.Show("Data  Save Failed");
                            }


                            refresh();
                            TxtIn.Text = " " + DateTime.Now.ToString("hh:mm") + " ";
                            query_Challan_Sub_Edit = "";
                            query_Challan_Sub = "";
                            i = 0;
                            TxtComid.Text = TxtComid3.Text;
                            StrPalNO = "";
                        }
                    }
                    else
                    {
                        DialogResult YesN = MessageBox.Show("Do you want to Update ?", "confirmation !", MessageBoxButtons.YesNo);
                        if (YesN.ToString() == "Yes")
                        {
                            foreach (DataGridViewRow row in dgvItemEntry.Rows)
                            {
                                query_Challan_Update = query_Challan_Update + @"Update OutCmpy_Challan_Sub SET  ittype='"
                                                             + row.Cells["Iteam_Group"].Value.ToString() + "', ItemID='" + IS.findItemID(row.Cells["Iteam_name"].Value.ToString())
                                                             + "', BuyerID = '" + IS.findMainBuyerID(IS.findPFID(row.Cells["Pfno"].Value.ToString())) + "', PFID='" + IS.findPFID(row.Cells["Pfno"].Value.ToString())
                                                             + "', ItDesc='" + row.Cells["Description"].Value.ToString().Replace("'", "''") + "', QtyUnit='" + row.Cells["Unit"].Value.ToString()
                                                             + "', GPQty=" + row.Cells["Quantity"].Value.ToString() + ",Remarks='" + row.Cells["Remark"].Value.ToString().Replace("'", "''")
                                                             + "', UserID=" + com.UserInfo.Rows[0]["UserID"].ToString() + ",PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString()
                                                             + "', EntryDate=CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),EntryTime=CONVERT(VARCHAR(8), getdate(), 108)  Where ( GPID=" + cboSlno.SelectedValue + " ) and SLNO=" + row.Cells["SL"].Value.ToString() + "";
                                //dc.nonselcetquery(query_Challan_Update);
                            }
                            if (dc.nonselcetquery(query_Challan_Update))
                            {

                                MessageBox.Show("Data Successfully Update");
                            }
                            else
                            {
                                MessageBox.Show("Data  Update Failed");
                            }

                            refresh();
                            query_Challan_Update = "";
                            //query_Challan_Sub_Edit = "";
                            i = 0;
                            TxtComid.Text = TxtComid3.Text;


                        }
                    }


                }


                catch
                {
                }
            }
        }

        //challan cell e row wise challan delete---------------------------------

        private void btncelldelete_Click(object sender, EventArgs e)
        {
            if (dgvItemEntry.RowCount <= 0)
            {
                MessageBox.Show("Record Not Found");

                return;
            }
            if (cboItemType.Text == "")
            {
                MessageBox.Show("Select Item Group");
                cboItemType.Focus();
                return;
            }

            if (txtQty.Text == "")
            {
                MessageBox.Show("Select Iteam Name");
                //cboItemType.Focus();
                return;
            }
            try
            {
                DialogResult YesN = MessageBox.Show("Do you want to Delete ?", "confirmation !", MessageBoxButtons.YesNo);
                if (YesN.ToString() == "Yes")
                {
                    if (dgvItemEntry.RowCount == 1)
                    {
                        MessageBox.Show("Sorry You Can not Deleted  This Single Iteam");
                        cmdAdd.Focus();
                        return;
                    }

                    string Delete_iteam = "UPDATE OutCmpy_Challan_Sub SET DeleteRow = 1 ,UserID= " + com.UserInfo.Rows[0]["UserID"].ToString()
                                            + ", PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',EntryDate = CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),EntryTime = CONVERT(VARCHAR(8), getdate(), 108) WHERE SLNO='" + slno + "' AND GPID=" + cboSlno.SelectedValue + " ";
                    if (dc.nonselcetquery(Delete_iteam))
                    {

                        MessageBox.Show("Data Successfully Deleted");
                    }
                    else
                    {
                        MessageBox.Show("Data  Update Failed");
                    }
                    show();

                }
            }
            catch
            {
            }
        }



        //pura challan delete korer jnno----------------------------
        private void btndelete_Click(object sender, EventArgs e)
        {
            if (!savechektext())
            {
                return;
            }
            DialogResult YesNO = MessageBox.Show("Do you want to Delete ?", "confirmation !", MessageBoxButtons.YesNo);
            if (YesNO.ToString() == "Yes")
            {



                string query_New_GP = "UPDATE New_GP SET DeleteRow =1,UserID= " + com.UserInfo.Rows[0]["UserID"].ToString() + ", PCName='"
                                            + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',EntryDate = CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),EntryTime = CONVERT(VARCHAR(8), getdate(), 108) WHERE GPID=" + cboSlno.SelectedValue + " And CompId=" + strcompid + " AND DeleteRow = 0";

                string query_Challan_Main = "UPDATE OutCmpy_Challan_Main SET DeleteRow =1,UserID= " + com.UserInfo.Rows[0]["UserID"].ToString() + ", PCName='"
                                            + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',EntryDate = CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),EntryTime = CONVERT(VARCHAR(8), getdate(), 108) WHERE GPID=" + cboSlno.SelectedValue + " And CompId=" + strcompid + " AND DeleteRow = 0";

                string query_Challan_Sub = "UPDATE OutCmpy_Challan_Sub SET DeleteRow =1,UserID= " + com.UserInfo.Rows[0]["UserID"].ToString() + ", PCName='"
                                            + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',EntryDate = CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),EntryTime = CONVERT(VARCHAR(8), getdate(), 108) WHERE GPID=" + cboSlno.SelectedValue + "  AND DeleteRow = 0";

                string query_Sender_Gate = "UPDATE OutCmpy_Sender_Gate SET DeleteRow =1,UserID= " + com.UserInfo.Rows[0]["UserID"].ToString() + ", PCName='"
                                            + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',EntryDate = CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),EntryTime = CONVERT(VARCHAR(8), getdate(), 108) WHERE SGGPID=" + cboSlno.SelectedValue + "  AND DeleteRow = 0";


                string query_MailSender = "UPDATE MailSender SET DeleteRow =1 WHERE Challan_No='" + cboSlno.Text + "'  AND DeleteRow = 0";




                query_main = query_New_GP + query_Challan_Main + query_Challan_Sub + query_Sender_Gate + query_MailSender;

                if (dc.nonselcetquery(query_main))
                {

                    MessageBox.Show("Data Successfully Deleted");
                }
                else
                {
                    MessageBox.Show("Data  Delete Failed");
                }

                // EMBOYDARY or PACKEGING challan delete korer jnno

                if (int.Parse(strcompid.ToString()) == 3 && EMBNo != "")
                {
                    if (EMBNo == "EMB")
                    {
                        string query_EMBOYDARY = "UPDATE EMBOYDARY SET DeleteRow = 1 WHERE GPID=" + cboSlno.SelectedValue + "  AND DeleteRow = 0";
                        if (dc.nonselcetquery(query_EMBOYDARY))
                        {

                            MessageBox.Show("Data Successfully Deleted");
                        }
                        else
                        {
                            MessageBox.Show("Data  Delete Failed");
                        }
                    }
                    else if (EMBNo == "PKG")
                    {
                        string query_PACKEGING = "UPDATE PACKEGING SET DeleteRow = 1 WHERE GPID=" + cboSlno.SelectedValue + "  AND DeleteRow = 0";
                        if (dc.nonselcetquery(query_PACKEGING))
                        {

                            MessageBox.Show("Data Successfully Deleted");
                        }
                        else
                        {
                            MessageBox.Show("Data  Delete Failed");
                        }
                    }

                }
                //MessageBox.Show("Challan  Successfully Deleted");

                refresh();
                IS.findUser_Out_challan(cboSlno, strcompid, userid);

            }
        }


        private void btnnew_Click(object sender, EventArgs e)
        {

            btndelete.Enabled = true;
            refresh();

            if (btnnew.Text == "New")
            {
                dgvItemEntry.AllowUserToDeleteRows = true;
                btnsave.Text = "&Save";
                cmdAdd.Text = "ADD";
                cboSlno.SelectedIndex = -1; ;
                btndelete.Enabled = false;
                btncelldelete.Enabled = false;
                cmdShow.Enabled = false;
                cboofms.Enabled = true;
                CboAuth.Enabled = true;
                Cbopurpose.Enabled = true;
                chkReturn.Enabled = true;
                Empcode.Enabled = true;
                Empcode4.Enabled = true;
                Empcode3.Enabled = true;
                Empcode2.Enabled = true;
                cbodname.Enabled = true;
                cbovehicleno.Enabled = true;
                btnnew.Text = "Edit";
                cboSlno.DropDownStyle = ComboBoxStyle.Simple;
                cboSlno.Enabled = false;
                lblchallan.Text = "Challan Entry";
                txtGPDate.Text = IS.FindGpdate();
                TxtIn.Text = " " + DateTime.Now.ToString("hh:mm") + " ";
                //optinner.Checked = true;
                inoute.Enabled = true;
                optinner.Checked = true;
                itmtype.Enabled = true;
                pal.Enabled = true;
                TxtComid.Text = TxtComid3.Text;
                TxtComid.Enabled = true;



            }
            else
            {
                dgvItemEntry.AllowUserToDeleteRows = false;

                txtGPDate.Text = "";
                btnnew.Text = "New";
                btnsave.Text = "Update";
                cmdAdd.Text = "ADD";
                cmdShow.Enabled = true;
                cboofms.Enabled = false;
                CboAuth.Enabled = false;
                Cbopurpose.Enabled = false;
                txtRDate.Enabled = false;
                chkReturn.Enabled = false;
                Empcode.Enabled = false;
                Empcode4.Enabled = false;
                Empcode3.Enabled = false;
                Empcode2.Enabled = false;
                cbodname.Enabled = false;
                cbovehicleno.Enabled = false;
                cboSlno.Enabled = true;
                //btncelldelete.Enabled = true;
                pal.Enabled = false;
                itmtype.Enabled = false;
                btndelete.Enabled = true;
                inoute.Enabled = false;
                TxtIn.Enabled = false;
                TxtComid.Text = TxtComid3.Text;
                cboSlno.DropDownStyle = ComboBoxStyle.DropDownList;
                lblchallan.Text = "Challan Edit";
                IS.findUser_Out_challan(cboSlno, strcompid, userid);
                TxtComid.Enabled = false;

            }

        }

        private void btnpreview_Click(object sender, EventArgs e)
        {

            if (cboSlno.Text == "")
            {
                MessageBox.Show("Select Challan No");
                cboSlno.Focus();
                return;
            }
            ReportViwer RP;
            DataTable dt = new DataTable();
            string year = Gtrack.Extra.call.Year.ToString();

            Newgpid = IS.findGpid(cboSlno.Text);



            //Com_short_name = IS.FindComShortNmae(strcompid);

            emb_pkg = IS.findOUTEMB_PAK(Newgpid);
            //rptname = Com_short_name;


            query = "Delete from  OutCmpy_Temp_report";
            dc.nonselcetquery(query);

            //Newgpid=IS.findGpid(cboSlno.Text);


            query = "insert into OutCmpy_Temp_report (gpid,gp_year) values (" + Newgpid + ",'" + year + "') ";
            dc.nonselcetquery(query);


            //else
            //{
            //    rptname = Com_short_name;
            //}
            query = "SELECT Optsign FROM OutCmpy_Challan_Main WHERE gpid =" + Newgpid + " ";

            dt = dc.selectquery(query);
            if ((dt.Rows.Count > 0))
            {

                OptSign = int.Parse(dt.Rows[0]["Optsign"].ToString());

            }
            if (OptSign == 0 && chkOthers.Checked == false)
            {
                if (emb_pkg != "")
                {
                    if (emb_pkg == "EMB")
                    {
                        rptname = "rptOutCmpy_AdviceofDespatch_OUT_EMB.rpt";
                    }
                    else if (emb_pkg == "PKG")
                    {
                        rptname = "rptOutCmpy_AdviceofDespatch_OUT_PKG.rpt";
                    }
                }
                else
                {
                    rptname = "rptOutCmpy_AdviceofDespatch_TEMP2.rpt";
                }
            }
            else if (OptSign == 1 && chkOthers.Checked == false)
            {
                if (emb_pkg != "")
                {
                    if (emb_pkg == "EMB")
                    {
                        rptname = "rptOutCmpy_AdviceofDespatch_IN_EMB.rpt";
                    }
                    else if (emb_pkg == "PKG")
                    {
                        rptname = "rptOutCmpy_AdviceofDespatch_IN_PKG.rpt";
                    }
                }
                else
                {
                    rptname = "rptOutCmpy_AdviceofDespatch_TEMP.rpt";
                }
            }
            else
            {
                rptname = "rptOutCmpy_AdviceofDespatch_Format.rpt";
            }

            RP = new ReportViwer("OutCompany Challan", dt, rptname, "");
            RP.Show();

        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }





        private void cbodname_SelectedIndexChanged(object sender, EventArgs e)
        {



            query = "SELECT DLICENCE,DID FROM infodriver WHERE DID='" + cbodname.SelectedValue + "'";
            txtdlince.DataSource = dc.selectquery(query);
            txtdlince.ValueMember = "DID";
            txtdlince.DisplayMember = "DLICENCE";


        }

        private void cboItemType_SelectedIndexChanged(object sender, EventArgs e)
        {

            query = "SELECT itemName FROM new_Item_Name WHERE itemType='" + cboItemType.SelectedValue + "' and Sign=1 ORDER BY itemName";
            cboItemName.DataSource = dc.selectquery(query);
            cboItemName.ValueMember = "itemName";
            cboItemName.DisplayMember = "itemName";
            cboItemName.SelectedIndex = -1;

        }

        private void cboBuyer_SelectedIndexChanged(object sender, EventArgs e)
        {

            query = "SELECT   New_PFNo.PFNo  FROM New_Buyer INNER JOIN New_PFNo ON New_Buyer.BuyerID = New_PFNo.BuyerID WHERE New_Buyer.MainBuyerName ='" + cboBuyer.SelectedValue + "' AND  New_PFNo.SIGN=1 ORDER BY CAST(SUBSTRING(PFNo,4,8) AS INTEGER)  DESC ";
            cboPFNo.DataSource = dc.selectquery(query);
            cboPFNo.ValueMember = "PFNo";
            cboPFNo.DisplayMember = "PFNo";
            cboPFNo.SelectedIndex = -1;

        }


        private void cboofms_SelectedIndexChanged(object sender, EventArgs e)
        {
            //TxtComid.Text = "";
            Empcode.Text = "";
            Cboname.Text = "";


            query = "SELECT CompID,CompADD FROM Out_Company_Information WHERE CompID='" + cboofms.SelectedValue + "'ORDER BY compid";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                TxtComid4.Text = dt.Rows[0]["CompID"].ToString();
                txtcomid2.Text = dt.Rows[0]["CompID"].ToString();
                RSCompid = int.Parse(dt.Rows[0]["CompID"].ToString());

            }
            //

        }

        private void Empcode_Leave(object sender, EventArgs e)
        {
            try
            {
                if (Empcode.Text != "")
                {
                    if (TxtComid.Text == "")
                    {
                        MessageBox.Show("Sorry,Select Inner OR Outer");
                        Empcode.Text = "";
                        return;
                    }
                    if (optinner.Checked)
                    {
                        query = "SELECT empid,empName FROM infoemp where empcode= '" + Empcode.Text + "' and compid=" + TxtComid.Text + " and mleft=0 ";
                    }
                    else if (optouter.Checked)
                    {
                        query = "SELECT empid,empName FROM OutCmpy_InfoEmp where empcode= '" + Empcode.Text + "' and compid=" + TxtComid.Text + " and mleft=0 ";

                    }
                    dt = dc.selectquery(query);
                    if (dt.Rows.Count > 0)
                    {
                        Cboname.Text = dt.Rows[0]["empName"].ToString();

                    }

                    else
                    {
                        MessageBox.Show("Sorry,Check Your Employee Code");
                        Cboname.Text = "";
                        Empcode.Text = "";
                        //Empcode.Focus();

                    }
                }
            }
            catch
            {
            }

        }

        private void Empcode4_Leave(object sender, EventArgs e)
        {


            try
            {
                if (Empcode4.Text != "")
                {
                    if (TxtComid4.Text == "")
                    {
                        MessageBox.Show("Select Receiver Company");

                        return;
                    }

                    query = "SELECT empid,empName FROM OutCmpy_InfoEmp where empcode= '" + Empcode4.Text + "' and compid=" + TxtComid4.Text + " and mleft=0 and  (wstatus='S'OR JSign=1)";
                    dt = dc.selectquery(query);
                    if (dt.Rows.Count > 0)
                    {
                        cboReceiver.Text = dt.Rows[0]["empName"].ToString();
                        Receiver_empid_mail = dt.Rows[0]["empid"].ToString();

                    }

                    else
                    {
                        MessageBox.Show("Sorry,Check Your Employee Code");
                        cboReceiver.Text = "";
                        Empcode4.Text = "";
                        //Empcode4.Focus();

                    }
                }
            }
            catch
            {
            }

        }

        private void Empcode2_Leave(object sender, EventArgs e)
        {
            try
            {
                if (Empcode2.Text != "")
                {

                    if (txtcomid2.Text == "")
                    {
                        MessageBox.Show("Select Receiver Company");

                        return;
                    }
                    query = "SELECT empid,empName FROM OutCmpy_InfoEmp where empcode= '" + Empcode2.Text + "' and compid=" + txtcomid2.Text + " and mleft=0 and  (wstatus='S'OR JSign=1)";
                    dt = dc.selectquery(query);
                    if (dt.Rows.Count > 0)
                    {
                        Cborcv.Text = dt.Rows[0]["empName"].ToString();

                    }

                    else
                    {
                        MessageBox.Show("Sorry,Check Your Employee Code");
                        Cborcv.Text = "";
                        Empcode2.Text = "";
                        //Empcode2.Focus();
                    }
                }
            }
            catch
            {
            }

        }



        private void Empcode3_Leave(object sender, EventArgs e)
        {
            try
            {
                if (Empcode3.Text != "")
                {
                    if (TxtComid3.Text == "")
                    {
                        MessageBox.Show("Select Sender Company");

                        return;
                    }
                    query = "SELECT empid,empName FROM infoemp where empcode= '" + Empcode3.Text + "' and compid=" + TxtComid3.Text + " and mleft=0 and  (wstatus='S'OR JSign=1)";
                    dt = dc.selectquery(query);
                    if (dt.Rows.Count > 0)
                    {
                        cboSender.Text = dt.Rows[0]["empName"].ToString();
                        Sender_empid_mail = dt.Rows[0]["empid"].ToString(); ;

                    }

                    else
                    {
                        MessageBox.Show("Sorry,Check Your Employee Code");
                        cboSender.Text = "";
                        Empcode3.Text = "";
                        //Empcode3.Focus();

                    }
                }
            }
            catch
            {
            }

        }

        private void chkReturn_Click(object sender, EventArgs e)
        {
            txtRDate.Text = "";

            if (chkReturn.Checked == true)
            {
                txtRDate.Enabled = true;
                txtRDate.Focus();
            }
            else
            {
                txtRDate.Enabled = false;
            }
        }


        private bool chektext()
        {

            if (cboofms.Text == "")
            {
                MessageBox.Show("Select Recevier Company Name");
                cboofms.Focus();
                return false;

            }
            if (CboAuth.Text == "")
            {
                MessageBox.Show("Select Authorized Name");
                CboAuth.Focus();
                return false;
            }

            if (Cbopurpose.SelectedIndex == -1)
            {
                MessageBox.Show("Select Purpose");
                Cbopurpose.Focus();
                return false;
            }

            if (Empcode3.Text == "")
            {
                MessageBox.Show("Type Sender Empcode");
                Empcode3.Focus();
                return false;
            }
            if (Empcode4.Text == "")
            {
                MessageBox.Show("Type Receiver Empcode");
                Empcode4.Focus();
                return false;
            }

            if (cboItemType.Text == "")
            {
                MessageBox.Show("Select Item Group");
                cboItemType.Focus();
                return false;
            }
            if (cboItemName.Text == "")
            {
                MessageBox.Show("Select Item Name");
                cboItemName.Focus();
                return false;
            }

            if (cboBuyer.SelectedIndex == -1)
            {
                MessageBox.Show("Select Buyer Name ");
                cboBuyer.Focus();
                return false;
            }

            if (cboPFNo.SelectedIndex == -1)
            {
                MessageBox.Show("Select PF No");
                cboPFNo.Focus();
                return false;
            }

            if (cboUnit.Text == "")
            {
                MessageBox.Show("Select Unit");
                cboUnit.Focus();
                return false;
            }

            if (txtQty.Text == "")
            {
                MessageBox.Show("Type  Quantity");
                txtQty.Focus();
                return false;
            }


            return true;

        }

        private void optinner_Click(object sender, EventArgs e)
        {
            TxtComid.Text = " " + com.CompanyInfo.Rows[0]["CompID"].ToString() + " ";
            Empcode.Text = "";
            Cboname.Text = "";

        }

        private void optouter_Click(object sender, EventArgs e)
        {
            Empcode.Text = "";
            Cboname.Text = "";
            if (cboofms.Text == "")
            {
                MessageBox.Show("Choose Receiver Company Name");
                cboofms.Focus();
                optouter.Checked = false;
                return;
            }

            string strRecord = "SELECT CompID,CompADD FROM Out_Company_Information WHERE COMPNAME='" + cboofms.Text + "' AND DELETEROW=0 ORDER BY compid";

            dt = dc.selectquery(strRecord);
            if (dt.Rows.Count > 0)
            {
                TxtComid.Text = dt.Rows[0]["CompID"].ToString();

            }
        }

        private bool savechektext()
        {

            if (Cboname.Text == "")
            {
                MessageBox.Show("Select Employee Name");
                Cboname.Focus();
                return false;

            }
            if (cboSender.Text == "")
            {
                MessageBox.Show("Select Sender Name");
                cboSender.Focus();
                return false;
            }

            if (cboReceiver.Text == "")
            {
                MessageBox.Show("Select Receiver Name");
                cboReceiver.Focus();
                return false;
            }

            if (Cboname.Text == "")
            {
                MessageBox.Show("Type Carrier Name");
                Cboname.Focus();
                return false;
            }
            if (txtGPDate.Text == "")
            {
                MessageBox.Show("Type Challan Date");
                txtGPDate.Focus();
                return false;
            }

            if (cboofms.Text == "")
            {
                MessageBox.Show("Select Company Name");
                cboofms.Focus();
                return false;
            }
            if (Cborcv.Text == "")
            {
                MessageBox.Show("Select  Name");
                Cborcv.Focus();
                return false;
            }

            if (cbodname.Text == "")
            {
                MessageBox.Show("Select Driver Name ");
                cbodname.Focus();
                return false;
            }

            if (cbovehicleno.Text == "")
            {
                MessageBox.Show("Select Vehicle Name");
                cbovehicleno.Focus();
                return false;
            }

            if (Cbopurpose.Text == "")
            {
                MessageBox.Show("Select Purpose");
                Cbopurpose.Focus();
                return false;
            }
            if (OptGarments.Checked == false && OptShipment.Checked == false && OptOthgoods.Checked == false)
            {
                MessageBox.Show("Select Challan  Type");
                itmtype.Focus();
                return false;
            }
            if (optinner.Checked == false && optouter.Checked == false)
            {
                MessageBox.Show("Select Carrier  Type");
                inoute.Focus();
                return false;
            }

            return true;

        }

        private void refresh()
        {
            cboofms.SelectedIndex = -1;
            CboAuth.SelectedIndex = -1;
            Cbopurpose.SelectedIndex = -1;
            txtRDate.Text = "";
            Empcode3.Text = "";
            cboSender.Text = "";
            Empcode.Text = "";
            Cboname.Text = "";
            Empcode4.Text = "";
            cboReceiver.Text = "";
            //TxtComid.Text = "";
            TxtComid4.Text = "";
            txtcomid2.Text = "";
            Empcode2.Text = "";
            Cborcv.Text = "";
            cbodname.Text = "";
            txtdlince.SelectedIndex = -1;
            cbodname.SelectedIndex = -1;
            cbovehicleno.SelectedIndex = -1;


            cboUnit.SelectedIndex = -1;
            cboBuyer.SelectedIndex = -1;
            txtQty.Text = "";
            txtDesc.Text = "";
            cboItemName.SelectedIndex = -1;
            cboItemType.SelectedIndex = -1;

            txtRemarks.Text = "";

            txtname.Text = "";
            OptShipment.Checked = false;
            OptGarments.Checked = false;
            OptOthgoods.Checked = false;
            optinner.Checked = true;
            //optouter.Checked = false;
            ChkEmb.Checked = false;
            ChkPak.Checked = false;
            chkReturn.Checked = false;
            dgvItemEntry.Rows.Clear();
        }

        private void dgvItemEntry_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                RowIndex = e.RowIndex;

                DataGridViewRow row = this.dgvItemEntry.Rows[e.RowIndex];
                cboItemType.Text = row.Cells["Iteam_Group"].Value.ToString();
                cboItemName.Text = row.Cells["Iteam_name"].Value.ToString();
                cboBuyer.Text = IS.findMainBuyer(row.Cells["Buyer"].Value.ToString());
                cboPFNo.Text = row.Cells["Pfno"].Value.ToString();
                txtDesc.Text = row.Cells["Description"].Value.ToString();
                cboUnit.Text = row.Cells["Unit"].Value.ToString();
                txtQty.Text = row.Cells["Quantity"].Value.ToString();
                txtRemarks.Text = row.Cells["Remark"].Value.ToString();
                slno = row.Cells["SL"].Value.ToString();

                cmdAdd.Text = "Replace";
                if (btnnew.Text == "New")
                {
                    btncelldelete.Enabled = true;
                }
            }
        }

        public void CAL_Total()
        {

            try
            {
                int sum = 0;
                for (int i = 0; i < dgvItemEntry.Rows.Count; ++i)
                {
                    sum += Convert.ToInt32(dgvItemEntry.Rows[i].Cells["Quantity"].Value);
                }
                txttotal.Text = sum.ToString();
            }
            catch
            {
            }
        }

        private void dgvItemEntry_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
            CAL_Total();
        }

        private void dgvItemEntry_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            CAL_Total();
        }


        private void cmdemp_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmEmpSearching shw = new form.frmEmpSearching();
            shw.ShowDialog();

        }

        private void newpurpose_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmPurpuse shw = new form.frmPurpuse();
            shw.ShowDialog();

        }
        private void cmdoutemp_Click(object sender, EventArgs e)
        {

            Gtrack.form.frmOutCmpyEmpSearching shw = new form.frmOutCmpyEmpSearching();
            shw.ShowDialog();
        }

        private void cmdrcvcompany_Click(object sender, EventArgs e)
        {

            Gtrack.form.frmOutCompany shw = new form.frmOutCompany();
            shw.ShowDialog();
        }



        private void txtRDate_Leave(object sender, EventArgs e)
        {
            IS.txtDate(sender, e);
        }

        private void TxtIn_Leave(object sender, EventArgs e)
        {
            IS.txtTime(sender, e);
        }


        public void keyDownNext(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                this.SelectNextControl(this.ActiveControl, true, true, true, true);
            }
        }

        private void cboofms_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void CboAuth_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void Cbopurpose_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void Empcode3_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void Empcode_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void Empcode4_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void Empcode2_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void cbodname_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void cbovehicleno_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void cboItemType_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void cboItemName_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void cboBuyer_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void cboPFNo_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }
        private void txtDesc_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);

        }

        private void cboUnit_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            //e.Handled = !char.IsDigit(e.KeyChar);
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
               (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
            this.keyDownNext(sender, e);
        }

        private void txtRemarks_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }

        private void TxtIn_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }



        private void txtRDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }


      















    }
}
