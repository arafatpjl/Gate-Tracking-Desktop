using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
//using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Management;
using System.IO;
using System.Runtime.InteropServices;

namespace Gtrack
{
    public partial class frmsplash : Form
    {

        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Double   Version;

        public frmsplash()
        {
            InitializeComponent();
        }

      

        private void frmsplash_Load(object sender, EventArgs e)
        {
            //IBLPETP.Enabled = false;

            
            
            txtyear.Text="" + DateTime.Now.ToString("yyyy") + "";
            try
            {
                string com_name = "";

                ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher("root\\cimv2",
                        "select * from Win32_ComputerSystem");

                foreach (ManagementObject queryobject in searcher.Get())
                {
                    com_name = queryobject["name"].ToString();
                }


                string drives = @"C:\";
                string VolumeSerialID = com.GetVolumeInformation(drives, sender, e);
                string Enc_VolumeSerialID = com.EncryptIt(VolumeSerialID, 11);


                //PC name Chek Korer Jnno

                //string CompCheck = @"SELECT [ComName] FROM [Sys_Configure_Status] WHERE ComName='" + com_name + "' ";

                //DataTable compck = dc.selectquery(CompCheck);

                //if (compck.Rows.Count > 0)
                //{
                //    string ComUpdate = "UPDATE Sys_Configure_Status SET ComVolumn='" + Enc_VolumeSerialID + "'  WHERE ComName='" + com_name + "' ";
                //    dc.nonselcetquery(ComUpdate);
                //}
                //else
                //{
                //    MessageBox.Show("Computer Permission not Available");
                //    Application.Exit(); 
                //}

                //Pc Connection Check Korer Jnno


                string SelectConfig = @"SELECT [IDNo]
                                              ,[ComName]
                                              ,[CompId]
                                             
           
                                   FROM [Sys_Configure_Status] WHERE ComName='" + com_name + "' ";


                DataTable dtconfig = dc.selectquery(SelectConfig);

                if (dtconfig.Rows.Count > 0)
                {
                    com.SysConfigInfo = dtconfig;

                }

                else
                {
                    MessageBox.Show("Computer Permission not Available");
                    Application.Exit(); 

                }

              

                string versncheck = @"select versionNo from version";

                DataTable dtVRS = dc.selectquery(versncheck);
                Version = Double.Parse(dtVRS.Rows[0]["versionNo"].ToString());

                if (Version != 2.9)
                {
                    MessageBox.Show("Please Update Your Software");
                    Application.Exit();
                    return;

                }


                //Company Permission Check Korer jnno

                string SelectComp = @"SELECT * FROM [Company_Information] WHERE CompID in (" + dtconfig.Rows[0]["CompId"] + ")";


                DataTable dtCompInfo = dc.selectquery(SelectComp);


                if (dtCompInfo != null)
                {
                    com.CompanyInfo = dtCompInfo;
                }

                else
                {

                    MessageBox.Show("Your have No company permission. Plese Contact Software Vendor..");
                    Application.Exit();
                }


               

                for (int i = 0; i < dtCompInfo.Rows.Count; i++)
                {

                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "1")
                    {
                        IBLPJL.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "7")
                    {
                        IBLUJL.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "5")
                    {
                        IBLJ2L.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "3")
                    {
                        IBLPAL.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "13")
                    {
                        IBLNHTF.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "15")
                    {
                        IBLNHTH.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "22")
                    {
                        IBLPCL.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "20")
                    {
                        IBLHUL.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "4")
                    {
                        IBLNZN.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "8")
                    {
                        IBLUJL1.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "10")
                    {
                        IBLPJLEX.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "9")
                    {
                        IBLPSA.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "11")
                    {
                        IBLPETP.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "12")
                    {
                        IBLJ2L2.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "23")
                    {
                        IBLCRP.Enabled = true;
                    }
                    if (dtCompInfo.Rows[i]["CompID"].ToString() == "24")
                    {
                        IBLJ2L3.Enabled = true;
                    }
                    //if (dtCompInfo.Rows[i]["CompID"].ToString() == "24")
                    //{
                    //    IBLJ2L3.Enabled = true;
                    //}
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
        }
        
        

        private void btnclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        





        private void IBLUJL_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();

                Gtrack.Extra.call.Year = (txtyear.Text);

                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "7");
                

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }


            
        }

        private void IBLPJL_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "1");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }

        }

       

        private void IBLJ2L_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {

                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "5");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }

        }

        private void IBLPAL_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "3");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }

        }

   

        private void IBLPJLEX_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "10");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }
        }

        private void IBLNHTF_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "13");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }
        }

        private void IBLNHTH_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "15");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }
        }

        private void IBLPCL_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "22");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }
        }

        private void IBLNZN_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "4");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }
        }

        private void IBLHUL_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "20");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }
        }

        private void IBLPSA_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "9");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }
        }

        private void IBLPETP_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "11");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }

        }

        private void IBLUJL1_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "8");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }
        }

       

        private void IBLJ2L2_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "12");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }
        }

        private void IBLCRP_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "23");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }
        }
        private void frmsplash_DoubleClick(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void IBLJ2L3_Click(object sender, EventArgs e)
        {
            if ((txtyear.Text != "") && (txtyear.Text.Length == 4))
            {
                this.Hide();
                Gtrack.Extra.call.Year = (txtyear.Text);


                com.CompanyInfo = com.FilterDatatableEqual(com.CompanyInfo, "CompID", "24");

                Gtrack.frmlogin shw = new frmlogin();
                shw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Type Year");
                txtyear.Focus();
                return;
            }

        }


    }
}


       

