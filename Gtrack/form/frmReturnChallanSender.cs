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
    public partial class frmReturnChallanSender : Form
    {

        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();

        DataTable dt = null;

        string query = "";
        int userid;
        int challantypeNO;
        string challantype;
        string strcompid;
        string Receiver_empid_mail = "";
        string Sender_empid_mail = "";
        string empname;
        string designation;
        string Sender_code;
        string compid;
        string department;
        string section;
        string slno;
        int i = 0;
        int RowIndex = 0;
        string query_main = "";
        string rptname;
        int Newgpid;
        string Com_short_name = "";
        string emb_pkg = "";
        string Date = "";
        string User_dept_name;
        string txtbcomid;
        string txtsempid;
        string txtrempid;
        string txtauthempid;
        int total;
        int maxrow;
        int totalR;
        int total_main_challan;
        int txtremain;
        int previous_Return_receive;
        int Present_return;
        int Total_Return;
        int txttotal;
        int remain = 0;
        string Returnable;
        string ReturnDate;
        string query_Return_Challan_main;
        string query_Return_Challan_Sub;
        string query_Return_sender_Gate;
        string query_Return_Receiver_Gate;
        string query_Challan_Update;
        int rslno;
        string Usercompid;
        string query_Return_Challan_Sub_Edit;

        public frmReturnChallanSender()
        {
            InitializeComponent();
        }


        private void frmReturnChallanSender_Load(object sender, EventArgs e)
        {
            txtGPDate.Text = IS.FindGpdate();
            Usercompid = " " + com.CompanyInfo.Rows[0]["CompID"].ToString() + " ";
            userid = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");
            strcompid = "" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "";
            cboSlno.DropDownStyle = ComboBoxStyle.DropDownList;
            Date = (DateTime.Now.ToString("dd-MMM-yyyy"));
            TxtIn.Text = " " + DateTime.Now.ToString("hh:mm") + " ";
            txtRDate.Enabled = false;
            IS.addPurposeid(Cbopurpose, Usercompid, userid);
            cmdAdd.Enabled = false;
            //optinner.Enabled = true;
            btnpreview.Enabled = true;
            btnsave.Enabled = true;
            chkReturn.Enabled = false;


            if (int.Parse(strcompid.ToString()) == 3)
            {
                pal.Visible = true;
            }

            query = @"SELECT sys_user_name_UP.DEPT  FROM  sys_user_name_UP  where sys_user_name_UP.UserID=" + userid + " AND sys_user_name_UP.YsnActive=0 ";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                User_dept_name = dt.Rows[0]["DEPT"].ToString();
            }



            try
            {


                query = "SELECT CompID,CompName FROM Company_Information ORDER BY compid";

                cboofms.DataSource = dc.selectquery(query);
                cboofms.ValueMember = "CompID";
                cboofms.DisplayMember = "CompName";
                cboofms.SelectedIndex = -1;
                this.cboofms.SelectedIndexChanged += new System.EventHandler(this.cboofms_SelectedIndexChanged);

                query = "SELECT CompID,ComShortName FROM Company_Information ORDER BY compid";

                CboCarrier.DataSource = dc.selectquery(query);
                CboCarrier.ValueMember = "CompID";
                CboCarrier.DisplayMember = "ComShortName";
                CboCarrier.SelectedIndex = -1;
                this.CboCarrier.SelectedIndexChanged += new System.EventHandler(this.CboCarrier_SelectedIndexChanged);

                query = "SELECT AuthID,Name FROM AuthInfo where CompID='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' AND MLEFT=0 ORDER BY authid";

                CboAuth.DataSource = dc.selectquery(query);
                CboAuth.ValueMember = "AuthID";
                CboAuth.DisplayMember = "Name";
                CboAuth.SelectedIndex = -1;



                query = "SELECT Vehicleno FROM INFOVehicle";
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

                cbocomname.Text = "";
                query = "Select CompId,ComShort from ComShortName order by comshort";
                cbocomname.DataSource = dc.selectquery(query);
                cbocomname.ValueMember = "CompId";
                cbocomname.DisplayMember = "ComShort";
                cbocomname.SelectedIndex = -1;

                cboofms.Focus();



            }

            catch
            {
            }

        }

        private void cboSlno_Click(object sender, EventArgs e)
        {
            //refresh();
            cboSlno.SelectedIndex = -1;
            cboSlno.Text = "";
            if ((cbocomname.Text) == "")
            {
                MessageBox.Show("Select Company Name");
                cbocomname.Focus();
                return;
            }
            compid = cbocomname.SelectedValue.ToString();
            if (AgainReturn.Checked == false)
            {
                //IS.MainReturnChalln2(cboSlno, Date, compid, User_dept_name);
                IS.MainReturnChalln2(cboSlno, Date, compid, User_dept_name);

            }
            else
            {
                cboSlno.SelectedIndex = -1;
                IS.againMainReturnChalln(cboSlno, Date, compid, User_dept_name);
            }


        }

        // Selected challan show korer jnno-----------------------------=

        private void cmdShow_Click(object sender, EventArgs e)
        {

            show();

        }
        private void show()
        {
            dgvItemEntry.Enabled = true;
            btnpreview.Enabled = true;
            btnsave.Enabled = true;
            //refresh();
            //cbodname.Text = "";
            //cbodname.SelectedIndex = -1;
            //txtdlince.SelectedIndex = -1;
            dgvItemEntry.Rows.Clear();
            cmdAdd.Text = "ADD";
            //optinner.Checked = true;

            if (cboSlno.Text == "")
            {
                MessageBox.Show("Select Challan SLNo");
                cboSlno.Focus();
                return;
            }
            string queryrowslS = "SELECT Max(rowslno) AS rowslno FROM Return_Challan_Main where gpid=" + cboSlno.SelectedValue + " and DeleteRow=0";

            DataTable dtR = dc.selectquery(queryrowslS);

            if ((dtR.Rows.Count > 0) && (dtR.Rows[0]["rowslno"].ToString() != ""))
            {

                rslno = int.Parse(dtR.Rows[0]["rowslno"].ToString());


            }

            if (mode.Text == "Challan Entry")
            {
                if (AgainReturn.Checked == false)
                {
                    query = @"SELECT  dbo.Challan_Main.SenderId, dbo.Challan_Main.ReceiverId, dbo.Challan_Main.GPDate ,dbo.InfoEmp.Empname, dbo.Company_Information.CompName,
                     dbo.Company_Information.CompAdd, dbo.Challan_Main.Returnable, dbo.Challan_Main.ReturnDate, dbo.Challan_Main.CReceiverId,
                     dbo.InfoDriver.Dname, dbo.InfoDriver.Dlicence, dbo.Challan_Main.AuthId, dbo.Challan_Main.Vehicleno, dbo.Challan_Main.CType, 
                     dbo.Challan_Main.OutTime, dbo.Challan_Sub.Ittype, dbo.new_Item_Name.itemName, dbo.New_Buyer.BuyerName, dbo.New_PFNo.PFNo, 
                     dbo.Challan_Sub.ItDesc, dbo.Challan_Sub.QtyUnit, dbo.Challan_Sub.GPQty, dbo.Challan_Sub.RecQty, dbo.Challan_Sub.Remarks, dbo.Challan_Sub.SLNO,
                     dbo.InfoEmp.EmpId,dbo.new_purpose.purpose 
                     FROM  dbo.Challan_Main INNER JOIN 
                     dbo.Challan_Sub ON dbo.Challan_Main.GPID = dbo.Challan_Sub.GPID INNER JOIN 
                     dbo.InfoEmp ON dbo.Challan_Main.EMPID = dbo.InfoEmp.EMPID INNER JOIN 
                     dbo.Company_Information ON dbo.Challan_Main.compID = dbo.Company_Information.CompID INNER JOIN 
                     dbo.InfoDriver ON dbo.Challan_Main.DriverID = dbo.InfoDriver.DID INNER JOIN 
                     dbo.new_Item_Name ON dbo.Challan_Sub.itemID = dbo.new_Item_Name.itemID INNER JOIN 
                     dbo.New_Buyer ON dbo.Challan_Sub.BuyerID = dbo.New_Buyer.BuyerID INNER JOIN 
                     dbo.New_PFNo ON dbo.Challan_Sub.PFID = dbo.New_PFNo.PFID LEFT OUTER JOIN 
                     dbo.new_purpose ON dbo.Challan_Main.pid = dbo.new_purpose.pid 
                     WHERE  Challan_Main.GPID=" + cboSlno.SelectedValue + " And (Challan_Main.MSID = " + com.CompanyInfo.Rows[0]["CompID"].ToString()
                         + ")  AND (Challan_Main.DeleteRow = 0)  AND (Challan_Sub.DeleteRow = 0) And (Challan_Main.ReturnDate <> '01-Jan-1900')  ORDER BY Challan_Sub.SLNO";



                }
                else if (AgainReturn.Checked == true)
                {
                    query = @"SELECT  dbo.Challan_Main.SenderId, dbo.Challan_Main.ReceiverId, dbo.Challan_Main.GPDate ,dbo.InfoEmp.Empname, dbo.Company_Information.CompName,
                     dbo.Company_Information.CompAdd, dbo.Challan_Main.Returnable, dbo.Challan_Main.ReturnDate, dbo.Challan_Main.CReceiverId,
                     dbo.InfoDriver.Dname, dbo.InfoDriver.Dlicence, dbo.Challan_Main.AuthId, dbo.Challan_Main.Vehicleno, dbo.Challan_Main.CType, 
                     dbo.Challan_Main.OutTime, dbo.Challan_Sub.Ittype, dbo.new_Item_Name.itemName, dbo.New_Buyer.BuyerName, dbo.New_PFNo.PFNo, 
                     dbo.Challan_Sub.ItDesc, dbo.Challan_Sub.QtyUnit, dbo.Challan_Sub.GPQty, dbo.Challan_Sub.RecQty, dbo.Challan_Sub.Remarks, dbo.Challan_Sub.SLNO,
                     dbo.InfoEmp.EmpId,dbo.new_purpose.purpose 
                     FROM  dbo.Challan_Main INNER JOIN 
                     dbo.Challan_Sub ON dbo.Challan_Main.GPID = dbo.Challan_Sub.GPID INNER JOIN 
                     dbo.InfoEmp ON dbo.Challan_Main.EMPID = dbo.InfoEmp.EMPID INNER JOIN 
                     dbo.Company_Information ON dbo.Challan_Main.compID = dbo.Company_Information.CompID INNER JOIN 
                     dbo.InfoDriver ON dbo.Challan_Main.DriverID = dbo.InfoDriver.DID INNER JOIN 
                     dbo.new_Item_Name ON dbo.Challan_Sub.itemID = dbo.new_Item_Name.itemID INNER JOIN 
                     dbo.New_Buyer ON dbo.Challan_Sub.BuyerID = dbo.New_Buyer.BuyerID INNER JOIN 
                     dbo.New_PFNo ON dbo.Challan_Sub.PFID = dbo.New_PFNo.PFID LEFT OUTER JOIN 
                     dbo.new_purpose ON dbo.Challan_Main.pid = dbo.new_purpose.pid 
                     WHERE  Challan_Main.GPID=" + cboSlno.SelectedValue + " And (Challan_Main.MSID = " + com.CompanyInfo.Rows[0]["CompID"].ToString()
                         + ")  AND (Challan_Main.DeleteRow = 0)  AND (Challan_Sub.DeleteRow = 0)   ORDER BY Challan_Sub.SLNO";


                }
            }
            else
            {

                query = @"SELECT Return_Challan_Main.SenderId, Return_Challan_Main.ReceiverId, Return_Challan_Main.GPDate,InfoEmp.Empname, Company_Information.CompName,
                     Company_Information.CompAdd, Return_Challan_Main.Returnable,Return_Challan_Main.ReturnDate, Return_Challan_Main.CReceiverId,  InfoDriver.Dname, InfoDriver.Dlicence,
                     Return_Challan_Main.Authid,Return_Challan_Main.Vehicleno, Return_Challan_Main.CType, Return_Challan_Main.OutTime, Return_Challan_Sub.Ittype, new_Item_Name.itemName, 
                     New_Buyer.BuyerName, New_PFNo.PFNo,Return_Challan_Sub.ItDesc, Return_Challan_Sub.QtyUnit, Return_Challan_Sub.GPQty, Return_Challan_Sub.RecQty, 
                     Return_Challan_Sub.Remarks,Return_Challan_Sub.SLNo , dbo.InfoEmp.EMPID,dbo.new_purpose.purpose 
                     FROM  Return_Challan_Main INNER JOIN 
                     Return_Challan_Sub ON Return_Challan_Main.rowslno = Return_Challan_Sub.rowslno and Return_Challan_Main.GPID = Return_Challan_Sub.GPID INNER JOIN
                     InfoEmp ON Return_Challan_Main.EMPID = InfoEmp.EMPID INNER JOIN
                     Company_Information ON Return_Challan_Main.msID = Company_Information.CompID INNER JOIN
                     InfoDriver ON Return_Challan_Main.DriverID = InfoDriver.DID INNER JOIN
                     new_Item_Name ON Return_Challan_Sub.itemID = new_Item_Name.itemID INNER JOIN
                     New_Buyer ON Return_Challan_Sub.BuyerID = New_Buyer.BuyerID INNER JOIN 
                     New_PFNo  ON Return_Challan_Sub.PFID = New_PFNo.PFID LEFT OUTER JOIN 
                     dbo.new_purpose ON dbo.Return_Challan_Main.pid = dbo.new_purpose.pid 
                     WHERE  Return_Challan_Main.GPID=" + cboSlno.SelectedValue + " And  (Return_Challan_Main.DeleteRow = 0)    And  (Return_Challan_Main.DeleteRowR = 0)  AND (Return_Challan_Sub.DeleteRowR = 0) and (Return_Challan_Main.rowslno=" + rslno + ")  ORDER BY Return_Challan_Sub.SLNO";


            }
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                Receiver_empid_mail = dt.Rows[0]["SenderId"].ToString();
                Sender_empid_mail = dt.Rows[0]["ReceiverId"].ToString();
                if (mode.Text == "Challan Entry")
                {
                    cboofms.Text = dt.Rows[0]["CompName"].ToString();
                    Cbopurpose.Text = dt.Rows[0]["purpose"].ToString();
                    cboSender.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["ReceiverId"].ToString()));
                    cboReceiver.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["SenderId"].ToString()));
                    txtsempid = IS.FindEmpCODE(int.Parse(dt.Rows[0]["ReceiverId"].ToString()));
                    txtrempid = IS.FindEmpCODE(int.Parse(dt.Rows[0]["SenderId"].ToString()));
                    //TxtComid.Text = IS.Findcompid(int.Parse(dt.Rows[0]["ReceiverId"].ToString()));
                    txtcomid2.Text = IS.Findcompid(int.Parse(dt.Rows[0]["SenderId"].ToString()));
                    txtbcomid = IS.Findcompid(int.Parse(dt.Rows[0]["EmpId"].ToString()));
                    Empcode3.Text = txtsempid;
                    Empcode4.Text = txtrempid;
                    //Empcode.Text = IS.FindEmpCODE(int.Parse(dt.Rows[0]["SenderId"].ToString()));
                    //Empcode.Text = IS.FindEmpCODE(int.Parse(dt.Rows[0]["EmpId"].ToString()));
                    cbodname.Text = dt.Rows[0]["Dname"].ToString();
                    txtdlince.Text = dt.Rows[0]["Dlicence"].ToString();
                    //string ss = dt.Rows[0]["Dlicence"].ToString();
                    cbovehicleno.Text = dt.Rows[0]["Vehicleno"].ToString();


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
                }

                else
                {
                    cboofms.Text = dt.Rows[0]["CompName"].ToString();
                    CboAuth.Text = IS.findauthid(dt.Rows[0]["AuthId"].ToString());
                    txtauthempid = IS.FindEmpCODE(int.Parse(dt.Rows[0]["AuthId"].ToString()));
                    Cbopurpose.Text = dt.Rows[0]["purpose"].ToString();
                    cboSender.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["SenderId"].ToString()));
                    cboReceiver.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["ReceiverId"].ToString()));
                    Cboname.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["EmpId"].ToString()));
                    Cborcv.Text = IS.FindEmpName(int.Parse(dt.Rows[0]["CReceiverId"].ToString()));
                    txtrempid = IS.FindEmpCODE(int.Parse(dt.Rows[0]["SenderId"].ToString()));
                    txtsempid = IS.FindEmpCODE(int.Parse(dt.Rows[0]["ReceiverId"].ToString()));
                    //TxtComid.Text = IS.Findcompid(int.Parse(dt.Rows[0]["ReceiverId"].ToString()));
                    txtcomid2.Text = IS.Findcompid(int.Parse(dt.Rows[0]["SenderId"].ToString()));
                    TxtComid.Text = IS.Findcompid(int.Parse(dt.Rows[0]["EmpId"].ToString()));
                    Empcode.Text = IS.FindEmpCODE(int.Parse(dt.Rows[0]["EmpId"].ToString()));
                    Empcode2.Text = IS.FindEmpCODE(int.Parse(dt.Rows[0]["ReceiverId"].ToString()));
                    txtbcomid = IS.Findcompid(int.Parse(dt.Rows[0]["EmpId"].ToString()));
                    Empcode3.Text = txtsempid;
                    Empcode4.Text = txtrempid;
                    cbodname.Text = dt.Rows[0]["Dname"].ToString();
                    txtdlince.Text = dt.Rows[0]["Dlicence"].ToString();
                    cbovehicleno.Text = dt.Rows[0]["Vehicleno"].ToString();
                    txtGPDate.Text = DateTime.Parse(dt.Rows[0]["GPDate"].ToString()).ToShortDateString();
                    TxtIn.Text = DateTime.Parse(dt.Rows[0]["OutTime"].ToString()).ToShortTimeString();
                    //EMBNo = dt.Rows[0]["EMBNO"].ToString();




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
                }



                foreach (DataRow row in dt.Rows)
                {
                    if (mode.Text == "Challan Entry")
                    {
                        //query = "SELECT GPID,SUM(GPQty)as total FROM Return_Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND PFID= " + IS.findPFID(row["PFNo"].ToString()) + "  and itemid=" + IS.findItemID(row["itemName"].ToString()) + "  and deleterow=0 AND deleterowR <> 1 GROUP BY GPID";

                        query = "SELECT GPID,SUM(GPQty)as total FROM Return_Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND PFID= " + IS.findPFID(row["PFNo"].ToString()) + "  and itemid=" + IS.findItemID(row["itemName"].ToString()) + "  and ItDesc='" + row["ItDesc"].ToString() + "'  and deleterow=0  GROUP BY GPID";
                        DataTable dt1 = dc.selectquery(query);
                        if ((dt1.Rows.Count > 0))
                        {

                            previous_Return_receive = int.Parse(dt1.Rows[0]["total"].ToString());
                        }
                        else
                        {
                            previous_Return_receive = 0;
                        }

                        query = "Select GPID,GpQty from Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND  PFID= " + IS.findPFID(row["PFNo"].ToString()) + "  and itemid=" + IS.findItemID(row["itemName"].ToString()) + "  and ItDesc='" + row["ItDesc"].ToString().Replace("'", "''") + "' AND deleterow=0 ";
                        DataTable dt2 = dc.selectquery(query);
                        if ((dt2.Rows.Count > 0))
                        {
                            total_main_challan = int.Parse(dt2.Rows[0]["GpQty"].ToString());
                            //Total_Return = previous_Return_receive + totalR;
                            //remain = total_main_challan - Total_Return;
                            remain = total_main_challan - previous_Return_receive;

                        }
                        if (remain != 0)
                        {
                            dgvItemEntry.Rows.Add(row["Ittype"].ToString(), row["itemName"].ToString(),
                            row["BuyerName"].ToString(), row["PFNo"].ToString(),
                            row["ItDesc"].ToString(), row["QtyUnit"].ToString(),
                            remain, remain,
                            row["GPQty"].ToString(),
                            row["Remarks"].ToString()
                            , row["SLNO"].ToString());
                        }
                        //else
                        //{
                        //    refresh();
                        //    MessageBox.Show("All Return quant");
                        //}
                    }
                    else
                    {

                        query = "SELECT GPID,SUM(GPQty)as total FROM Return_Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND PFID= " + IS.findPFID(row["PFNo"].ToString()) + "  and itemid=" + IS.findItemID(row["itemName"].ToString()) + "  and deleterow=0 AND deleterowR <> 1 GROUP BY GPID";
                        DataTable dt1 = dc.selectquery(query);
                        if ((dt1.Rows.Count > 0))
                        {

                            totalR = int.Parse(dt1.Rows[0]["total"].ToString());
                        }
                        else
                        {
                            totalR = 0;
                        }

                        query = "SELECT GPID,SUM(GPQty)as total FROM Return_Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND PFID= " + IS.findPFID(row["PFNo"].ToString()) + "  and itemid=" + IS.findItemID(row["itemName"].ToString()) + "  and deleterow=0 AND deleterowR = 1 GROUP BY GPID";
                        dt1 = dc.selectquery(query);
                        if ((dt1.Rows.Count > 0))
                        {

                            previous_Return_receive = int.Parse(dt1.Rows[0]["total"].ToString());
                        }
                        else
                        {
                            previous_Return_receive = 0;
                        }

                        query = "Select GPID,GpQty from Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND  PFID= " + IS.findPFID(row["PFNo"].ToString()) + "  and itemid=" + IS.findItemID(row["itemName"].ToString()) + " AND deleterow=0";
                        DataTable dt2 = dc.selectquery(query);
                        if ((dt2.Rows.Count > 0))
                        {
                            total_main_challan = int.Parse(dt2.Rows[0]["GpQty"].ToString());
                            Total_Return = previous_Return_receive + totalR;
                            remain = total_main_challan - Total_Return;
                            //int.Parse(row["ItDesc"].ToString()) = remain;                    

                        }
                        dgvItemEntry.Rows.Add(row["Ittype"].ToString(), row["itemName"].ToString(),
                        row["BuyerName"].ToString(), row["PFNo"].ToString(),
                        row["ItDesc"].ToString(), row["QtyUnit"].ToString(),
                        totalR, remain,
                        total_main_challan,
                        row["Remarks"].ToString()
                        , row["SLNO"].ToString());


                    }



                    //dt.Dispose();Totquantity
                }
                if (mode.Text == "Challan Edit")
                {
                    query = "Select sgsign from Return_Sender_Gate where SGGPID='" + cboSlno.SelectedValue + "' AND  rowslno=" + rslno + " AND sgsign=1 ";
                    dt = dc.selectquery(query);
                    if ((dt.Rows.Count > 0))
                    {
                        MessageBox.Show("Challan Already Received BY Sender Gate");
                        btnpreview.Enabled = false;
                        btnsave.Enabled = false;
                        dgvItemEntry.Enabled = false;
                    }
                }




            }
            else
            {
                MessageBox.Show("Data Not Found");
                cboSlno.Focus();
                refresh();
                txtGPDate.Text = "";
                cboSlno.SelectedIndex = -1;
                cboSlno.Text = "";
                //TxtIn.Text = "";
                return;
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



                if (cmdAdd.Text == "Replace")
                {
                    if (mode.Text == "Challan Edit")
                    {
                        query = "SELECT * From dbo.Return_Sender_Gate WHERE(rowslno =(SELECT MAX(rowslno)From dbo.Return_Sender_Gate WHERE sggpid = '" + cboSlno.SelectedValue + "')) AND (SGSign = 1) and sggpid = '" + cboSlno.SelectedValue + "'";
                        dt = dc.selectquery(query);
                        if ((dt.Rows.Count > 0))
                        {

                            MessageBox.Show("Edit Not Possible");
                            return;

                        }
                        if ((int.Parse(txtQty.Text)) > txttotal)
                        {
                            MessageBox.Show("Total Qty Existed");
                            return;
                            txtQty.Focus();
                        }
                        query = "SELECT GPID,SUM(GPQty)as total FROM Return_Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND PFID= " + IS.findPFID(cboPFNo.SelectedValue.ToString()) + "  and itemid=" + IS.findItemID(cboItemName.SelectedValue.ToString()) + "  and deleterow=0  and rowslno <>" + rslno + "  GROUP BY GPID";
                        dt = dc.selectquery(query);
                        if ((dt.Rows.Count > 0))
                        {

                            Present_return = int.Parse(dt.Rows[0]["total"].ToString()) + int.Parse(txtQty.Text.ToString());
                            previous_Return_receive = int.Parse(dt.Rows[0]["total"].ToString());

                            query = "Select GpId,GpQty from Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND PFID= " + IS.findPFID(cboPFNo.SelectedValue.ToString()) + " AND itemid=" + IS.findItemID(cboItemName.SelectedValue.ToString()) + " AND DELETEROW=0";
                            dt = dc.selectquery(query);
                            if ((Present_return > int.Parse(dt.Rows[0]["GpQty"].ToString())))
                            {
                                remain = int.Parse(dt.Rows[0]["GpQty"].ToString()) - previous_Return_receive;
                                if (remain >= 0)
                                {
                                    MessageBox.Show("Remaining quantity=" + (remain.ToString()));
                                    return;
                                    txtQty.Focus();
                                }
                                else
                                {
                                    MessageBox.Show("Total Qty Existed");
                                    return;
                                    txtQty.Focus();
                                }

                            }
                            else
                            {
                                query = "Select GpId,GpQty from Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND PFID= " + IS.findPFID(cboPFNo.SelectedValue.ToString()) + " AND itemid=" + IS.findItemID(cboItemName.SelectedValue.ToString()) + " AND DELETEROW=0";
                                dt = dc.selectquery(query);
                                total = int.Parse(dt.Rows[0]["GpQty"].ToString());
                                remain = total - Present_return;
                            }



                        }

                        else
                        {



                            query = "Select GpId,GpQty from Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND PFID= " + IS.findPFID(cboPFNo.SelectedValue.ToString()) + " AND itemid=" + IS.findItemID(cboItemName.SelectedValue.ToString()) + " AND DELETEROW=0";
                            dt = dc.selectquery(query);
                            if (((int.Parse(txtQty.Text)) <= int.Parse(dt.Rows[0]["GpQty"].ToString())))
                            {
                                remain = int.Parse(dt.Rows[0]["GpQty"].ToString()) - (int.Parse(txtQty.Text));


                            }
                            else
                            {
                                MessageBox.Show("Remaining quantity=" + (int.Parse(dt.Rows[0]["GpQty"].ToString())));
                                return;
                                txtQty.Focus();

                            }



                        }
                    }
                    else
                    {

                        //query = "SELECT GPID,SUM(GPQty)as total FROM Return_Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND PFID= " + IS.findPFID(cboPFNo.SelectedValue.ToString()) + "  and itemid=" + IS.findItemID(cboItemName.SelectedValue.ToString()) + " and deleterowr=1 and deleterow=0 GROUP BY GPID";
                        query = "SELECT GPID,SUM(GPQty)as total FROM Return_Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND PFID= " + IS.findPFID(cboPFNo.SelectedValue.ToString()) + "  and itemid=" + IS.findItemID(cboItemName.SelectedValue.ToString()) + "  and deleterow=0 GROUP BY GPID";
                        dt = dc.selectquery(query);
                        if ((dt.Rows.Count > 0))
                        {

                            Present_return = int.Parse(dt.Rows[0]["total"].ToString()) + int.Parse(txtQty.Text.ToString());
                            previous_Return_receive = int.Parse(dt.Rows[0]["total"].ToString());

                            query = "Select GpId,GpQty from Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND PFID= " + IS.findPFID(cboPFNo.SelectedValue.ToString()) + " AND itemid=" + IS.findItemID(cboItemName.SelectedValue.ToString()) + " AND DELETEROW=0";
                            dt = dc.selectquery(query);
                            if ((Present_return > int.Parse(dt.Rows[0]["GpQty"].ToString())))
                            {
                                remain = int.Parse(dt.Rows[0]["GpQty"].ToString()) - previous_Return_receive;
                                if (remain >= 0)
                                {
                                    MessageBox.Show("Remaining quantity=" + (remain.ToString()));
                                    return;
                                    txtQty.Focus();
                                }
                                else
                                {
                                    MessageBox.Show("Total Qty Existed");
                                    return;
                                    txtQty.Focus();
                                }

                            }
                            else
                            {
                                remain = int.Parse(dt.Rows[0]["GpQty"].ToString()) - Present_return;
                            }



                        }
                        else
                        {
                            query = "Select GpId,GpQty from Challan_Sub where GpId='" + cboSlno.SelectedValue + "' AND PFID= " + IS.findPFID(cboPFNo.SelectedValue.ToString()) + " AND itemid=" + IS.findItemID(cboItemName.SelectedValue.ToString()) + " AND DELETEROW=0";
                            dt = dc.selectquery(query);

                            if (int.Parse(dt.Rows[0]["GpQty"].ToString()) < int.Parse(txtQty.Text.ToString()))
                            {
                                MessageBox.Show("Total Qty Existed");
                                return;
                                txtQty.Focus();
                            }
                            remain = int.Parse(dt.Rows[0]["GpQty"].ToString()) - int.Parse(txtQty.Text.ToString());
                        }
                    }
                    query = "UPDATE Challan_Sub SET DeleteRowR = 3,EntryDate = '" + DateTime.Now.ToString("dd-MMM-yyyy") + "' ,EntryTime = '" + DateTime.Now.ToString("hh:mm:ss") + "' WHERE DeleteRow=0 And DeleteRowR=1 And GPID='" + cboSlno.SelectedValue + "' AND SLNO = " + slno + " ";

                    dt = dc.selectquery(query);



                    dgvItemEntry["Iteam_Group", RowIndex].Value = cboItemType.Text;
                    dgvItemEntry["Iteam_name", RowIndex].Value = cboItemName.Text;
                    dgvItemEntry["Buyer", RowIndex].Value = cboBuyer.Text;
                    dgvItemEntry["Pfno", RowIndex].Value = cboPFNo.Text;
                    dgvItemEntry["Description", RowIndex].Value = txtDesc.Text;
                    dgvItemEntry["Unit", RowIndex].Value = cboUnit.Text;
                    dgvItemEntry["Quantity", RowIndex].Value = txtQty.Text;
                    dgvItemEntry["Remaining", RowIndex].Value = remain;
                    dgvItemEntry["Remark", RowIndex].Value = txtRemarks.Text;
                    dgvItemEntry["SL", RowIndex].Value = slno;
                    cmdAdd.Enabled = false;
                    cmdAdd.Text = "ADD";
                }

                //CAL_Total();

                txtQty.Text = "";
                txtDesc.Text = "";
                txtRemarks.Text = "";



            }

            catch
            {

            }



        }




        private void dgvItemEntry_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //cmdAdd.Enabled = true;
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
            //    txtremain = int.Parse(row.Cells["Remaining"].Value.ToString());
            //    txttotal = int.Parse(row.Cells["Totquantity"].Value.ToString());
            //    txtQty.Text = row.Cells["Quantity"].Value.ToString();
            //    cmdAdd.Enabled = true;
            //    cmdAdd.Text = "Replace";
            //}

        }



        private void btnsave_Click(object sender, EventArgs e)
        {

            string strcomShort = "";
            int intGPNO;
            int intGPID;
            string StrChallan = "";
            int maxedit;



            if (cboSlno.Text == "")
            {
                MessageBox.Show("Select Challan SLNo");
                cboSlno.Focus();
                return;
            }
            if (dgvItemEntry.RowCount <= 0)
            {
                MessageBox.Show("Record Not Found");
                cmdAdd.Focus();
                return;
            }


            {

                try
                {

                    if (btnsave.Text == "&Save")
                    {

                        DialogResult YesNO = MessageBox.Show("Do you want to save ?", "confirmation !", MessageBoxButtons.YesNo);
                        if (YesNO.ToString() == "Yes")
                        {


                            if (!savechektext())
                            {

                                return;
                            }

                            string queryR = "SELECT DeleteRowR FROM Challan_Main where gpid=" + cboSlno.SelectedValue + " and DeleteRow=0";

                            dt = dc.selectquery(queryR);


                            if (int.Parse(dt.Rows[0]["DeleteRowR"].ToString()) == 0)
                            {
                                MessageBox.Show("Please Receive Challan First From Your Challan Receiver", "confirmation !", MessageBoxButtons.OK);

                                return;
                            }


                            string queryrowslR = "SELECT Max(rowslno) AS rowslno FROM Return_Challan_Main where gpid=" + cboSlno.SelectedValue + " and DeleteRow=0";

                            dt = dc.selectquery(queryrowslR);

                            if ((dt.Rows.Count > 0) && (dt.Rows[0]["rowslno"].ToString() != ""))
                            {

                                rslno = int.Parse(dt.Rows[0]["rowslno"].ToString());


                            }


                            string queryAgainR = "SELECT DeleteRowR FROM Return_Challan_Main where gpid=" + cboSlno.SelectedValue + " and DeleteRow=0 and rowslno=" + rslno + " ";

                            dt = dc.selectquery(queryAgainR);

                            if (dt.Rows.Count != 0)
                            {

                                if (int.Parse(dt.Rows[0]["DeleteRowR"].ToString()) == 0)
                                {
                                    MessageBox.Show("Call Receiver to receive previous return challan from Return challan receiver", "Alert !", MessageBoxButtons.OK);

                                    return;
                                }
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

                            //EditNo ber korer jnno--------------------------------------


                            string squery = "SELECT Max(EditNo) As MaxEditNo FROM Return_Challan_Sub where gpid='" + cboSlno.SelectedValue + "' and DeleteRowR=1";

                            dt = dc.selectquery(squery);


                            if (dt.Rows[0]["MaxEditNo"].ToString() == "")
                            {
                                maxedit = 1;


                            }
                            else
                            {
                                maxedit = int.Parse(dt.Rows[0]["MaxEditNo"].ToString()) + 1;
                            }
                            //Returnable ber korer jnno--------------------------------------


                            if (chkReturn.Checked == true)
                            {
                                Returnable = "YES";
                                ReturnDate = txtRDate.Text;
                            }
                            else if (chkReturn.Checked == false)
                            {
                                Returnable = "NO";
                                ReturnDate = "01-Jan-1900";
                            }

                            //maxrow ber korer jnno--------------------------------------

                            if (mode.Text == "Challan Entry")
                            {
                                string querygpid = "SELECT Max(Rowslno) As MaxrowslNo FROM Return_Challan_Main  ";
                                dt = dc.selectquery(querygpid);
                                if (dt.Rows.Count > 0)
                                {
                                    maxrow = int.Parse(dt.Rows[0]["MaxrowslNo"].ToString()) + 1;
                                }
                                else
                                {
                                    maxrow = 1;
                                }
                                //insert table query_Return_Challan_main-------------------------------------------------------------------

                                query_Return_Challan_main = @"INSERT INTO Return_Challan_Main(rowslno,CompID,GPID,Gpdate,EMPID,MSID,SenderId,ReceiverId,CReceiverId,Driverid,
                                                                 authid,pid,Vehicleno,OutTime,CType,Returnable,ReturnDate,UserID,PCName,EntryDate,EntryTime) 
                                                                 VALUES (" + maxrow + "," + com.CompanyInfo.Rows[0]["CompID"].ToString() + "," + cboSlno.SelectedValue + ",'" + txtGPDate.Text
                                                             + "'," + IS.findempID(Empcode.Text, TxtComid.Text) + "," + IS.findRCompid(cboofms.Text) + ","
                                                             + IS.findempID(Empcode3.Text, strcompid) + "," + IS.findempID(Empcode4.Text, txtcomid2.Text) + ","
                                                             + IS.findempID(Empcode2.Text, txtcomid2.Text) + "," + cbodname.SelectedValue + "," + CboAuth.SelectedValue + ","
                                                             + IS.findPurposeid(Cbopurpose.Text) + ",'" + cbovehicleno.Text + "',CONVERT(VARCHAR(8), getdate(), 108)," + challantypeNO + ",'" + Returnable + "','" + ReturnDate + "',"
                                                             + com.UserInfo.Rows[0]["UserID"].ToString() + ",'" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),CONVERT(VARCHAR(8), getdate(), 108))";

                                //insert table Return_Challan_Sub-------------------------------------------------------------------

                                foreach (DataGridViewRow row in dgvItemEntry.Rows)
                                {
                                    query_Return_Challan_Sub = query_Return_Challan_Sub + @"INSERT INTO Return_Challan_Sub(rowslno,GPID,ittype,ItemID,BuyerID,PFID,ItDesc,QtyUnit,GPQty,Remarks,SLNO,UserID,PCName,EntryDate,
                                                                EntryTime,EditNo,GPDate) VALUES (" + maxrow + "," + cboSlno.SelectedValue + ",'" + row.Cells["Iteam_Group"].Value.ToString() + "',"
                                                                + IS.findItemID(row.Cells["Iteam_name"].Value.ToString()) + "," + IS.findMainBuyerID(IS.findPFID(row.Cells["Pfno"].Value.ToString())) + ","
                                                                + IS.findPFID(row.Cells["Pfno"].Value.ToString()) + ",'" + row.Cells["Description"].Value.ToString().Replace("'", "''") + "','"
                                                                + row.Cells["Unit"].Value.ToString() + "'," + row.Cells["Quantity"].Value.ToString() + ",'" + row.Cells["Remark"].Value.ToString().Replace("'", "''")
                                                                + "'," + row.Cells["SL"].Value.ToString() + "," + com.UserInfo.Rows[0]["UserID"].ToString() + ",'" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "','"
                                                                + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("hh:mm:ss") + "'," + maxedit + ",'" + txtGPDate.Text + "')";

                                    //dc.nonselcetquery(query_Return_Challan_Sub);

                                    //                                    query_Return_Challan_Sub_Edit =query_Return_Challan_Sub_Edit+ @"INSERT INTO Return_Challan_Sub_Del_Edit(rowslno,GPID,ittype,ItemID,BuyerID,PFID,ItDesc,QtyUnit,GPQty,Remarks,DeleteRow,SLNO,UserID,PCName,EntryDate,
                                    //                                                                                    EntryTime) VALUES (" + maxrow + ",'" + cboSlno.SelectedValue + "','" + cboItemType.SelectedValue.ToString() + "',"
                                    //                                                                   + IS.findItemID(cboItemName.SelectedValue.ToString()) + "," + IS.findBuyerid(cboBuyer.SelectedValue.ToString()) + ","
                                    //                                                                   + IS.findPFID(cboPFNo.SelectedValue.ToString()) + ",'" + txtDesc.Text.ToString() + "','"
                                    //                                                                   + cboUnit.Text.ToString() + "'," + txtQty.Text.ToString() + ",'" + txtRemarks.Text.ToString()
                                    //                                                                   + "',0," + slno + "," + com.UserInfo.Rows[0]["UserID"].ToString() + ",'" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE()))),CONVERT(VARCHAR(8), getdate(), 108))";

                                    query_Return_Challan_Sub_Edit = query_Return_Challan_Sub_Edit + @"INSERT INTO Return_Challan_Sub_Del_Edit(rowslno,GPID,ittype,ItemID,BuyerID,PFID,ItDesc,QtyUnit,GPQty,Remarks,DeleteRow,SLNO,UserID,PCName,EntryDate,
                                                                EntryTime) VALUES (" + maxrow + "," + cboSlno.SelectedValue + ",'" + row.Cells["Iteam_Group"].Value.ToString() + "',"
                                                                + IS.findItemID(row.Cells["Iteam_name"].Value.ToString()) + "," + IS.findMainBuyerID(IS.findPFID(row.Cells["Pfno"].Value.ToString())) + ","
                                                                + IS.findPFID(row.Cells["Pfno"].Value.ToString()) + ",'" + row.Cells["Description"].Value.ToString().Replace("'", "''") + "','"
                                                                + row.Cells["Unit"].Value.ToString() + "'," + row.Cells["Quantity"].Value.ToString() + ",'" + row.Cells["Remark"].Value.ToString().Replace("'", "''")
                                                                + "',0," + row.Cells["SL"].Value.ToString() + "," + com.UserInfo.Rows[0]["UserID"].ToString() + ",'" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "','"
                                                                + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("hh:mm:ss") + "')";


                                    //dc.nonselcetquery(query_Return_Challan_Sub_Edit);

                                }
                                //insert table Sender_Gate-------------------------------------------------------------------

                                query_Return_sender_Gate = @"INSERT INTO Return_Sender_Gate(Rowslno,SGCompID,SGGPID,SGsign) values(" + maxrow + "," + com.CompanyInfo.Rows[0]["CompID"].ToString() + ","
                                                                + cboSlno.SelectedValue + " ,0)";

                                //insert table Receiver_Gate-------------------------------------------------------------------

                                query_Return_Receiver_Gate = @"INSERT INTO Return_Receiver_Gate(Rowslno,RGCompID,RGGPID,RGsign) values(" + maxrow + "," + IS.findRCompid(cboofms.Text) + ","
                                                                + cboSlno.SelectedValue + " ,0)";

                            }



                            //insert table MailSender-------------------------------------------------------------------

                            string query_MailReceiver = @"Insert into  MailSender( Receiver_Name, Receiver_Designation, Receiver_Empcode, Receiver_HeadName, 
                                                              Receiver_HeadDesignation, Receiver_HeadEmpcode,  Received_ComId, Receiver_Department, Receiver_Section, 
                                                              Receiver_mailId, Receiver_HeadMailId, Deleterow, Send_Sign,Challan_Cate, Challan_type, Challan_No,Send_Date,Received_Comname)
                                                              SELECT Empname, Designation,Empcode,Headname,HeadDesignation, Headcode, compid,Department, [Section],mailId, 
                                                              HeadmailId,0,0,'Return Challan','" + challantype + "','" + cboSlno.Text + "','" + txtGPDate.Text + "','" + IS.findComname(txtcomid2.Text)
                                                          + "' From dbo.InfoEmp Where (EmpId = " + Receiver_empid_mail + ")";

                            string query_select_Mailsender = @"SELECT Empname,Designation ,Empcode,compid,department,section  From dbo.InfoEmp Where EmpId = " +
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

                            }
                            string query_Mail_sender_Update = @"Update MailSender SET Sender_Name='" + empname + "', Sender_Designation='"
                                                                + designation + "', Sender_Empcode='" + Sender_code + "', Sender_ComName = '"
                                                                + IS.findComname(compid) + "', Sender_Comid='" + compid + "', Sender_Department='"
                                                                + department + "', Sender_Section='" + section + "' Where (Challan_No = '" + cboSlno.Text + "')";

                            //----------------------------------------------------------------


                            query_main = query_Return_Challan_main + query_Return_sender_Gate + query_Return_Receiver_Gate + query_MailReceiver + query_Mail_sender_Update + query_Return_Challan_Sub + query_Return_Challan_Sub_Edit;

                            //dc.nonselcetquery(query_main);

                            if (dc.nonselcetquery(query_main))
                            {

                                MessageBox.Show("Data Successfully Saved");
                            }
                            else
                            {
                                MessageBox.Show("Data  Update Failed");
                            }
                            AgainReturn.Checked = false;
                            query_Return_Challan_Sub = "";
                            query_Return_Challan_Sub_Edit = "";
                            refresh();
                            TxtIn.Text = " " + DateTime.Now.ToString("hh:mm") + " ";
                        }
                    }
                    else
                    {
                        DialogResult YesN = MessageBox.Show("Do you want to Update ?", "confirmation !", MessageBoxButtons.YesNo);
                        if (YesN.ToString() == "Yes")
                        {
                            if (chkReturn.Checked == true)
                            {
                                Returnable = "YES";
                                ReturnDate = txtRDate.Text;
                            }
                            else if (chkReturn.Checked == false)
                            {
                                Returnable = "NO";
                                ReturnDate = "01-Jan-1900";
                            }

                            string querygpid = "SELECT Max(Rowslno) As MaxrowslNo FROM Return_Challan_Main where GPID=" + cboSlno.SelectedValue + " ";
                            dt = dc.selectquery(querygpid);
                            if (dt.Rows.Count > 0)
                            {
                                maxrow = int.Parse(dt.Rows[0]["MaxrowslNo"].ToString());
                            }

                            string query_Challan_main_Update = @"Update Return_Challan_Main SET  Returnable='"
                                                              + Returnable + "', ReturnDate='" + ReturnDate
                                                              + "', UserID=" + com.UserInfo.Rows[0]["UserID"].ToString() + ",PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString()
                                                              + "', EntryDate='" + DateTime.Now.ToString("dd-MMM-yyyy") + "',EntryTime='" + DateTime.Now.ToString("hh:mm:ss")
                                                              + "'  Where ( GPID=" + cboSlno.SelectedValue + " ) And  (Return_Challan_Main.DeleteRow = 0)    And  (Return_Challan_Main.DeleteRowR = 0) ";
                            //dc.nonselcetquery(query_Challan_main_Update);

                            foreach (DataGridViewRow row in dgvItemEntry.Rows)
                            {
                                query_Challan_Update = query_Challan_Update + @"Update Return_Challan_Sub SET  ittype='"
                                                             + row.Cells["Iteam_Group"].Value.ToString() + "', ItemID='" + IS.findItemID(row.Cells["Iteam_name"].Value.ToString())
                                                             + "', BuyerID = '" + IS.findMainBuyerID(IS.findPFID(row.Cells["Pfno"].Value.ToString())) + "', PFID='" + IS.findPFID(row.Cells["Pfno"].Value.ToString())
                                                             + "', ItDesc='" + row.Cells["Description"].Value.ToString().Replace("'", "''") + "', QtyUnit='" + row.Cells["Unit"].Value.ToString()
                                                             + "', GPQty=" + row.Cells["Quantity"].Value.ToString() + ",Remarks='" + row.Cells["Remark"].Value.ToString().Replace("'", "''")
                                                             + "', UserID=" + com.UserInfo.Rows[0]["UserID"].ToString() + ",PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString()
                                                             + "', EntryDate='" + DateTime.Now.ToString("dd-MMM-yyyy") + "',EntryTime='" + DateTime.Now.ToString("hh:mm:ss")
                                                             + "'  Where ( GPID=" + cboSlno.SelectedValue + " ) and SLNO=" + row.Cells["SL"].Value.ToString() + " And  (Return_Challan_Sub.DeleteRow = 0)    And  (Return_Challan_Sub.DeleteRowR = 0)";

                                query_Return_Challan_Sub_Edit = query_Return_Challan_Sub_Edit + @"INSERT INTO Return_Challan_Sub_Del_Edit(rowslno,GPID,ittype,ItemID,BuyerID,PFID,ItDesc,QtyUnit,GPQty,Remarks,DeleteRow,SLNO,UserID,PCName,EntryDate,
                                                                EntryTime) VALUES (" + maxrow + "," + cboSlno.SelectedValue + ",'" + row.Cells["Iteam_Group"].Value.ToString() + "',"
                                                              + IS.findItemID(row.Cells["Iteam_name"].Value.ToString()) + "," + IS.findMainBuyerID(IS.findPFID(row.Cells["Pfno"].Value.ToString())) + ","
                                                              + IS.findPFID(row.Cells["Pfno"].Value.ToString()) + ",'" + row.Cells["Description"].Value.ToString().Replace("'", "''") + "','"
                                                              + row.Cells["Unit"].Value.ToString() + "'," + row.Cells["Quantity"].Value.ToString() + ",'" + row.Cells["Remark"].Value.ToString().Replace("'", "''")
                                                              + "',2," + row.Cells["SL"].Value.ToString() + "," + com.UserInfo.Rows[0]["UserID"].ToString() + ",'" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "','"
                                                              + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("hh:mm:ss") + "')";

                            }

                            query_main = query_Challan_main_Update + query_Challan_Update + query_Return_Challan_Sub_Edit;

                            if (dc.nonselcetquery(query_main))
                            {

                                MessageBox.Show("Data Successfully Update");
                            }
                            else
                            {
                                MessageBox.Show("Data  Update Failed");
                            }
                            query_Challan_Update = "";
                            query_Return_Challan_Sub_Edit = "";
                            refresh();



                        }
                    }


                }


                catch
                {
                }
            }
        }




        private void btnnew_Click(object sender, EventArgs e)
        {

            //btndelete.Enabled = true;
            refresh();

            if (btnnew.Text == "New")
            {
                btnpreview.Enabled = true;
                btnsave.Enabled = true;
                dgvItemEntry.Enabled = true;
                AgainReturn.Enabled = true;
                AgainReturn.Checked = false;
                dgvItemEntry.AllowUserToDeleteRows = true;
                btnsave.Text = "&Save";
                cmdAdd.Text = "ADD";
                //cboSlno.SelectedIndex = -1; ;
                //btndelete.Enabled = false ;
                cmdShow.Enabled = true;
                cboofms.Enabled = false;
                CboAuth.Enabled = true;
                Cbopurpose.Enabled = false;
                //chkReturn.Enabled = true;
                Empcode.Enabled = true;
                Empcode2.Enabled = true;
                //Empcode2.Enabled = true;
                TxtIn.Text = " " + DateTime.Now.ToString("hh:mm") + " ";
                cbodname.Enabled = true;
                cbovehicleno.Enabled = true;
                btnnew.Text = "Edit";
                cboSlno.DropDownStyle = ComboBoxStyle.DropDownList;
                CboCarrier.Enabled = true;
                mode.Text = "Challan Entry";
                txtGPDate.Text = IS.FindGpdate();
                cmdAdd.Enabled = false;
                //TxtIn.Text = " " + DateTime.Now.ToString("hh:mm") + " ";
                Empcode.Enabled = true;
                Empcode2.Enabled = true;


            }
            else
            {

                btnpreview.Enabled = true;
                btnsave.Enabled = true;
                cmdAdd.Enabled = false;
                dgvItemEntry.AllowUserToDeleteRows = false;
                AgainReturn.Enabled = false;
                AgainReturn.Checked = true;

                txtGPDate.Text = "";
                btnnew.Text = "New";
                btnsave.Text = "Update";
                cmdAdd.Text = "ADD";
                cmdShow.Enabled = true;
                cboofms.Enabled = false;
                CboAuth.Enabled = true;
                Cbopurpose.Enabled = false;
                txtRDate.Enabled = false;
                CboCarrier.Enabled = false;
                Empcode.Enabled = true;
                Empcode2.Enabled = true;

                cbodname.Enabled = true;
                cbovehicleno.Enabled = true;
                cboSlno.Enabled = true;
                //btndelete.Enabled = true;
                //TxtIn.Enabled = true;
                Empcode.Enabled = false;
                Empcode2.Enabled = false;
                cboSlno.DropDownStyle = ComboBoxStyle.DropDownList;
                //cboSlno.DropDownStyle = ComboBoxStyle.Simple;
                mode.Text = "Challan Edit";
                IS.findUser_challan(cboSlno, strcompid, userid);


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
            query = "SELECT DISTINCT GPID FROM Return_Challan_Main WHERE gpid =" + cboSlno.SelectedValue + " ";

            DataTable dt1 = dc.selectquery(query);
            if ((dt1.Rows.Count > 0))
            {




                ReportViwer RP;
                DataTable dt = new DataTable();
                string year = Gtrack.Extra.call.Year.ToString();

                Newgpid = IS.findGpid(cboSlno.Text);

                Com_short_name = IS.FindComShortNmae(strcompid);

                emb_pkg = IS.findEMB_PAK(Newgpid);
                rptname = Com_short_name;


                query = "Truncate table Temp_report_" + rptname + "";
                dc.nonselcetquery(query);

                //Newgpid=IS.findGpid(cboSlno.Text);


                query = "insert into Temp_report_" + rptname + " (gpid,gp_year) values (" + Newgpid + ",'" + year + "') ";
                dc.nonselcetquery(query);

                if (emb_pkg != "")
                {
                    if (emb_pkg == "EMB")
                    {
                        rptname = Com_short_name + "_EMB";
                    }
                    else if (emb_pkg == "PKG")
                    {
                        rptname = Com_short_name + "_PKG";
                    }
                }
                else
                {
                    rptname = Com_short_name;
                }


                RP = new ReportViwer("Return Challan", dt, rptname, "");
                RP.Show();
            }
            else
            {
                MessageBox.Show("Create Return Challan First");
                cboSlno.Focus();
                return;
            }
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
            //txtdlince.SelectedIndex = -1;


        }

        private void cboItemType_SelectedIndexChanged(object sender, EventArgs e)
        {

            query = "SELECT itemName FROM new_Item_Name WHERE itemType='" + cboItemType.SelectedValue + "'";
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

        }
        private void CboCarrier_SelectedIndexChanged(object sender, EventArgs e)
        {

            query = "SELECT CompID,ComShortName FROM Company_Information WHERE CompID='" + CboCarrier.SelectedValue + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                TxtComid.Text = dt.Rows[0]["CompID"].ToString();
                //txtcomid2.Text = dt.Rows[0]["CompID"].ToString();
                //RSCompid = int.Parse(dt.Rows[0]["CompID"].ToString());
                Empcode.Text = "";
                Cboname.Text = "";


            }
        }

        private void Empcode_Leave(object sender, EventArgs e)
        {
           try
           {
               if (Empcode.Text != "")
               {
                   if (TxtComid.Text == "")
                   {
                       MessageBox.Show("Select Carrier Company");
                       Empcode.Text = "";
                       return;
                   }
                   if (TxtComid.Text != "")
                   {
                       query = "SELECT empid,empName FROM infoemp where empcode= '" + Empcode.Text + "' and compid=" + TxtComid.Text + " and mleft=0 ";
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
                           Empcode.Focus();

                       }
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
                        //Empcode2.Text = "";
                        return;
                    }

                    query = "SELECT empid,empName FROM infoemp where empcode= '" + Empcode2.Text + "' and compid=" + txtcomid2.Text + " and mleft=0";
                    dt = dc.selectquery(query);
                    if (dt.Rows.Count > 0)
                    {
                        Cborcv.Text = dt.Rows[0]["empName"].ToString();
                        //Receiver_empid_mail = dt.Rows[0]["empid"].ToString();

                    }

                    else
                    {
                        MessageBox.Show("Sorry,Check Your Employee Code");
                        //cboReceiver.Text = "";
                        Empcode2.Text = "";
                        //Empcode2.Focus();

                    }
                }
            }
            catch
            {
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
            if (TxtIn.Text == "")
            {
                MessageBox.Show("Type  Time");
                TxtIn.Focus();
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


        private bool savechektext()
        {
            if (cboSlno.Text == "")
            {
                MessageBox.Show("Select Challan No");
                cboSlno.Focus();
                return false;
            }
            if (cboofms.Text == "")
            {
                MessageBox.Show("Select Company Name");
                cboofms.Focus();
                return false;
            }
            if (CboAuth.Text == "")
            {
                MessageBox.Show("Select Authorized Name");
                CboAuth.Focus();
                return false;
            }
            if (Cbopurpose.Text == "")
            {
                MessageBox.Show("Select Purpose");
                Cbopurpose.Focus();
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
            if (Cborcv.Text == "")
            {
                MessageBox.Show("Type  Name");
                Cborcv.Focus();
                return false;
            }
            if (txtGPDate.Text == "")
            {
                MessageBox.Show("Type Challan Date");
                txtGPDate.Focus();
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
            //if (TxtIn.Text == "")
            //{
            //    MessageBox.Show("Type  Time");
            //    TxtIn.Focus();
            //    return false;
            //}



            return true;

        }

        private void refresh()
        {
            cboofms.SelectedIndex = -1;
            CboAuth.SelectedIndex = -1;
            Cbopurpose.SelectedIndex = -1;
            cbocomname.SelectedIndex = -1;
            //cboSlno.SelectedIndex = -1;
            //cboSlno.Text = "";
            txtRDate.Text = "";

            cboSender.Text = "";
            Empcode.Text = "";
            Cboname.Text = "";
            Empcode2.Text = "";
            cboReceiver.Text = "";
            //chkReturn.Checked = false;
            TxtComid.Text = "";
            txtcomid2.Text = "";
            Empcode2.Text = "";
            Empcode3.Text = "";
            Empcode4.Text = "";
            Cborcv.Text = "";
            cbodname.Text = "";
            Cbopurpose.Text = "";
            txtdlince.SelectedIndex = -1;
            cbodname.SelectedIndex = -1;
            cbovehicleno.SelectedIndex = -1;


            cboUnit.SelectedIndex = -1;
            cboBuyer.SelectedIndex = -1;
            txtQty.Text = "";
            txtDesc.Text = "";
            cboItemName.SelectedIndex = -1;
            cboItemType.SelectedIndex = -1;
            //AgainReturn.Checked = false;
            txtRemarks.Text = "";

            txtname.Text = "";
            OptShipment.Checked = false;
            OptGarments.Checked = false;
            OptOthgoods.Checked = false;
            optemb.Checked = false;
            optpack.Checked = false;
            chkReturn.Checked = false;
            dgvItemEntry.Rows.Clear();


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

        private void Empcode2_KeyPress(object sender, KeyPressEventArgs e)
        {

            this.keyDownNext(sender, e);
        }

        private void Empcode_KeyPress(object sender, KeyPressEventArgs e)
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



        private void optinner_Click(object sender, EventArgs e)
        {
            Empcode.Text = "";
            Cboname.Text = "";
            TxtComid.Text = " " + com.CompanyInfo.Rows[0]["CompID"].ToString() + " ";
        }

        private void optouter_Click(object sender, EventArgs e)
        {
            Empcode.Text = "";
            Cboname.Text = "";
            TxtComid.Text = txtcomid2.Text;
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
                txtremain = int.Parse(row.Cells["Remaining"].Value.ToString());
                txttotal = int.Parse(row.Cells["Totquantity"].Value.ToString());
                txtQty.Text = row.Cells["Quantity"].Value.ToString();
                cmdAdd.Enabled = true;
                cmdAdd.Text = "Replace";
            }
        }



        public void CAL_Total()
        {

            //try
            //{
            //    int sum = 0;
            //    for (int i = 0; i < dgvItemEntry.Rows.Count; ++i)
            //    {
            //        sum += Convert.ToInt32(dgvItemEntry.Rows[i].Cells["Quantity"].Value);
            //    }
            //    txttotalE.Text = sum.ToString();
            //}
            //catch
            //{
            //}
        }

        private void dgvItemEntry_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
            //CAL_Total();
        }

        private void dgvItemEntry_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            //CAL_Total();
        }










    }
}
