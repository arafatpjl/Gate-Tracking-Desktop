using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

namespace Gtrack.form
{




    class Find
    {
        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();

        DataTable dt = null;

        string query = "";
        string itemType = "";
        string ItemID = "";
        string Buyerid = "";
        string Buyername = "";
        string MerchandiserName = "";
        string Finddid = "";
        string FindVehicelid = "";
        string FindPurposeid = "";
        string FindItmGroupid = "";
        string currdate = "";
        string Empid = "";
        string FindPfid = "";
        string StrPal;
        string StrChallan;
        string comname = "";
        string AuthName = "";
        string EmpName = "";
        string EmpCode = "";
        string ComShortNmae = "";
        int gpid;
        string EMBNO = "";
        string CompID;
        int Rcomnpid;
        string outcomname;

        public int findGpid(string Get_Gpno)
        {

            query = " SELECT GPID from NEW_GP where GPNo='" + Get_Gpno + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                gpid = int.Parse(dt.Rows[0]["GPID"].ToString());

            }
            return gpid;
        }

        public string findComname(string compid)
        {

            query = " SELECT CompName FROM Company_Information WHERE CompID=" + compid + "";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                comname = dt.Rows[0]["CompName"].ToString();

            }
            return comname;
        }
        public string findoutComname(string compid)
        {

            query = " SELECT CompName FROM Out_Company_Information WHERE CompID=" + compid + "";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                outcomname = dt.Rows[0]["CompName"].ToString();

            }
            return outcomname;
        }

        public int findRCompid(string compname)
        {

            query = " SELECT CompID FROM Company_Information WHERE CompName='" + compname + "' ";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                Rcomnpid = int.Parse(dt.Rows[0]["CompID"].ToString());

            }
            return Rcomnpid;
        }

        public string Findcompid(int Getempid)
        {

            query = " SELECT CompID FROM infoemp WHERE empID=" + Getempid + "";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                CompID = dt.Rows[0]["CompID"].ToString();

            }
            return CompID;
        }
        public string findEMB_PAK(int Get_GpID)
        {

            query = @"SELECT  Substring(dbo.Challan_Main.EMBNO,0,4) AS EMBNO 
                     FROM  dbo.Challan_Main 
                     WHERE  Challan_Main.GPID=" + Get_GpID + "  AND (Challan_Main.DeleteRow = 0) ";

            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                EMBNO = dt.Rows[0]["EMBNO"].ToString();

            }
            return EMBNO;
        }

        public string findOUTEMB_PAK(int Get_GpID)
        {

            query = @"SELECT  Substring(dbo.OutCmpy_Challan_Main.EMBNO,0,4) AS EMBNO 
                     FROM  dbo.OutCmpy_Challan_Main 
                     WHERE  OutCmpy_Challan_Main.GPID=" + Get_GpID + "  AND (OutCmpy_Challan_Main.DeleteRow = 0) ";

            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                EMBNO = dt.Rows[0]["EMBNO"].ToString();

            }
            return EMBNO;
        }

        public void findDept(ComboBox cmbdept, string comp)
        {

            query = " SELECT Distinct DeptName FROM Dept_Name Where CompID='" + comp + "' And Status=0";
            cmbdept.DataSource = dc.selectquery(query);
            cmbdept.ValueMember = "DeptName";
            cmbdept.DisplayMember = "DeptName";
            cmbdept.SelectedIndex = -1;
        }

        public void findsubDept(ComboBox cbosubdept, string comp, string subdpt)
        {

            query = "SELECT Distinct A.SubDeptName FROM Sub_Dept_Name AS A Inner join Dept_Name As B On A.CompID=B.CompID And A.DeptName=B.DeptName Where A.CompID='" + comp + "' And A.Status=0 And A.DeptName='" + subdpt + "'";
            cbosubdept.DataSource = dc.selectquery(query);
            cbosubdept.ValueMember = "SubDeptName";
            cbosubdept.DisplayMember = "SubDeptName";
            cbosubdept.SelectedIndex = -1;
        }

        public string findItemID(string ItID)
        {

            query = "SELECT itemID FROM new_Item_Name WHERE itemName='" + ItID + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                ItemID = dt.Rows[0]["itemID"].ToString();

            }
            return ItemID;
        }


        public string findItemType(string Iteamtype)
        {

            query = "SELECT itemType FROM new_Item_Name WHERE itemName='" + Iteamtype + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                itemType = dt.Rows[0]["itemType"].ToString();

            }
            return itemType;
        }

        public string findBuyerid(string Byrname)
        {

            query = "SELECT BuyerID FROM New_Buyer WHERE BuyerName='" + Byrname + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                Buyerid = dt.Rows[0]["BuyerID"].ToString();

            }
            return Buyerid;
        }

        public string findMainBuyerID(string PfId)
        {

            query = "SELECT BuyerID FROM New_Buyer WHERE (BuyerName=(SELECT  BuyerName FROM dbo.New_PFNo WHERE(PFID = '" + PfId + "') AND (Sign = 1))) AND SIGN=1";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                Buyerid = dt.Rows[0]["BuyerID"].ToString();

            }
            return Buyerid;
        }

        public string findMainBuyer(string Byrname)
        {

            //query = "SELECT MainBuyerName FROM New_Buyer WHERE (BuyerName=(SELECT  BuyerName FROM dbo.New_PFNo WHERE(PFID = '" + PfId + "') AND (Sign = 1))) AND SIGN=1";
            query = "SELECT MainBuyerName FROM New_Buyer WHERE BuyerName='" + Byrname + "' AND SIGN=1 ";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                Buyername = dt.Rows[0]["MainBuyerName"].ToString();

            }
            return Buyername;
        }

        public string findDid(string Driver)
        {

            query = "SELECT DID FROM INFODRIVER WHERE DName='" + Driver + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                Finddid = dt.Rows[0]["DID"].ToString();

            }
            return Finddid;
        }
        public string findVehicelid(string vehicel)
        {

            query = "SELECT VehicleID FROM InfoVehicle WHERE Vehicleno='" + vehicel + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                FindVehicelid = dt.Rows[0]["VehicleID"].ToString();

            }
            return FindVehicelid;
        }
        //public string findPurposeid(string purpose, int userid)
        //{

        //    query = "SELECT pid FROM   new_purpose WHERE purpose='" + purpose + "' and UserID='" + userid + "'";
        //    dt = dc.selectquery(query);
        //    if (dt.Rows.Count > 0)
        //    {
        //        FindPurposeid = dt.Rows[0]["pid"].ToString();

        //    }
        //    return FindPurposeid;
        //}
        public string findPurposeid(string purpose)
        {

            query = "SELECT pid FROM   new_purpose WHERE purpose='" + purpose + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                FindPurposeid = dt.Rows[0]["pid"].ToString();

            }
            return FindPurposeid;
        }
        public string findItmGroupid(string Iteam)
        {

            query = "SELECT itmid FROM   new_Item_Type WHERE itemType='" + Iteam + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                FindItmGroupid = dt.Rows[0]["itmid"].ToString();

            }
            return FindItmGroupid;
        }

        public string addMerchandiserName()
        {

            query = "SELECT Merchandiser FROM New_Merchandiser";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                MerchandiserName = dt.Rows[0]["Merchandiser"].ToString();

            }
            return MerchandiserName;

        }
        public string FindEmpName(int empid)
        {

            query = "SELECT empName FROM infoemp WHERE empID=" + empid + "";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                EmpName = dt.Rows[0]["empName"].ToString();

            }
            return EmpName;

        }
        public string FindOutEmpName(int empid)
        {

            query = "SELECT empName FROM OutCmpy_InfoEmp WHERE empID=" + empid + "";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                EmpName = dt.Rows[0]["empName"].ToString();

            }
            return EmpName;

        }
        public string FindEmpCODE(int empid)
        {

            query = "SELECT empcode FROM infoemp WHERE empID=" + empid + "";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                EmpCode = dt.Rows[0]["empcode"].ToString();

            }
            return EmpCode;

        }
        public string FindOutEmpCODE(int empid)
        {

            query = "SELECT empcode FROM OutCmpy_InfoEmp WHERE empID=" + empid + "";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                EmpCode = dt.Rows[0]["empcode"].ToString();

            }
            return EmpCode;

        }
        public string FindGpdate()
        {

            //query = "SELECT Holiday FROM Daily_Process_Status WHERE prDate='" + date + "'";
            //dt = dc.selectquery(query);
            //if (dt.Rows.Count > 0)
            //{

                
            //    var today = DateTime.Now;
            //    date = today.AddDays(-1).ToString("dd-MMM-yyyy");

            //}
            //else
            //{
            //    date = "" + date + "";   
            //}
            //return date;

            query = "SELECT MAX(prDate) AS prDate FROM Daily_Process_Status WHERE prDate <= Getdate() AND HOLIDAY=0";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                //currdate = dt.Rows[0]["prDate"].ToString();


                currdate = DateTime.Parse(dt.Rows[0]["prDate"].ToString()).ToString("dd-MMM-yyyy");
                //var today = DateTime.Now;
                //date = today.AddDays(-1).ToString("dd-MMM-yyyy");

            }
            else
            {
                currdate = "" + currdate + "";
            }
            return currdate;
        }
        public void addPurposeid(ComboBox Cbopurpose, string compid, int userid)
        {

            query = "SELECT dbo.new_purpose.purpose, dbo.new_purpose.pid, dbo.Sys_User_Name_UP.UserID, dbo.new_purpose.CompId "
                     + " FROM  dbo.new_purpose INNER JOIN dbo.Sys_User_Name_UP ON dbo.new_purpose.UserID = dbo.Sys_User_Name_UP.UserID "
                     + " Where Deleterow=0 AND (dbo.new_purpose.CompId = " + compid + ")  AND dbo.Sys_User_Name_UP.UserID ='" + userid + "' ";


            Cbopurpose.DataSource = dc.selectquery(query);
            Cbopurpose.ValueMember = "pid";
            Cbopurpose.DisplayMember = "purpose";
            Cbopurpose.SelectedIndex = -1;
        }
        public void RChalln(ComboBox cmdslno, string compid)
        {

            query = @"SELECT dbo.New_GP.GPID, dbo.New_GP.GPNo FROM  dbo.New_GP INNER JOIN dbo.Challan_Main ON dbo.New_GP.GPID = dbo.Challan_Main.GPID INNER JOIN 
                      dbo.Receiver_Gate ON dbo.New_GP.GPID = dbo.Receiver_Gate.RGGPID AND dbo.Challan_Main.MSID = dbo.Receiver_Gate.RGCompid
                      WHERE dbo.Challan_Main.MSID = " + compid
                      + " AND (dbo.New_GP.DeleteRow = 0) AND (dbo.Challan_Main.DeleteRow = 0) AND (dbo.Challan_Main.DeleteRowR = 0) AND (dbo.Receiver_Gate.RGSign = 0)AND (dbo.New_GP.GP_YEAR = '"
                      + Gtrack.Extra.call.Year + "')ORDER BY RIGHT(dbo.New_GP.GPNO,4),dbo.New_GP.GPNO";


            cmdslno.DataSource = dc.selectquery(query);
            cmdslno.ValueMember = "GPID";
            cmdslno.DisplayMember = "GPNo";
            cmdslno.SelectedIndex = -1;
        }
        public void ReturnRChalln(ComboBox cmdslno, string compid)
        {

            query = @"SELECT dbo.New_GP.GPID, dbo.New_GP.GPNo FROM  dbo.New_GP INNER JOIN dbo.Return_Challan_Main ON dbo.New_GP.GPID = dbo.Return_Challan_Main.GPID INNER JOIN 
                      dbo.Return_Receiver_Gate ON dbo.New_GP.GPID = dbo.Return_Receiver_Gate.RGGPID AND dbo.Return_Challan_Main.MSID = dbo.Return_Receiver_Gate.RGCompid
                      WHERE dbo.Return_Challan_Main.MSID = " + compid
                      + " AND (dbo.New_GP.DeleteRow = 0) AND (dbo.Return_Challan_Main.DeleteRow = 0) AND (dbo.Return_Challan_Main.DeleteRowR = 0) AND (dbo.Return_Receiver_Gate.RGSign = 0)AND (dbo.New_GP.GP_YEAR = '"
                      + Gtrack.Extra.call.Year + "')ORDER BY RIGHT(dbo.New_GP.GPNO,4),dbo.New_GP.GPNO";


            cmdslno.DataSource = dc.selectquery(query);
            cmdslno.ValueMember = "GPID";
            cmdslno.DisplayMember = "GPNo";
            cmdslno.SelectedIndex = -1;
        }
        public void ReturnSChalln(ComboBox cmdslno, string compid)
        {

            query = @"SELECT dbo.New_GP.GPID, dbo.New_GP.GPNo FROM  dbo.New_GP INNER JOIN dbo.Return_Challan_Main ON dbo.New_GP.GPID = dbo.Return_Challan_Main.GPID INNER JOIN 
                      dbo.Return_Sender_Gate ON dbo.New_GP.GPID = dbo.Return_Sender_Gate.SGGPID AND dbo.Return_Challan_Main.CompID = dbo.Return_Sender_Gate.SGCompid
                      WHERE dbo.Return_Challan_Main.compID = " + compid
                      + " AND (dbo.New_GP.DeleteRow = 0) AND (dbo.Return_Challan_Main.DeleteRow = 0) AND (dbo.Return_Challan_Main.DeleteRowR = 0) AND (dbo.Return_Sender_Gate.SGSign = 0)AND (dbo.New_GP.GP_YEAR = '"
                      + Gtrack.Extra.call.Year + "')ORDER BY RIGHT(dbo.New_GP.GPNO,4),dbo.New_GP.GPNO";


            //SELECT NEW_GP.GPID, NEW_GP.GPNo FROM NEW_GP INNER JOIN Return_Challan_Main ON NEW_GP.GPID = Return_Challan_Main.GPID INNER JOIN " _
            //         & " dbo.Return_Sender_Gate ON dbo.New_GP.GPID = dbo.Return_Sender_Gate.SGGPID " _
            //& " WHERE  dbo.Return_Challan_Main.compID=" & bytCompID & " AND NEW_GP.DeleteRow = 0 And Return_Challan_Main.DeleteRow=0 And Return_Challan_Main.DeleteRowR=0 and (dbo.Return_Sender_Gate.SGSign = 0);"



            cmdslno.DataSource = dc.selectquery(query);
            cmdslno.ValueMember = "GPID";
            cmdslno.DisplayMember = "GPNo";
            cmdslno.SelectedIndex = -1;
        }

        public void MainRChalln(ComboBox cmdslno, string compid, string Deptname)
        {

            query = @"SELECT dbo.New_GP.GPID, dbo.New_GP.GPNo FROM  dbo.New_GP INNER JOIN dbo.Challan_Main ON dbo.New_GP.GPID = dbo.Challan_Main.GPID
                       INNER JOIN dbo.InfoEmp ON dbo.Challan_Main.ReceiverId = dbo.InfoEmp.EMPID
                      WHERE  (dbo.InfoEmp.Department = '" + Deptname + "') AND dbo.Challan_Main.MSID = " + compid
                      + " AND (dbo.New_GP.DeleteRow = 0) AND (dbo.Challan_Main.DeleteRow = 0) AND (dbo.Challan_Main.DeleteRowR = 0) AND (dbo.New_GP.GP_YEAR = '"
                      + Gtrack.Extra.call.Year + "')ORDER BY dbo.New_GP.GPNO";


            cmdslno.DataSource = dc.selectquery(query);
            cmdslno.ValueMember = "GPID";
            cmdslno.DisplayMember = "GPNo";
            cmdslno.SelectedIndex = -1;
        }

        public void MainOutRChalln(ComboBox cmdslno, string compid, string Deptname)
        {

            query = @"SELECT dbo.New_GP.GPID, dbo.New_GP.GPNo FROM  dbo.New_GP INNER JOIN dbo.OutCmpy_Challan_Main ON dbo.New_GP.GPID = dbo.OutCmpy_Challan_Main.GPID
                       INNER JOIN dbo.InfoEmp ON dbo.OutCmpy_Challan_Main.SenderId = dbo.InfoEmp.EMPID
                      WHERE  (dbo.InfoEmp.Department = '" + Deptname + "') AND dbo.OutCmpy_Challan_Main.compID = " + compid
                      + " AND (dbo.New_GP.DeleteRow = 0) AND (dbo.OutCmpy_Challan_Main.DeleteRow = 0) AND (dbo.OutCmpy_Challan_Main.DeleteRowR = 0) AND (dbo.New_GP.GP_YEAR = '"
                      + Gtrack.Extra.call.Year + "') AND Returnable='YES' ORDER BY dbo.New_GP.GPNO";


            cmdslno.DataSource = dc.selectquery(query);
            cmdslno.ValueMember = "GPID";
            cmdslno.DisplayMember = "GPNo";
            cmdslno.SelectedIndex = -1;
        }
        public void MainOutRChallnNHTH(ComboBox cmdslno, string compid, string Deptname)
        {

            query = @"SELECT dbo.New_GP.GPID, dbo.New_GP.GPNo FROM  dbo.New_GP INNER JOIN dbo.OutCmpy_Challan_Main ON dbo.New_GP.GPID = dbo.OutCmpy_Challan_Main.GPID
                       INNER JOIN dbo.InfoEmp ON dbo.OutCmpy_Challan_Main.SenderId = dbo.InfoEmp.EMPID
                      WHERE   dbo.OutCmpy_Challan_Main.compID = " + compid
                      + " AND (dbo.New_GP.DeleteRow = 0) AND (dbo.OutCmpy_Challan_Main.DeleteRow = 0) AND (dbo.OutCmpy_Challan_Main.DeleteRowR = 0) AND (dbo.New_GP.GP_YEAR = '"
                      + Gtrack.Extra.call.Year + "') AND Returnable='YES' ORDER BY dbo.New_GP.GPNO";


            cmdslno.DataSource = dc.selectquery(query);
            cmdslno.ValueMember = "GPID";
            cmdslno.DisplayMember = "GPNo";
            cmdslno.SelectedIndex = -1;
        }
        public void Main_Return_RChalln(ComboBox cmdslno, string compid, string Deptname)
        {

            query = @"SELECT dbo.New_GP.GPID, dbo.New_GP.GPNo FROM  dbo.New_GP INNER JOIN dbo.Return_Challan_Main ON dbo.New_GP.GPID = dbo.Return_Challan_Main.GPID
                       INNER JOIN dbo.InfoEmp ON dbo.Return_Challan_Main.ReceiverId = dbo.InfoEmp.EMPID
                      WHERE  (dbo.InfoEmp.Department = '" + Deptname + "') AND dbo.Return_Challan_Main.MSID = " + compid
                      + " AND (dbo.New_GP.DeleteRow = 0) AND (dbo.Return_Challan_Main.DeleteRow = 0) AND (dbo.Return_Challan_Main.DeleteRowR = 0) AND (dbo.New_GP.GP_YEAR = '"
                      + Gtrack.Extra.call.Year + "')ORDER BY dbo.New_GP.GPNO";


            cmdslno.DataSource = dc.selectquery(query);
            cmdslno.ValueMember = "GPID";
            cmdslno.DisplayMember = "GPNo";
            cmdslno.SelectedIndex = -1;
        }
        public string findempID(string txtEmpcode, string TxtComid)
        {

            query = "SELECT empID FROM infoemp WHERE CompID='" + TxtComid + "' and Empcode='" + txtEmpcode + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                Empid = dt.Rows[0]["empID"].ToString();

            }
            return Empid;
        }

        public string findOutempID(string txtEmpcode, string TxtComid)
        {

            query = "SELECT empID FROM OutCmpy_InfoEmp WHERE CompID='" + TxtComid + "' and Empcode='" + txtEmpcode + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                Empid = dt.Rows[0]["empID"].ToString();

            }
            return Empid;
        }
        public string findauthid(string authid)
        {

            query = "SELECT Name FROM authinfo WHERE authID='" + authid + "'";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                AuthName = dt.Rows[0]["Name"].ToString();

            }
            return AuthName;
        }


        public void findUser_challan(ComboBox cboSlno, string COMPID, int USERID)
        {

            query = @"SELECT  dbo.New_GP.GPID, dbo.New_GP.GPNo, dbo.Sender_Gate.SGSign FROM   dbo.New_GP INNER JOIN 
                     dbo.Challan_Main ON dbo.New_GP.GPID = dbo.Challan_Main.GPID INNER JOIN dbo.Sender_Gate ON 
                     dbo.New_GP.GPID = dbo.Sender_Gate.SGGPID AND dbo.New_GP.CompID = dbo.Sender_Gate.SGCompid
                     WHERE  Challan_Main.compID=" + COMPID + " AND NEW_GP.userid='" + USERID
                     + "' AND NEW_GP.DeleteRow = 0 AND Challan_Main.DeleteRow=0 AND (Sender_Gate.SGSign = 0) AND (dbo.New_GP.GP_YEAR = '"
                     + Gtrack.Extra.call.Year + "')  ORDER BY RIGHT(dbo.New_GP.GPNO,4),dbo.New_GP.GPNO";


            cboSlno.DataSource = dc.selectquery(query);
            cboSlno.ValueMember = "GPID";
            cboSlno.DisplayMember = "GPNo";
            cboSlno.SelectedIndex = -1;

        }

        public void findUser_Out_challan(ComboBox cboSlno, string COMPID, int USERID)
        {

            query = @"SELECT  dbo.New_GP.GPID, dbo.New_GP.GPNo, dbo.OutCmpy_Sender_Gate.SGSign FROM   dbo.New_GP INNER JOIN 
                     dbo.OutCmpy_Challan_Main ON dbo.New_GP.GPID = dbo.OutCmpy_Challan_Main.GPID INNER JOIN dbo.OutCmpy_Sender_Gate ON 
                     dbo.New_GP.GPID = dbo.OutCmpy_Sender_Gate.SGGPID AND dbo.New_GP.CompID = dbo.OutCmpy_Sender_Gate.SGCompid
                     WHERE  OutCmpy_Challan_Main.compID=" + COMPID + " AND NEW_GP.userid='" + USERID
                     + "' AND NEW_GP.DeleteRow = 0 AND OutCmpy_Challan_Main.DeleteRow=0 AND (OutCmpy_Sender_Gate.SGSign = 0) AND (dbo.New_GP.GP_YEAR = '"
                     + Gtrack.Extra.call.Year + "')  ORDER BY RIGHT(dbo.New_GP.GPNO,4),dbo.New_GP.GPNO";

            cboSlno.DataSource = dc.selectquery(query);
            cboSlno.ValueMember = "GPID";
            cboSlno.DisplayMember = "GPNo";
            cboSlno.SelectedIndex = -1;

        }

        //        public void MainReturnChalln2(ComboBox cboSlno, string Date, string COMPID, string Deptname)
        //        {

        //            query = @"SELECT dbo.New_GP.GPID, dbo.New_GP.GPNo FROM dbo.New_GP INNER JOIN  dbo.Challan_Main ON dbo.New_GP.GPID = dbo.Challan_Main.GPID 
        //                     INNER JOIN dbo.InfoEmp ON dbo.Challan_Main.ReceiverId = dbo.InfoEmp.EMPID    WHERE dbo.Challan_Main.MSID=" + com.CompanyInfo.Rows[0]["CompID"].ToString()
        //                     + "  AND(dbo.InfoEmp.Department = '" + Deptname + "')  AND (dbo.New_GP.DeleteRow = 0) AND (dbo.Challan_Main.DeleteRow = 0) AND (dbo.Challan_Main.returnable = 'YES' AND dbo.Challan_Main.returndate<>'1 - Jan - 1900') and dbo.New_GP.GPID not in(select  dbo.Return_Challan_Main.GPID  from dbo.Return_Challan_Main) AND (dbo.New_GP.GP_YEAR = '"
        //                     + Gtrack.Extra.call.Year + "') and (dbo.Challan_Main.compid = " + COMPID + " ) ORDER BY RIGHT(dbo.New_GP.GPNO,4),dbo.New_GP.GPNO";


        //            cboSlno.DataSource = dc.selectquery(query);
        //            cboSlno.ValueMember = "GPID";
        //            cboSlno.DisplayMember = "GPNo";
        //            cboSlno.SelectedIndex = -1;

        //        }
        public void MainReturnChalln2(ComboBox cboSlno, string Date, string COMPID, string Deptname)
        {

            query = @"SELECT dbo.New_GP.GPID, dbo.New_GP.GPNo FROM dbo.New_GP INNER JOIN  dbo.Challan_Main ON dbo.New_GP.GPID = dbo.Challan_Main.GPID  INNER JOIN dbo.InfoEmp ON dbo.Challan_Main.ReceiverId = dbo.InfoEmp.EMPID
                        WHERE  (dbo.InfoEmp.Department = '" + Deptname + "') AND dbo.Challan_Main.MSID=" + com.CompanyInfo.Rows[0]["CompID"].ToString()
                     + "   AND (dbo.New_GP.DeleteRow = 0) AND (dbo.Challan_Main.DeleteRow = 0) AND (dbo.Challan_Main.returnable = 'YES' AND dbo.Challan_Main.returndate<>'1 - Jan - 1900') and dbo.New_GP.GPID not in(select  dbo.Return_Challan_Main.GPID  from dbo.Return_Challan_Main) AND (dbo.New_GP.GP_YEAR = '"
                     + Gtrack.Extra.call.Year + "') and (dbo.Challan_Main.compid = " + COMPID + " ) ORDER BY RIGHT(dbo.New_GP.GPNO,4),dbo.New_GP.GPNO";


            cboSlno.DataSource = dc.selectquery(query);
            cboSlno.ValueMember = "GPID";
            cboSlno.DisplayMember = "GPNo";
            cboSlno.SelectedIndex = -1;


            //            query = @"SELECT dbo.New_GP.GPID, dbo.New_GP.GPNo FROM  dbo.New_GP INNER JOIN dbo.Return_Challan_Main ON dbo.New_GP.GPID = dbo.Return_Challan_Main.GPID
            //                       INNER JOIN dbo.InfoEmp ON dbo.Return_Challan_Main.ReceiverId = dbo.InfoEmp.EMPID
            //                      WHERE  (dbo.InfoEmp.Department = '" + Deptname + "') AND dbo.Return_Challan_Main.MSID = " + compid
            //                      + " AND (dbo.New_GP.DeleteRow = 0) AND (dbo.Return_Challan_Main.DeleteRow = 0) AND (dbo.Return_Challan_Main.DeleteRowR = 0) AND (dbo.New_GP.GP_YEAR = '"
            //                      + Gtrack.Extra.call.Year + "')ORDER BY dbo.New_GP.GPNO";


        }

        public void againMainReturnChalln(ComboBox cboSlno, string Date, string COMPID, string Deptname)
        {

            query = @"SELECT dbo.New_GP.GPID, dbo.New_GP.GPNo FROM dbo.New_GP INNER JOIN  dbo.Challan_Main ON dbo.New_GP.GPID = dbo.Challan_Main.GPID   INNER JOIN dbo.InfoEmp ON dbo.Challan_Main.ReceiverId = dbo.InfoEmp.EMPID
                     WHERE (dbo.InfoEmp.Department = '" + Deptname + "') AND dbo.Challan_Main.MSID=" + com.CompanyInfo.Rows[0]["CompID"].ToString() + " AND (dbo.New_GP.DeleteRow = 0) AND (dbo.Challan_Main.DeleteRow = 0) AND (dbo.Challan_Main.returnable = 'YES') AND (dbo.New_GP.GP_YEAR = '"
                     + Gtrack.Extra.call.Year + "')and dbo.New_GP.GPID  in(select  dbo.Return_Challan_Main.GPID  from dbo.Return_Challan_Main) and (dbo.Challan_Main.compid = " + COMPID + " ) ORDER BY RIGHT(dbo.New_GP.GPNO,4),dbo.New_GP.GPNO";


            //            query = @"SELECT dbo.New_GP.GPID, dbo.New_GP.GPNo FROM dbo.New_GP INNER JOIN  dbo.Challan_Main ON dbo.New_GP.GPID = dbo.Challan_Main.GPID   
            //                     WHERE (dbo.InfoEmp.Department = '" + Deptname + "') AND dbo.Challan_Main.MSID=" + com.CompanyInfo.Rows[0]["CompID"].ToString() + " AND (dbo.New_GP.DeleteRow = 0) AND (dbo.Challan_Main.DeleteRow = 0) AND (dbo.Challan_Main.returnable = 'YES') AND (dbo.New_GP.GP_YEAR = '"
            //                     + Gtrack.Extra.call.Year + "')and dbo.New_GP.GPID  in(select  dbo.Return_Challan_Main.GPID  from dbo.Return_Challan_Main) and (dbo.Challan_Main.compid = " + COMPID + " ) ORDER BY RIGHT(dbo.New_GP.GPNO,4),dbo.New_GP.GPNO";


            cboSlno.DataSource = dc.selectquery(query);
            cboSlno.ValueMember = "GPID";
            cboSlno.DisplayMember = "GPNo";
            cboSlno.SelectedIndex = -1;

        }

        public string FindComShortNmae(string compid)
        {

            query = "SELECT COMSHORTNAME FROM COMPANY_INFORMATION WHERE COMPID='" + compid + "' ";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                ComShortNmae = dt.Rows[0]["COMSHORTNAME"].ToString();

            }
            return ComShortNmae;

        }


        public void addname(ComboBox cmbname, string cmbcompany)
        {

            query = @"SELECT DISTINCT SDRNAME FROM VIEWChallanSdr where SdrCompName= '" + cmbcompany + "'";


            cmbname.DataSource = dc.selectquery(query);
            cmbname.ValueMember = "SDRNAME";
            cmbname.DisplayMember = "SDRNAME";
            cmbname.SelectedIndex = -1;

        }


        public string findPFID(string pfid)
        {

            query = "SELECT PFID FROM New_PFNo WHERE PFNo='" + pfid + "' and SIGN=1";
            dt = dc.selectquery(query);
            if (dt.Rows.Count > 0)
            {
                FindPfid = dt.Rows[0]["PFID"].ToString();

            }
            return FindPfid;
        }
        public string findGPNO(int intGPNO)
        {
            if ((intGPNO > 0) && (intGPNO < 10))
            {
                StrChallan = "0000" + intGPNO;
            }
            else if ((intGPNO > 9) && (intGPNO < 100))
            {
                StrChallan = "000" + intGPNO;

            }
            else if ((intGPNO > 99) && (intGPNO < 1000))
            {
                StrChallan = "00" + intGPNO;

            }
            else if ((intGPNO > 999) && (intGPNO < 10000))
            {
                StrChallan = "0" + intGPNO;

            }
            else if ((intGPNO > 9999) && (intGPNO < 100000))
            {
                StrChallan = intGPNO.ToString();

            }
            return StrChallan;
        }

        public string findPalEP(int IntPal)
        {

            if ((IntPal > 0) && (IntPal < 10))
            {
                StrPal = "00000" + IntPal;
            }
            else if ((IntPal > 9) && (IntPal < 100))
            {
                StrPal = "0000" + IntPal;

            }
            else if ((IntPal > 99) && (IntPal < 1000))
            {
                StrPal = "000" + IntPal;

            }
            else if ((IntPal > 999) && (IntPal < 10000))
            {
                StrPal = "00" + IntPal;

            }
            else if ((IntPal > 9999) && (IntPal < 100000))
            {
                StrPal = "0" + IntPal;

            }
            else if ((IntPal > 99999) && (IntPal < 1000000))
            {
                StrPal = IntPal.ToString();

            }
            return StrPal;
        }



        public void txtDate(object sender, EventArgs e)
        {
            DateTime newdate;
            var myTxt = (TextBox)sender;
            if (myTxt.Text.Length != 0)
            {
                string date = myTxt.Text;

                if (DateTime.TryParse(date, out newdate) && date.Length == 11)
                {
                    String.Format("dd-MMM-yyyy", newdate);
                    return;
                }



                if (myTxt.Text.Length < 6 || myTxt.Text.Length > 6)
                {
                    MessageBox.Show("Invalid Date.Please Enter 6 digit");
                    myTxt.Focus();
                    myTxt.Text = "";
                    return;
                }
                if (date.Length == 6)
                {

                    string[] str = new string[3];
                    string strDate = "";

                    str[0] = date.Substring(0, 2);
                    str[1] = date.Substring(2, 2);
                    str[2] = "20" + date.Substring(4, 2);  //work from 2000


                    strDate = str[0] + "-" + str[1] + "-" + str[2];
                    
                    if (DateTime.TryParse(strDate, new CultureInfo("en-CA"), DateTimeStyles.None, out newdate))
                    {
                        myTxt.Text = newdate.ToString("dd-MMM-yyyy");

                    }
                    else
                    {
                        MessageBox.Show("You enter an invalid date.Please enter date as \"DDMMYY\"");
                        myTxt.Text = "";
                        myTxt.Focus();
                    }
                }
            }
        }
        public void txtTime(object sender, EventArgs e)
        {
            var myTime = (TextBox)sender;
            string time = myTime.Text;
            try
            {

                if (myTime.Text.Length != 0)
                {
                    if (myTime.Text.Length < 4 || myTime.Text.Length > 4)
                    {
                        MessageBox.Show("Invalid Time.Please 4 digit");
                        myTime.Focus();
                        myTime.Text = "";
                        return;
                    }
                    DateTime dt = DateTime.ParseExact(myTime.Text, "HHmm", CultureInfo.InvariantCulture);
                    myTime.Text = dt.ToString("HH:mm");

                }
            }
            catch
            {
                MessageBox.Show("Please Type Valid Time");
                myTime.Text = "";
                myTime.Focus();
            }
        }





    }
}
