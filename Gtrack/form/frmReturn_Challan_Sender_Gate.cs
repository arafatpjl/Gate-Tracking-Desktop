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
    public partial class frmReturn_Challan_Sender_Gate : Form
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
        int Rcompid;




        public frmReturn_Challan_Sender_Gate()
        {
            InitializeComponent();
        }

        private void frmReturn_Challan_Sender_Gate_Load(object sender, EventArgs e)
        {

            userid = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");
            strcompid = "" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "";
            txtRDate.Enabled = false;
            RChalln();
        }

        private void RChalln()
        {
            IS.ReturnSChalln(cmdslno, strcompid);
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
                query = @"SELECT gpno from new_gp where gpno = '" + cmdslno.Text + "'";
                dt = dc.selectquery(query);
                if (dt.Rows.Count <= 0)
                {
                    MessageBox.Show("Please Type Correct Challan-No");
                    cmdslno.Focus();
                    return;
                }

                strgpid = IS.findGpid(cmdslno.Text);

                //query = @"SELECT SGsign from Return_Sender_Gate where SGGPID = " + strgpid + " And SGsign = 1";
                //dt = dc.selectquery(query);
                //if (dt.Rows.Count > 0)
                //{
                //    MessageBox.Show("Sender Gate Already Ok");
                //    cmdslno.Focus();
                //    return;
                //    cmdslno.Text = "";
                //}

                query = @"SELECT  dbo.Return_Challan_Main.SenderId, dbo.Return_Challan_Main.ReceiverId, dbo.InfoEmp.EmpId, dbo.Company_Information.CompName,
                     dbo.Company_Information.CompAdd, dbo.Return_Challan_Main.Returnable, dbo.Return_Challan_Main.ReturnDate, dbo.Return_Challan_Main.CReceiverId,
                     dbo.InfoDriver.Dname, dbo.InfoDriver.Dlicence, dbo.Return_Challan_Main.pid, dbo.Return_Challan_Main.AuthId, dbo.Return_Challan_Main.Vehicleno, dbo.Return_Challan_Main.CType, 
                     dbo.Return_Challan_Main.OutTime, dbo.Return_Challan_Sub.Ittype, dbo.new_Item_Name.itemName, dbo.New_Buyer.BuyerName, dbo.New_PFNo.PFNo, 
                     dbo.Return_Challan_Sub.ItDesc, dbo.Return_Challan_Sub.QtyUnit, dbo.Return_Challan_Sub.GPQty,dbo.Return_Challan_Sub.RecQty,dbo.Return_Challan_Sub.Remarks, dbo.Return_Challan_Sub.SLNO,
                     dbo.new_purpose.purpose , dbo.Return_Challan_Main.GPDate 
                     FROM  dbo.Return_Challan_Main INNER JOIN 
                     dbo.Return_Challan_Sub ON dbo.Return_Challan_Main.GPID = dbo.Return_Challan_Sub.GPID INNER JOIN 
                     dbo.InfoEmp ON dbo.Return_Challan_Main.EMPID = dbo.InfoEmp.EMPID INNER JOIN 
                     dbo.Company_Information ON dbo.Return_Challan_Main.MSID = dbo.Company_Information.CompID INNER JOIN 
                     dbo.InfoDriver ON dbo.Return_Challan_Main.DriverID = dbo.InfoDriver.DID INNER JOIN 
                     dbo.new_Item_Name ON dbo.Return_Challan_Sub.itemID = dbo.new_Item_Name.itemID INNER JOIN 
                     dbo.New_Buyer ON dbo.Return_Challan_Sub.BuyerID = dbo.New_Buyer.BuyerID INNER JOIN 
                     dbo.New_PFNo ON dbo.Return_Challan_Sub.PFID = dbo.New_PFNo.PFID LEFT OUTER JOIN 
                     dbo.new_purpose ON dbo.Return_Challan_Main.pid = dbo.new_purpose.pid 
                     WHERE  Return_Challan_Main.GPID=" + strgpid + " And  (Return_Challan_Main.DeleteRow = 0) And  (Return_Challan_Main.DeleteRowR= 0)AND (Return_Challan_Sub.DeleteRow = 0)AND (Return_Challan_Sub.GPQty  <> 0)  And (Return_Challan_Sub.DeleteRowR = 0 ) ";


                //strRecord = " SELECT dbo.Return_Challan_Main.SenderId, dbo.Return_Challan_Main.ReceiverId, dbo.Return_Challan_Sub.GPDate, dbo.InfoEmp.Empname, " _
                //       & "dbo.Company_Information.CompName, dbo.Company_Information.CompAdd, dbo.Return_Challan_Main.Returnable, " _
                //       & "dbo.Return_Challan_Main.ReturnDate, dbo.Return_Challan_Main.CReceiverId, dbo.InfoDriver.Dname, dbo.InfoDriver.Dlicence, " _
                //       & "dbo.Return_Challan_Main.AuthId, dbo.Return_Challan_Main.Vehicleno, dbo.Return_Challan_Main.CType, dbo.Return_Challan_Main.OutTime, " _
                //       & "dbo.Return_Challan_Sub.Ittype, dbo.new_Item_Name.itemName, dbo.New_Buyer.BuyerName, dbo.New_PFNo.PFNo, dbo.Return_Challan_Sub.ItDesc, " _
                //       & "dbo.Return_Challan_Sub.QtyUnit, dbo.Return_Challan_Sub.GPQty, dbo.Return_Challan_Sub.RecQty, dbo.Return_Challan_Sub.Remarks, " _
                //       & "dbo.Return_Challan_Sub.SLNO , dbo.new_purpose.purpose " _
                //       & "FROM dbo.Return_Challan_Main INNER JOIN " _
                //       & "dbo.Return_Challan_Sub ON dbo.Return_Challan_Main.GPID = dbo.Return_Challan_Sub.GPID INNER JOIN " _
                //       & "dbo.InfoEmp ON dbo.Return_Challan_Main.EMPID = dbo.InfoEmp.EMPID INNER JOIN " _
                //       & "dbo.Company_Information ON dbo.Return_Challan_Main.MSID = dbo.Company_Information.CompID INNER JOIN " _
                //       & "dbo.InfoDriver ON dbo.Return_Challan_Main.DriverID = dbo.InfoDriver.DID INNER JOIN " _
                //       & "dbo.new_Item_Name ON dbo.Return_Challan_Sub.itemID = dbo.new_Item_Name.itemID INNER JOIN " _
                //       & "dbo.New_Buyer ON dbo.Return_Challan_Sub.BuyerID = dbo.New_Buyer.BuyerID INNER JOIN " _
                //       & "dbo.New_PFNo ON dbo.Return_Challan_Sub.PFID = dbo.New_PFNo.PFID INNER JOIN " _
                //       & "dbo.new_purpose ON dbo.Return_Challan_Main.pid = dbo.new_purpose.pid " _
                //       & " WHERE  Return_Challan_Main.GPID = " & vgpid & " AND (Return_Challan_Main.DeleteRow = 0)  AND (Return_Challan_Sub.DeleteRow = 0) AND (Return_Challan_Sub.DeleteRowR = 0)  ;"




                dt = dc.selectquery(query);
                if (dt.Rows.Count > 0)
                {

                    cboofms.Text = dt.Rows[0]["CompName"].ToString();
                    cboauth.Text = IS.findauthid(dt.Rows[0]["AuthId"].ToString());
                    Cbopurpose.Text = dt.Rows[0]["purpose"].ToString();
                    cboSender.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["SenderId"].ToString()));
                    cboReceiver.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["ReceiverId"].ToString()));
                    Cboname.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["EmpId"].ToString()));
                    Cborcv.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["CReceiverId"].ToString()));
                    cbodname.Text = dt.Rows[0]["Dname"].ToString();
                    txtdlince.Text = dt.Rows[0]["Dlicence"].ToString();
                    cbovehicleno.Text = dt.Rows[0]["Vehicleno"].ToString();
                    txtGPDate.Text = DateTime.Parse(dt.Rows[0]["GPDate"].ToString()).ToShortDateString();
                    TxtIn.Text = DateTime.Parse(dt.Rows[0]["OutTime"].ToString()).ToShortTimeString();
                    intpid = int.Parse(dt.Rows[0]["pid"].ToString());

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

        //gate challan save korer jnno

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
                if (Txtsgatedate.Text == "")
                {
                    MessageBox.Show("Type Sender Gate Date");
                    Txtsgatedate.Focus();
                    return;
                }
                if (TxtSgateout.Text == "")
                {
                    MessageBox.Show("Type Sender Gate Time");
                    TxtSgateout.Focus();
                    return;
                }
                DialogResult YesNO = MessageBox.Show("Do you want to Save ?", "confirmation !", MessageBoxButtons.YesNo);
                if (YesNO.ToString() == "Yes")
                {
                    // challan compid ber korer jnno

                    string comquery = @"SELECT MSID from Return_Challan_Main where GPID = " + strgpid + "";
                    dt = dc.selectquery(comquery);
                    if (dt.Rows.Count > 0)
                    {
                        Rcompid = int.Parse(dt.Rows[0]["MSID"].ToString());
                    }

                    // challan compid ber korer jnno ja gular sender gate nai and sender gate update korer jnno
                    query = @"SELECT CompID from Company_Information_OUT where CompID=" + Rcompid + " ";
                    dt = dc.selectquery(query);
                    if (dt.Rows.Count > 0)
                    {
                        query = @"Update Return_Receiver_Gate set RGateDate='" + Txtsgatedate.Text + "',RGateTime='" + TxtSgateout.Text
                               + "',RGateremark='" + txtRemarks.Text + "',UserID= " + com.UserInfo.Rows[0]["UserID"].ToString() + ",pid=" + intpid
                               + ",PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',EntryDate = '" + Txtsgatedate.Text
                               + "',EntryTime = CONVERT(VARCHAR(8), getdate(), 108),RGsign=1 Where RGCompID = " + Rcompid + " And RGGPID = " + strgpid + " And RGsign = 0";
                        dc.nonselcetquery(query);
                    }

                    //challan sender Gate  receive korer jnno
                    query = @"Update Return_sender_Gate set SGateDate='" + Txtsgatedate.Text + "',SGateTime='" + TxtSgateout.Text
                        + "',SGateremark='" + txtRemarks.Text + "',UserID= " + com.UserInfo.Rows[0]["UserID"].ToString() + ",pid=" + intpid
                        + ",PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',EntryDate = '" + DateTime.Now.ToString("dd-MMM-yyyy")
                        + "',EntryTime = '" + DateTime.Now.ToString("hh:mm:ss") + "',SGsign=1 Where SGCompID = " + strcompid + " And SGGPID = " + strgpid + " And SGsign = 0";
                    dc.nonselcetquery(query);
                    query = @"Update Return_Challan_Sub set SGsign=1 Where GPID = " + strgpid + " And SGsign = 0 and DeleteRow=0";
                    dc.nonselcetquery(query);
                    MessageBox.Show("Data Successfully Save");

                    refresh();
                    RChalln();
                }


                //                MainComm.CommandText = "update Return_sender_Gate set SGateDate='" & Format(Txtsgatedate.Text, cnstDtFrmtQ) & "',SGateTime='" & "01-Jan-1900" & " " & TxtSgateout.Text & ":00" & "'," _
                //& " SGateremark='" & txtRemarks & "',UserID=" & bytUserID & ",pid=" & findpid(txtretgate.Text) & ",PCName='" & getComName & "',EntryDate='" & Date & "'," _
                //& " EntryTime='" & Time & "',SGsign=1" _
                //& " Where SGCompID = " & bytCompID & " And SGGPID = " & vgpid & " And SGsign = 0;"
                //MainComm.Execute

                //MainComm.CommandText = "update Return_Challan_Sub set SGsign=1" _
                //& " where GPID='" & findGPID(cboSlno) & "' and SGSIGN=0 and DeleteRow=0;"
                //MainComm.Execute
            }
            catch
            {
                MessageBox.Show("Invalid Data Can not Saved");
            }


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
            Txtsgatedate.Text = "";
            TxtSgateout.Text = "";
            txtGPDate.Text = "";
            cbodname.Text = "";
            cbovehicleno.Text = "";
            txtdlince.Text = "";


            txtRemarks.Text = "";
            OptShipment.Checked = false;
            OptGarments.Checked = false;
            OptOthgoods.Checked = false;
            chkReturn.Checked = false;
            dgvItemEntry.Rows.Clear();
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

        private void TxtSgateout_Leave(object sender, EventArgs e)
        {
            IS.txtTime(sender, e);
            //try
            //{
            //    if (TxtSgateout.Text.Length != 0)
            //    {
            //        if (TxtSgateout.Text.Length < 4)
            //        {
            //            MessageBox.Show("Invalid Time.Please 4 digit");
            //            TxtSgateout.Focus();
            //            TxtSgateout.Text = "";
            //            return;
            //        }
            //        DateTime dt = DateTime.ParseExact(TxtSgateout.Text, "HHmm", CultureInfo.InvariantCulture);
            //        TxtSgateout.Text = dt.ToString("HH:mm");

            //    }
            //}
            //catch
            //{
            //    MessageBox.Show("Please Type Valid Time");
            //    TxtSgateout.Text = "";
            //    TxtSgateout.Focus();
            //}
        }









    }
}
