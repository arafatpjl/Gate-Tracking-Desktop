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
    public partial class frmOutCmpChallanReceiver : Form
    {

        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();

        DataTable dt = null;

        string query = "";
        int strgpid;
        int intpid;
        int userid;
        string strcompid;
        int RowIndex = 0;
        string slno;
        string dept_name;
        string User_dept_name;
        string query_Challan_Sub_Update;
        int OptSign;

        public frmOutCmpChallanReceiver()
        {
            InitializeComponent();
        }

        private void frmOutCmpChallanReceiver_Load(object sender, EventArgs e)
        {

            userid = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");
            strcompid = "" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "";
            txtRDate.Enabled = false;


            query = @"SELECT Sys_User_Name_UP.DEPT  FROM  Sys_User_Name_UP  where sys_user_name_UP.UserID=" + userid + " ";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                User_dept_name = dt.Rows[0]["DEPT"].ToString();
            }

            if (strcompid =="15")
            {

                IS.MainOutRChallnNHTH(cmdslno, strcompid, User_dept_name);
            }
            else
            {
                IS.MainOutRChalln(cmdslno, strcompid, User_dept_name);
            }
            try
            {


                query = "SELECT itemType FROM new_Item_Type";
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

        private void MainRChalln()
        {
            IS.MainRChalln(cmdslno, strcompid, User_dept_name);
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


        //  challan show korer jnno-----------------------------

        private void cmdShow_Click(object sender, EventArgs e)
        {

            refresh();
            try
            {
                if (cmdslno.Text == "")
                {
                    MessageBox.Show("Type Challan No");
                    cmdslno.Focus();
                    return;
                }




                query = "SELECT Optsign FROM OutCmpy_Challan_Main WHERE gpid =" + cmdslno.SelectedValue + " ";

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
                     WHERE  OutCmpy_Challan_Main.GPID=" + cmdslno.SelectedValue + " And (OutCmpy_Challan_Main.compID = " + strcompid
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
                     WHERE  OutCmpy_Challan_Main.GPID=" + cmdslno.SelectedValue + " And (OutCmpy_Challan_Main.compID = " + strcompid
                             + ") AND (OutCmpy_Challan_Main.DeleteRow = 0) AND (OutCmpy_Challan_Sub.DeleteRow = 0) And (OutCmpy_Challan_Sub.DeleteRowR = 0 or OutCmpy_Challan_Sub.DeleteRowR = 1) ORDER BY OutCmpy_Challan_Sub.SLNO";

                } dt = dc.selectquery(query);

                if (dt.Rows.Count > 0)
                {

                    cboofms.Text = dt.Rows[0]["CompName"].ToString();
                    cboauth.Text = IS.findauthid(dt.Rows[0]["AuthId"].ToString());
                    Cbopurpose.Text = dt.Rows[0]["purpose"].ToString();
                    cboSender.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["SenderId"].ToString()));
                    cboReceiver.Text = IS.FindOutEmpName(int.Parse(dt.Rows[0]["ReceiverId"].ToString()));
                    Cboname.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["EmpId"].ToString()));
                    Cborcv.Text = IS.FindOutEmpName(int.Parse(dt.Rows[0]["CReceiverId"].ToString()));
                    cbodname.Text = dt.Rows[0]["Dname"].ToString();
                    txtdlince.Text = dt.Rows[0]["Dlicence"].ToString();
                    cbovehicleno.Text = dt.Rows[0]["Vehicleno"].ToString();
                    txtGPDate.Text = DateTime.Parse(dt.Rows[0]["GPDate"].ToString()).ToShortDateString();
                    TxtIn.Text = DateTime.Parse(dt.Rows[0]["OutTime"].ToString()).ToShortTimeString();
                    //intpid = int.Parse(dt.Rows[0]["pid"].ToString());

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
                    cmdslno.Focus();
                    refresh();
                    txtGPDate.Text = "";
                    TxtIn.Text = "";
                    return;
                }
            }
            catch
            {
                MessageBox.Show("Invalid Data Found");
            }
        }

        // challan RECEIVE korer jnno

        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {

                if (cmdslno.Text == "")
                {
                    MessageBox.Show("Type Challan No");
                    cmdslno.Focus();
                    return;
                }

                if (txtRGPDate.Text == "")
                {
                    MessageBox.Show("Type Received Date");
                    txtRGPDate.Focus();
                    return;
                }
                if (Txtrcvtime.Text == "")
                {
                    MessageBox.Show("Type Received Time");
                    Txtrcvtime.Focus();
                    return;
                }

                //query = @"SELECT SGsign from sender_gate where SGGPID = " + cmdslno.SelectedValue + " And SGsign = 0";
                //dt = dc.selectquery(query);
                //if (dt.Rows.Count > 0)
                //{
                //    MessageBox.Show("Sender Gate Not Ok");
                //    cmdslno.Focus();
                //    return;

                //}
                //query = @"SELECT RGsign from receiver_gate where RGGPID = " + cmdslno.SelectedValue + " And RGsign = 0";
                //dt = dc.selectquery(query);
                //if (dt.Rows.Count > 0)
                //{
                //    MessageBox.Show("Receiver Gate Not Ok");
                //    cmdslno.Focus();
                //    return;

                //}
                DialogResult YesNO = MessageBox.Show("Do you want to Save ?", "confirmation !", MessageBoxButtons.YesNo);
                if (YesNO.ToString() == "Yes")
                {


                    string query_Challan_Main_Update = @"Update OutCmpy_Challan_Main set RcvDate='" + txtRGPDate.Text + "',RcvTime='" + Txtrcvtime.Text
                                                       + "',DeleteRowR = 1,RUserID= " + com.UserInfo.Rows[0]["UserID"].ToString() + ",RPCName='"
                                                       + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',REntryDate = CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),REntryTime = CONVERT(VARCHAR(8), getdate(), 108) Where DeleteRow=0 And GPID = " + cmdslno.SelectedValue + " ";
                    query = query_Challan_Main_Update;
                    dc.nonselcetquery(query);
                    foreach (DataGridViewRow row in dgvItemEntry.Rows)
                    {

                        query_Challan_Sub_Update = @"Update OutCmpy_Challan_Sub SET RecQty=" + row.Cells["Quantity"].Value.ToString() + ",Remarks='"
                                                  + row.Cells["Remark"].Value.ToString() + "', DeleteRowR = 1, RUserID=" + com.UserInfo.Rows[0]["UserID"].ToString()
                                                  + ",RPCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "', REntryDate=CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))), REntryTime=CONVERT(VARCHAR(8), getdate(), 108)  Where DeleteRow=0 and ( GPID="
                                                  + cmdslno.SelectedValue + " ) and SLNO=" + row.Cells["SL"].Value.ToString() + "";
                        query = query_Challan_Sub_Update;
                        dc.nonselcetquery(query);
                    }



                    MessageBox.Show("Data Successfully Save");
                    refresh();
                    MainRChalln();
                }
            }
            catch
            {
                MessageBox.Show("Invalid Data Can not Saved");
            }


        }

        private void dgvItemEntry_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

            //}

        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            if (cmdAdd.Text == "ADD")
            {
                MessageBox.Show("You can only Replace. please select Iteam name");
                return;
            }
            else
            {
                try
                {
                    if (cmdslno.Text == "")
                    {
                        MessageBox.Show("Type Challan No");
                        cmdslno.Focus();
                        return;
                    }
                    if (txtQty.Text == "")
                    {
                        MessageBox.Show("Type Quantity");
                        txtQty.Focus();
                        return;

                    }

                    if (txtRemarks.Text == "")
                    {
                        MessageBox.Show("Type Remarks");
                        txtRemarks.Focus();
                        return;
                    }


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

                    txtQty.Text = "";
                    txtDesc.Text = "";
                }
                catch
                {
                }
            }
        }

        private void cboBuyer_SelectedIndexChanged(object sender, EventArgs e)
        {
            query = "SELECT   New_PFNo.PFNo  FROM New_Buyer INNER JOIN New_PFNo ON New_Buyer.BuyerID = New_PFNo.BuyerID WHERE New_Buyer.MainBuyerName ='" + cboBuyer.SelectedValue + "' AND  New_PFNo.SIGN=1 ORDER BY CAST(SUBSTRING(PFNo,4,8) AS INTEGER)  DESC ";
            cboPFNo.DataSource = dc.selectquery(query);
            cboPFNo.ValueMember = "PFNo";
            cboPFNo.DisplayMember = "PFNo";
            cboPFNo.SelectedIndex = -1;

        }

        private void cboItemType_SelectedIndexChanged(object sender, EventArgs e)
        {

            query = "SELECT itemName FROM new_Item_Name WHERE itemType='" + cboItemType.SelectedValue + "'";
            cboItemName.DataSource = dc.selectquery(query);
            cboItemName.ValueMember = "itemName";
            cboItemName.DisplayMember = "itemName";
            cboItemName.SelectedIndex = -1;

        }






        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void refresh()
        {
            cboofms.Text = "";
            cboauth.Text = "";
            Cbopurpose.Text = "";
            txtRDate.Text = "";
            cboSender.Text = "";
            Cboname.Text = "";
            cboReceiver.Text = "";
            Cborcv.Text = "";
            txtGPDate.Text = "";
            cbodname.Text = "";
            cbovehicleno.Text = "";
            txtdlince.Text = "";
            TxtIn.Text = "";
            cboUnit.SelectedIndex = -1;
            cboBuyer.SelectedIndex = -1;
            txtQty.Text = "";
            txtDesc.Text = "";
            cboItemName.SelectedIndex = -1;
            cboItemType.SelectedIndex = -1;
            txtRemarks.Text = "";
            OptShipment.Checked = false;
            OptGarments.Checked = false;
            OptOthgoods.Checked = false;
            chkReturn.Checked = false;
            txtRGPDate.Text = "";
            Txtrcvtime.Text = "";
            TxtIn.Text = "";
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

            }
        }




        private void txtRDate_Leave(object sender, EventArgs e)
        {

        }


        public void keyDownNext(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                this.SelectNextControl(this.ActiveControl, true, true, true, true);
            }
        }

        private void Txtsgatedate_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);

        }

        private void TxtSgateout_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);

        }

        private void cmdslno_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);

        }
        private void Txtsgatedate_Leave(object sender, EventArgs e)
        {
            IS.txtDate(sender, e);

        }
        private void txtRGPDate_Leave(object sender, EventArgs e)
        {
            IS.txtDate(sender, e);

        }
        private void Txtrcvtime_Leave(object sender, EventArgs e)
        {
            IS.txtTime(sender, e);
        }

        private void TxtSgateout_Leave(object sender, EventArgs e)
        {
            IS.txtTime(sender, e);

        }

        private void txtRGPDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }

        private void Txtrcvtime_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }




















    }
}
