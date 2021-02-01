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
    public partial class frmBookRange : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string iteamname = "";
        int lngLastID;
        DataTable dt = null;
       

        DataGridViewRow rowuser;

        public frmBookRange()
        {
            InitializeComponent();
        }

        private void frmBookRangeName_Load(object sender, EventArgs e)
        {


            btnnew.Text = "New";
            btnsave.Text = "Save";
            btndelete.Enabled = false;
            cmbdept.Visible = false;
           // txtEditItem.Visible = false;
           
           

            

            try
            {
                query = "SELECT  DISTINCT BuyerName FROM New_Buyer WHERE SIGN=1 ORDER BY BuyerName";

                cbosubdept.DataSource = dc.selectquery(query);
                cbosubdept.ValueMember = "BuyerName";
                cbosubdept.DisplayMember = "BuyerName";
               // cboTransactionID.Text = "";
                cbosubdept.SelectedIndex = -1;

                this.cmbdept.SelectedIndexChanged += new System.EventHandler(this.cbobuyer_SelectedIndexChanged);
         
               

            }

            catch
            {

            }

        }

        private void cboItem_Click(object sender, EventArgs e)
        {

        }


        private void btnsave_Click(object sender, EventArgs e)
        {

            
            if (btnsave.Text == "Save")
            {
                if (txtbuyer.Text == "")
                {
                    MessageBox.Show("Type Buyer Name");
                    txtbuyer.Focus();
                    return;
                }

                if (cbosubdept.Text == "")
                {
                    MessageBox.Show("Type Main Buyer Name");
                    cbosubdept.Focus();
                    return;
                }


                try
                {
                    try
                    {
                        lngLastID = 1;

                        string query = "SELECT Max(BuyerID) AS LastID FROM New_Buyer HAVING Max(BuyerID) Is Not Null";
                        dt = dc.selectquery(query);
                        if (dt.Rows.Count > 0)
                        {
                            lngLastID = lngLastID + int.Parse(dt.Rows[0]["LastID"].ToString());
                        }
                    }
                    catch
                    {
                    }

                    string squery = "SELECT * FROM  New_Buyer WHERE BuyerName= '" + txtbuyer.Text + "'  AND MainBuyerName='" + cbosubdept.Text + "' and sign= 0 ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate File Type");
                        return;
                    }

                    else
                    {


                        query = "INSERT INTO New_Buyer(BuyerID,BuyerName,MainBuyerName,Sign) VALUES (" + lngLastID + ",'" + txtbuyer.Text + "','" + cbosubdept.Text + "',1)";

                        DialogResult YesNO = MessageBox.Show("Do you want to save ?", "confirmation !", MessageBoxButtons.YesNo);
                        if (YesNO.ToString() == "Yes")
                        {

                            if (dc.nonselcetquery(query))
                            {
                                MessageBox.Show("DataSaved Successfully", "confirmation !");
                            }
                            else
                            {
                                MessageBox.Show("Operation failed", "confirmation !");
                            }

                            txtbuyer.Text = "";
                            txtbuyer.Focus();

                        }

                    }

                }



                catch
                {

                }
            }


            else
            {
                if (cmbdept.Text == "")
                {
                    MessageBox.Show("Type Iteam Name");
                    txtbuyer.Focus();
                    return;
                }

                try
                {
                    string squery = "SELECT BuyerName FROM  New_Buyer WHERE BuyerName= '" + txtbuyer.Text + "' and sign= 0 ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate File Type");
                        return;
                    }


                    string query = "UPDATE BuyerName SET  BuyerName='" + cmbdept.Text + "',MainBuyerName='" + cbosubdept.Text + "' ";

                    DialogResult YesNO = MessageBox.Show("Do you want to Upadte ?", "confirmation !", MessageBoxButtons.YesNo);
                    if (YesNO.ToString() == "Yes")
                    {

                        if (dc.nonselcetquery(query))
                        {
                            MessageBox.Show("DataUpdate Successfully", "confirmation !");
                        }
                        else
                        {
                            MessageBox.Show("Operation failed", "confirmation !");
                        }

                        txtbuyer.Text = "";
                        txtbuyer.Focus();

                    }
                }



                catch
                {

                }
            }

        }

        private void btndelete_Click(object sender, EventArgs e)
        {

            if (cmbdept.Text == "")
            {
                MessageBox.Show("Type Iteam Name");
                cmbdept.Focus();
                return;
            }


            try
            {
                string squery = "update   New_Item_Name set sign=1 ";

                DialogResult YesNO = MessageBox.Show("Do you want to Delete ?", "confirmation !", MessageBoxButtons.YesNo);
                if (YesNO.ToString() == "Yes")
                {
                    if (dc.nonselcetquery(squery))
                    {
                        MessageBox.Show("DataDelete Successfully", "confirmation !");
                    }
                    else
                    {
                        MessageBox.Show("Operation failed", "confirmation !");
                    }

                    cmbdept.Text = "";
                    cbosubdept.Text = "";
                    cmbdept.Focus();
                }


            }




            catch
            {

            }

        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            btndelete.Enabled = true;
            cmbdept.Visible = true;
            txtbuyer.Visible = false;
            cbosubdept.Text = "";
            try
            {
                this.cmbdept.SelectedIndexChanged -= new System.EventHandler(this.cbobuyer_SelectedIndexChanged);

                query = "SELECT BuyerName FROM New_Buyer where sign=0 order by BuyerName ";
                cmbdept.DataSource = dc.selectquery(query);
                cmbdept.ValueMember = "BuyerName";
                cmbdept.DisplayMember = "BuyerName";
                cmbdept.SelectedIndex = -1;


                this.cmbdept.SelectedIndexChanged += new System.EventHandler(this.cbobuyer_SelectedIndexChanged);
         
            }
            catch
            {
            }
           
            if (btnnew.Text == "Edit")
            {
                btnnew.Text = "New";
                btnsave.Text = "Save";
                btndelete.Enabled = false;
                cmbdept.Visible = false;
                txtbuyer.Visible = true;

            }
            else
            {
                btnsave.Text = "&Update";
                btnnew.Text = "Edit";
                //txtiteam.Visible = true;


            }
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      

        private void cbobuyer_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbdept.Text = (cmbdept.Text.ToUpper());
            //txtEditItem.Text = cbobuyer.Text;
            cbosubdept.Text = IS.findMainBuyer(cmbdept.Text);

        }

        private void frmBookRange_Load(object sender, EventArgs e)
        {
           this.cmbdept.SelectedIndexChanged -= new System.EventHandler(this.cmbdept_SelectedIndexChanged);
           IS.findDept(cmbdept, com.CompanyInfo.Rows[0]["CompID"].ToString());
           cbosubdept.SelectedIndex = -1;
           this.cmbdept.SelectedIndexChanged += new System.EventHandler(this.cmbdept_SelectedIndexChanged);
        }

        private void cmbdept_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.cbosubdept.SelectedIndexChanged -= new System.EventHandler(this.cbosubdept_SelectedIndexChanged);
            IS.findsubDept(cbosubdept, com.CompanyInfo.Rows[0]["CompID"].ToString(), cmbdept.SelectedValue.ToString());
            this.cbosubdept.SelectedIndexChanged += new System.EventHandler(this.cbosubdept_SelectedIndexChanged);
        }

        private void cbosubdept_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                query = " SELECT     Distinct startNo  FROM BookRange   Where CompID=" + com.CompanyInfo.Rows[0]["CompID"].ToString() + 
                        " And DeptName='" + cmbdept.SelectedValue + "' And  SubDeptName='" + cbosubdept.SelectedValue + "'";
                cboStartNo.DataSource = dc.selectquery(query);
                cboStartNo.ValueMember = "startNo";
                cboStartNo.DisplayMember = "startNo";
                cboStartNo.SelectedIndex = -1;
            }
            catch
            {
            }
        }

        private void cboStartNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            query = " SELECT     EndNo  FROM BookRange  FROM BookRange   Where CompID=" + com.CompanyInfo.Rows[0]["CompID"].ToString() +
                   " And DeptName='" + cmbdept.SelectedValue + "' And  SubDeptName='" + cbosubdept.SelectedValue + "' and cboStartNo='" + cboStartNo.SelectedValue + "'";
            cboEndNo.DataSource = dc.selectquery(query);
            cboEndNo.ValueMember = "startNo";
            cboEndNo.DisplayMember = "startNo";
            cboEndNo.SelectedIndex = -1;

        }

       
    }
}
