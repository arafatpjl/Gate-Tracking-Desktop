using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Gtrack.form
{
    public partial class frmmenu : Form
    {
        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        MenuStrip menu = new MenuStrip();
        ToolStripMenuItem item = new ToolStripMenuItem();
        DataTable dtMain = null;
        public frmmenu()
        {
            InitializeComponent();
        }

        //public frmmenu(string ss_)
        //{
        //    InitializeComponent();
        //    ss = ss_;
        //}
        private void label2_Click(object sender, EventArgs e)
        {
            
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void exitToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void frmmenu_Load(object sender, EventArgs e)
        {
            Companyname.Text = com.CompanyInfo.Rows[0]["CompName"].ToString();
            lblcompaddress.Text = com.CompanyInfo.Rows[0]["CompAdd"].ToString();
            lbluser.Text = com.UserInfo.Rows[0]["UserName"].ToString();

            ////Menu Disiable

            //MNUHouseKeeping.Visible = true;
            //mnudataentry.Visible = true;
            //mnuReports.Visible = true;
            //mnuAdmin.Visible = true;
            //exitToolStripMenuItem.Visible = true;


            //// Sub Menu Disiable

            //newIteamNoToolStripMenuItem.Visible = true;
            //newIteamnameToolStripMenuItem.Visible = true;
            //newPFnoToolStripMenuItem.Visible = true;
            //newBuyerNameToolStripMenuItem.Visible = true;
            //merchaindiserToolStripMenuItem.Visible = true;
            //newEmpSearchToolStripMenuItem.Visible = true;
            ////employeeInformationToolStripMenuItem.Visible = true;
            //newMailIdToolStripMenuItem.Visible = true;
            //driverInformationToolStripMenuItem.Visible = true;
            //vehicleInformationToolStripMenuItem.Visible = true;
            //newPurposeToolStripMenuItem.Visible = true;
            //bookRangeInformationToolStripMenuItem.Visible = true;
            //newReceiverNameToolStripMenuItem.Visible = true;
            //bEPZAReceiverCompanyToolStripMenuItem.Visible = true;
            //RegularchallanToolStripMenuItem.Visible = true;

            //ReturnChallanToolStripMenuItem.Visible = true;
            //OutCompanuChallanToolStripMenuItem.Visible = true;
            //BepzaChallanToolStripMenuItem1.Visible = true;
            //challanSenderToolStripMenuItem.Visible = true;
            //checkOutChallanSenderGateToolStripMenuItem.Visible = true;
            //checkInChallanReceiverGateToolStripMenuItem.Visible = true;
            //challanReceiverToolStripMenuItem.Visible = true;
            //returnChallanSenderToolStripMenuItem.Visible = true;
            //returnCheckOutChallanSenderGateToolStripMenuItem.Visible = true;
            //returnCheckInChallanReceiverGateToolStripMenuItem.Visible = true;
            //newPurposeToolStripMenuItem.Visible = true;
            //bookRangeInformationToolStripMenuItem.Visible = true;
            //returnChallanReceiverToolStripMenuItem.Visible = true;
            //challanSenderToolStripMenuItem1.Visible = true;
            //checkOutChallanSenderGateToolStripMenuItem1.Visible = true;

            //challanReceiverToolStripMenuItem2.Visible = true;
            //challanSenderToolStripMenuItem2.Visible = true;
            //BepzaChallanToolStripMenuItem1.Visible = true;
            //challanSenderToolStripMenuItem.Visible = true;
            //GateentryToolStripMenuItem.Visible = true;
            //AuditToolStripMenuItem.Visible = true;
            //BuyerWiseChallanToolStripMenuItem.Visible = true;
            //ChallanDetailReportToolStripMenuItem.Visible = true;
            //ChallanDetailReportgateToolStripMenuItem.Visible = true;
            //companyWiseChallanDetailsReportToolStripMenuItem.Visible = true;
            //deptartmentWiseChallanDetailsReportToolStripMenuItem.Visible = true;
            //outCompanyChallanDetailsReportToolStripMenuItem.Visible = true;
            //outCompanyChallanDetailsReportGateToolStripMenuItem.Visible = true;
            //BuyerWiseChallanToolStripMenuItem.Visible = true;
            //returnChallanDetailsReportGateToolStripMenuItem.Visible = true;


            //challanUpdateToolStripMenuItem.Visible = true;
            //gatePassToolStripMenuItem.Visible = true;
            //returnableSummaryToolStripMenuItem.Visible = true;
            //pFInformationToolStripMenuItem.Visible = true;
            ////detailsToolStripMenuItem.Visible = true;
            //shortSummaryToolStripMenuItem.Visible = true;
            //allUserChallanInfoToolStripMenuItem.Visible = true;
            //userWiseSendChallanToolStripMenuItem.Visible = true;
            //userWiseReceiveChallanToolStripMenuItem.Visible = true;
            //returnSendChallanToolStripMenuItem.Visible = true;
            //returnReceiveChallanToolStripMenuItem.Visible = true;
            //regularAndReturnChallanDetailsToolStripMenuItem.Visible = true;
            //allReturnChallanInfoToolStripMenuItem.Visible = true;
            //allOutCompanySendChallanToolStripMenuItem.Visible = true;
            //userWiseOutCompanySendChallanToolStripMenuItem.Visible = true;
            //challanNoToolStripMenuItem.Visible = true;
            //userControlToolStripMenuItem.Visible = true;
            //exitToolStripMenuItem1.Visible = true;


            //Menu Active

            DataTable dtuser = com.UserInfo;
            try
            {
                string userQuery = @"SELECT *
                              FROM [tblMenuWin] where [Id] in (" + dtuser.Rows[0]["Menu_id"] + ") and YsnActive='1' order by id";

                //DataTable dtMain = dc.selectquery(userQuery);


                DataRow[] drFilter;

                dtMain = dc.selectquery(userQuery);

                //e_Efficiency.BLL.ComClass.MenuInfo = dtMain;

                DataTable dtMainMenu = new DataTable();

                dtMainMenu = dtMain.Clone();
                drFilter = dtMain.Select(@"[Menu Id]='0'");

                foreach ( DataRow dr in drFilter)
                {

                    dtMainMenu.ImportRow(dr);

                }

                for (int nMain = 0; nMain < dtMainMenu.Rows.Count; nMain++)
                {

                    ToolStripMenuItem tsmMain = new ToolStripMenuItem(dtMainMenu.Rows[nMain]["Menu_Name"].ToString());

                    tsmMain.DisplayStyle = ToolStripItemDisplayStyle.Text;

                    menu.Items.Add(tsmMain);

                    AddSubMenu(dtMainMenu.Rows[nMain]["Id"].ToString(), tsmMain);



                }

                menu.BackColor = Color.White;

                float currentSize;
                currentSize = menu.Font.Size;
                currentSize = 14;
                //menu.Font = new Font(menu.Font.Name, currentSize,
                //menu.Font.Style, menu.Font.Unit);
                menu.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
           




                //menu.Font.Size = ;

                this.Controls.Add(menu);

                
            }
            catch
            {
            }

        }
        private void AddSubMenu(string sId, ToolStripMenuItem main)
        {

            // Filter a Sub Menu Fields from a Main Table

            DataRow[] drFilter;


            DataTable dtChild = new DataTable();

            dtChild = dtMain.Clone();

            drFilter = dtMain.Select(@"[Menu Id]='" + sId + "'");

            foreach ( DataRow dr in drFilter)
            {

                dtChild.ImportRow(dr);

            }

            //Add Sub Menu into related Main Menu

            for (int nSub = 0; nSub < dtChild.Rows.Count; nSub++)
            {

                ToolStripMenuItem tsmSub = new ToolStripMenuItem(dtChild.Rows[nSub]["Menu_Name"].ToString());

                tsmSub.Tag = dtChild.Rows[nSub]["Form_Name"].ToString();

                tsmSub.Click += new EventHandler(MenuClick);

                tsmSub.DisplayStyle = ToolStripItemDisplayStyle.Text;

                main.DropDownItems.Add(tsmSub);

                AddSubMenu(dtChild.Rows[nSub]["Id"].ToString(), tsmSub);

            }

        }

        private void MenuClick(object sender, EventArgs e)
        {
            try
            {
                string sFormName = "Gtrack.form." + ((ToolStripMenuItem)sender).Tag.ToString();



                System.Reflection.Assembly asm = System.Reflection.Assembly.GetExecutingAssembly();



                if (((ToolStripMenuItem)sender).Tag.ToString() == "Exit")
                {
                    Application.Exit();
                    //this.Hide();
                }


                if (((ToolStripMenuItem)sender).Tag.ToString() == "Logout")
                {
                    //  Application.Exit();
                    //this.Hide();

                    this.Dispose();
                    Gtrack.frmsplash shw1 = new frmsplash();
                    shw1.ShowDialog();
                }



                Form frm = (Form)asm.CreateInstance(sFormName);


                // e_Efficiency.FormDesignS.frmAssetClass.FormID = "sdfasdf";
                // frm.Controls["FormID"].Text = " user_id";

                //  FormID
                frmmenu shw = new frmmenu();


                //frm.Controls["FormID"].v
                //((e_Efficiency.FormDesignS.frmAssetClass)(frm)).FormID = " user_id";
                // frm.Parent = shw;
                frm.MdiParent = this;
                frm.Show();




            }

            catch
            {

            }

        }


        //Sub Menu Active

        private void InitSubMenuItem(ToolStripItem item)
        {
            string mname = item.Name;

            ToolStripMenuItem pItem = (ToolStripMenuItem)item;
            DataTable dtuser =com.UserInfo;

            string sql = "select * from tblMenuWin where FrmForm_Name = '" + mname + "' and [Id] in (" + dtuser.Rows[0]["Menu_id"] + ") and YsnActive='1' and FrmMenu_Name is not null   ";

            DataTable dt = dc.selectquery(sql);

            if (dt.Rows.Count != 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    ToolStripMenuItem subItem = new ToolStripMenuItem();

                    subItem.Name = dr["FrmMenu_Name"].ToString();
                    try
                    {
                        pItem.DropDownItems[subItem.Name].Visible = true;
                        

                    }
                    catch 
                    {
                   
                    }
                }
            }

        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void newVolumeNoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmIteamGroup shw = new form.frmIteamGroup ();
            shw.ShowDialog();
        }

        private void newMaintainerToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Gtrack.form.frmNewIteam shw = new form.frmNewIteam();
            shw.ShowDialog();  

        }

       

        private void newFileTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Gtrack.form.frmNewpfnoauto shw = new form.frmNewpfnoauto();
            shw.ShowDialog();
        }

        private void newBuyerNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmBuyer shw = new form.frmBuyer();
            shw.ShowDialog();

        }

        private void fileSearchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmmarchandiser shw = new form.frmmarchandiser();
            shw.ShowDialog();

        }

        private void newPositionToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Gtrack.form.frmEmpSearching shw = new form.frmEmpSearching();
            shw.ShowDialog();
        }

        private void newFileEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Gtrack.form.frmfileEntry shw = new form.frmfileEntry();
           // shw.ShowDialog();
        }

        private void frmmenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void newFileTransactionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Gtrack.form.frmtransaction shw = new form.frmtransaction();
           // shw.ShowDialog();
        }

        private void fileReturnTransactionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Gtrack.form.frmTransactionReturn shw = new form.frmTransactionReturn();
           // shw.ShowDialog();
        }

        private void searchingToolStripMenuItem_Click(object sender, EventArgs e)
        { 
            //Gtrack.form.frmrptWholeSearching shw = new form.frmrptWholeSearching();
            //shw.ShowDialog();
            
        }

        private void recordDeatilsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            
        }

        private void transactionToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Gtrack.form.frmRptReturnChallanAuditing shw = new form.frmRptReturnChallanAuditing();
            shw.ShowDialog();
            
        }

        private void userControlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frm_user_information shw = new form.frm_user_information();
            shw.ShowDialog();

        }

        private void fileInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmRptChallanAuditing shw = new form.frmRptChallanAuditing();
            shw.ShowDialog();
        }

       

        private void extraFileInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmRptGateChallanAuditing shw = new form.frmRptGateChallanAuditing();
            shw.ShowDialog();

        }
        private void lbllog_Click(object sender, EventArgs e)
        {
            this.Dispose();
            Gtrack.frmsplash shw = new frmsplash();
            shw.ShowDialog();
            //new frmlogin().Show();
        }

       

        private void driverInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmDriver shw = new form.frmDriver();
            shw.ShowDialog();

        }

        private void vehicleInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmVehicel shw = new form.frmVehicel();
            shw.ShowDialog();

        }

        private void newPurposeToolStripMenuItem_Click(object sender, EventArgs e)
        {
             Gtrack.form.frmPurpuse shw = new form.frmPurpuse();
            shw.ShowDialog();
            
        }

        private void challanSenderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmChallanSender shw = new form.frmChallanSender();
            shw.ShowDialog();

        }

        private void bookRangeInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmBookRange shw = new form.frmBookRange();
            shw.ShowDialog();

        }

        private void checkOutChallanSenderGateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmChallan_Sender_Gate shw = new form.frmChallan_Sender_Gate();
            shw.ShowDialog();

        }

        private void challanReceiverToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmChallanReceiver shw = new form.frmChallanReceiver();
            shw.ShowDialog();

        }

        private void checkInChallanReceiverGateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmChallan_Receiver_Gate shw = new form.frmChallan_Receiver_Gate();
            shw.ShowDialog();

        }

        private void returnChallanSenderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmReturnChallanSender shw = new form.frmReturnChallanSender();
            shw.ShowDialog();

        }

        private void returnCheckOutChallanSenderGateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmReturn_Challan_Sender_Gate shw = new form.frmReturn_Challan_Sender_Gate();
            shw.ShowDialog();

        }

        private void returnCheckInChallanReceiverGateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmReturn_Challan_Receiver_Gate shw = new form.frmReturn_Challan_Receiver_Gate();
            shw.ShowDialog();
        }

        private void returnChallanReceiverToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            Gtrack.form.frmReturnChallanReceiver shw = new form.frmReturnChallanReceiver();
            shw.ShowDialog();
        }

        private void challanSenderToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //frmOutCompanyChallanSender
            Gtrack.form.frmOutCompanyChallanSender shw = new form.frmOutCompanyChallanSender();
            shw.ShowDialog();
        }

        private void checkOutChallanSenderGateToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //frmOut frmOutCompanyChallan_Sender_Gate.cs
            Gtrack.form.frmOutCompanyChallan_Sender_Gate shw = new form.frmOutCompanyChallan_Sender_Gate();
            shw.ShowDialog();
        }

        private void newReceiverNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmOutCompany.cs
             Gtrack.form.frmOutCompany shw = new form.frmOutCompany();
             shw.ShowDialog();
        }

        private void newMailIdToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmNewMail.cs
              Gtrack.form.frmNewMail shw = new form.frmNewMail();
              shw.ShowDialog();
        }

        private void companyWiseChallanDetailsReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
             Gtrack.form.frmRptallcompanychallan shw = new form.frmRptallcompanychallan();
              shw.ShowDialog();
        }

        private void deptartmentWiseChallanDetailsReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmRptDeptChallanAuditing shw = new form.frmRptDeptChallanAuditing();
            shw.ShowDialog();
        }

        private void outCompanyChallanDetailsReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            Gtrack.form.frmRptOutCmpyChallanAuditing shw = new form.frmRptOutCmpyChallanAuditing();
            shw.ShowDialog();
        }

        private void outCompanyChallanDetailsReportGateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmRptOutGateCmpyChallanAuditing shw = new form.frmRptOutGateCmpyChallanAuditing();
            shw.ShowDialog();
        }

        private void returnChallanDetailsReportToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Gtrack.form.frmRptbuyerwiseChallan shw = new form.frmRptbuyerwiseChallan();
            shw.ShowDialog();
        }

        private void returnChallanDetailsReportGateToolStripMenuItem_Click(object sender, EventArgs e)
        {
       
            Gtrack.form.frmRptGateReturnChallanAuditing shw = new form.frmRptGateReturnChallanAuditing();
            shw.ShowDialog();
        }

        private void challanUpdateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmcnfupdate shw = new form.frmcnfupdate();
            shw.ShowDialog();
        }

        private void gatePassToolStripMenuItem_Click(object sender, EventArgs e)
        {
           Gtrack.form.frmrptGatePassInfo shw = new form.frmrptGatePassInfo();
            shw.ShowDialog();
        }

        private void returnableSummaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmReturnreport shw = new form.frmReturnreport();
            shw.ShowDialog();
        }

        private void pFInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmrpPFInfo shw = new form.frmrpPFInfo();
            shw.ShowDialog();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Gtrack.form.frmdetails shw = new form.frmdetails();
            //shw.ShowDialog();
        }

        private void shortSummaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmrptShortExInfo shw = new form.frmrptShortExInfo();
            shw.ShowDialog();
        }

        private void allUserChallanInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmrptuserInfo shw = new form.frmrptuserInfo();
            shw.ShowDialog();
        }

        private void userWiseSendChallanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmrptuserwiseInfo shw = new form.frmrptuserwiseInfo();
            shw.ShowDialog();

        }

        private void userWiseReceiveChallanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmrptuserwisereceiver shw = new form.frmrptuserwisereceiver();
            shw.ShowDialog();

        }

        private void returnSendChallanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmrptuserwisereturnsend shw = new form.frmrptuserwisereturnsend();
            shw.ShowDialog();

        }

        private void returnReceiveChallanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmrptuserwisereturnReceive shw = new form.frmrptuserwisereturnReceive();
            shw.ShowDialog();

        }

        private void regularAndReturnChallanDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmRptAllChallanDetails shw = new form.frmRptAllChallanDetails();
            shw.ShowDialog();
        }

        private void allReturnChallanInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmReturnableChallanQtyreport shw = new form.frmReturnableChallanQtyreport();
            shw.ShowDialog();

        }

        private void allOutCompanySendChallanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmrptOutCMPYSendChallan shw = new form.frmrptOutCMPYSendChallan();
            shw.ShowDialog();

        }

        private void userWiseOutCompanySendChallanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmrptOutCMPYuserwiseSendChallan shw = new form.frmrptOutCMPYuserwiseSendChallan();
            shw.ShowDialog();

        }

        private void Return_challan_details_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmRptReturnChallanAuditing shw = new form.frmRptReturnChallanAuditing();
            shw.ShowDialog();
        }

        private void returnChallanDetailsReportGateToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Gtrack.form.frmRptGateReturnChallanAuditing shw = new form.frmRptGateReturnChallanAuditing();
            shw.ShowDialog();
        }

        private void outCompanyChallanDetailsReportToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Gtrack.form.frmRptOutCmpyChallanAuditing shw = new form.frmRptOutCmpyChallanAuditing();
            shw.ShowDialog();
        }

        private void outCompanyChallanDetailsReportGateToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

            Gtrack.form.frmRptOutGateCmpyChallanAuditing shw = new form.frmRptOutGateCmpyChallanAuditing();
            shw.ShowDialog();
        }

        private void BuyerWiseChallanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmRptbuyerwiseChallan shw = new form.frmRptbuyerwiseChallan();
            shw.ShowDialog();
        }

        private void challanNoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //label1.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString("hh:mm:ss tt");
            //time.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }
        
        


      
    }
}
