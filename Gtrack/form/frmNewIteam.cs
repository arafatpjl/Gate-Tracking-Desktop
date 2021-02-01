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
    public partial class frmNewIteam : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string squery = "";
        string Scquery="";
        int lngLastID;
        DataTable dt = null;
       


        public frmNewIteam()
        {
            InitializeComponent();
        }

        private void frmNewIteam_Load(object sender, EventArgs e)
        {


            btnnew.Text = "New";
            btnsave.Text = "Save";
            btndelete.Enabled = false;
            cboItem.Visible = false;
            txtEditItem.Visible = false;
           

            try
            {
                query = "SELECT itemType FROM new_Item_Type WHERE sign= 1 order by itemType";

                cboUnder.DataSource = dc.selectquery(query);
                cboUnder.ValueMember = "itemType";
                cboUnder.DisplayMember = "itemType";
                cboUnder.SelectedIndex = -1;

                this.cboItem.SelectedIndexChanged += new System.EventHandler(this.cboItem_SelectedIndexChanged);
         
               

            }

            catch
            {

            }

        }

        private void cboItem_SelectedIndexChanged(object sender, EventArgs e)
        {

            cboItem.Text = (cboItem.Text.ToUpper());
            txtEditItem.Text = cboItem.Text;
            cboUnder.Text = IS.findItemType(cboItem.Text);
        }


        private void cboItem_Click(object sender, EventArgs e)
        {

        }


        private void btnsave_Click(object sender, EventArgs e)
        {

            
            if (btnsave.Text == "Save")
            {
                if (txtiteam.Text == "")
                {
                    MessageBox.Show("Type Iteam Name");
                    txtiteam.Focus();
                    return;
                }

                if (cboUnder.Text == "")
                {
                    MessageBox.Show("Select Iteam Group");
                    cboUnder.Focus();
                    return;
                }


                try
                {
                    try
                    {
                        lngLastID = 1;

                         query = "SELECT Max(itemID) AS LastID FROM New_Item_Name HAVING Max(itemID) Is Not Null";
                        dt = dc.selectquery(query);
                        if (dt.Rows.Count > 0)
                        {
                            lngLastID = lngLastID + int.Parse(dt.Rows[0]["LastID"].ToString());
                        }
                    }
                    catch
                    {
                    }

                    //string squery = "SELECT * FROM  New_Item_Type WHERE ItemType= '" + txtiteam.Text + "' and sign= 1 ";
                    string squery = "SELECT * FROM  New_Item_Name  WHERE itemName= '" + txtiteam.Text + "'  and sign= 1 ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate File Type");
                        return;
                    }

                    else
                    {


                        query = "INSERT INTO New_Item_Name(itemID,itemName,itemType) VALUES (" + lngLastID + ",'" + txtiteam.Text + "','" + cboUnder.Text + "')";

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

                            txtiteam.Text = "";
                            txtiteam.Focus();

                        }

                    }

                }



                catch
                {

                }
            }


            else
            {
                if (cboItem.Text == "")
                {
                    MessageBox.Show("Type Iteam Name");
                    txtiteam.Focus();
                    return;
                }

                try
                {
                     squery = "SELECT itemName FROM  new_Item_Name WHERE itemName= '" + txtiteam.Text + "' and sign= 1 ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate File Type");
                        return;
                    }

                    Scquery = "SELECT itemID FROM  Challan_Sub WHERE itemID='" + IS.findItemID(txtEditItem.Text) + "' ";

                    dc.selectquery(Scquery);

                    if (dc.selectquery(Scquery).Rows.Count > 0)
                    {
                        MessageBox.Show("Item Already Exist In Challan.Data Can not Update");
                        return;
                    }


                    query = "UPDATE New_Item_Name SET  itemName='" + cboItem.Text + "',itemType='" + cboUnder.Text + "' WHERE itemID= '" + IS.findItemID(txtEditItem.Text) + "'";

                    DialogResult YesNO = MessageBox.Show("Do you want to Upadte ?", "confirmation !", MessageBoxButtons.YesNo);
                    if (YesNO.ToString() == "Yes")
                    {

                        if (dc.nonselcetquery(query))
                        {
                            MessageBox.Show("Data Update Successfully", "confirmation !");
                        }
                        else
                        {
                            MessageBox.Show("Operation failed", "confirmation !");
                        }

                        txtiteam.Text = "";
                        txtiteam.Focus();
                        newbtn();

                    }
                }



                catch
                {

                }
            }

        }

        private void btndelete_Click(object sender, EventArgs e)
        {

            if (cboItem.Text == "")
            {
                MessageBox.Show("Type Iteam Name");
                cboItem.Focus();
                return;
            }
            try
            {
                squery = "SELECT itemID FROM  Challan_Sub WHERE itemID= '" + cboItem.SelectedValue + "' ";

                dc.selectquery(squery);

                if (dc.selectquery(squery).Rows.Count > 0)
                {
                    MessageBox.Show("Item Already Exist In Challan.Data Can not delete");
                    return;
                }
            }
            catch
            {
            }

            try
            {
                squery = "Update   New_Item_Name set sign=0 WHERE itemID= '" + cboItem.SelectedValue + "'";

                DialogResult YesNO = MessageBox.Show("Do you want to Delete ?", "confirmation !", MessageBoxButtons.YesNo);
                if (YesNO.ToString() == "Yes")
                {
                    if (dc.nonselcetquery(squery))
                    {
                        MessageBox.Show("Data Delete Successfully", "confirmation !");
                    }
                    else
                    {
                        MessageBox.Show("Operation failed", "confirmation !");
                    }

                    cboItem.Text = "";
                    cboUnder.Text = "";
                    cboItem.Focus();
                    newbtn();
                }


            }




            catch
            {

            }

        }

        private void btnnew_Click(object sender, EventArgs e)
        {
           
           
            if (btnnew.Text == "Edit")
            {
                btnnew.Text = "New";
                btnsave.Text = "Save";
                btndelete.Enabled = false;
                cboItem.Visible = false;
                txtiteam.Visible = true;
                cboUnder.Text = "";

            }
            else
            {
                btnsave.Text = "&Update";
                btnnew.Text = "Edit";
                btndelete.Enabled = true;
                cboItem.Visible = true;
                txtiteam.Visible = false;
                cboUnder.Text = "";
                newbtn();
              
            }
        }

         public void newbtn()
         {
               
                try
                {
                    this.cboItem.SelectedIndexChanged -= new System.EventHandler(this.cboItem_SelectedIndexChanged);

                    query = "SELECT itemName,itemID FROM new_Item_Name where sign=1 AND itemType='" + cboUnder.SelectedValue + "' order by itemName ";
                    cboItem.DataSource = dc.selectquery(query);
                    cboItem.ValueMember = "itemID";
                    cboItem.DisplayMember = "itemName";
                    cboItem.SelectedIndex = -1;


                    this.cboItem.SelectedIndexChanged += new System.EventHandler(this.cboItem_SelectedIndexChanged);

                }
                catch
                {
                }
         }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
        private void cboUnder_SelectedIndexChanged(object sender, EventArgs e)

        {
            cboItem.Text = "";
            newbtn();

        }

        private void btnfind_Click(object sender, EventArgs e)
        {
           
            Gtrack.form.frmSearchIteam shw = new form.frmSearchIteam();
            shw.ShowDialog();
        }

       
    }
}
