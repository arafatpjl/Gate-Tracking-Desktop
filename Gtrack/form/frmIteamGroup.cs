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
    public partial class frmIteamGroup : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string squery = "";
        string Scquery = "";

        public frmIteamGroup()
        {
            InitializeComponent();
        }

        private void frmBuyerName_Load(object sender, EventArgs e)
        {


            btnnew.Text = "New";
            btnsave.Text = "Save";
            btndelete.Enabled = false;
            txtiteam.Visible = false;

        }

        public void AddIteamGroup()
        {
              try
            {
                query = "SELECT itmid,itemType FROM new_Item_Type WHERE sign= 1 order by itemType";
                
             
                 cboIteam.DataSource = dc.selectquery(query);
                 cboIteam.ValueMember = "itmid";
                 cboIteam.DisplayMember = "itemType";
                 cboIteam.SelectedIndex = -1;
                 
                 this.cboIteam.SelectedIndexChanged += new System.EventHandler(this.cboIteam_SelectedIndexChanged);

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
                cboIteam.Text = "";
                txtiteam.Visible = false;
                btndelete.Enabled = false;
                cboIteam.SelectedIndex=-1;
                cboIteam.DropDownStyle = ComboBoxStyle.Simple;

            }
            else
            {
                
                btnsave.Text = "&Update";
                btnnew.Text = "Edit";
                cboIteam.Enabled = true;
                cboIteam.DropDownStyle = ComboBoxStyle.DropDown;
                AddIteamGroup();
            }
        }

        private void cboIteam_SelectedIndexChanged(object sender, EventArgs e)
        {
            
                txtiteam.Text = cboIteam.Text;
        }


        private void btnsave_Click(object sender, EventArgs e)
        {

            if (cboIteam.Text == "")
            {
                MessageBox.Show("Type Volume No");
                cboIteam.Focus();
                return;
            }
            if (btnsave.Text == "Save")
            {



                try
                {
                    string squery = "SELECT * FROM  new_Item_Type WHERE itemType= '" + cboIteam.Text + "' and sign= 1 ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate File Type");
                        return;
                    }

                    else
                    {

                        string query = "INSERT INTO new_Item_Type(itemType,itemGroup,itemShortName) VALUES ('" + cboIteam.Text + "','" + cboIteam.Text + "','" + (cboIteam.Text.Substring(1, 3)) + "')";

                        DialogResult YesNO = MessageBox.Show("Do you want to save ?", "confirmation !", MessageBoxButtons.YesNo);
                        if (YesNO.ToString() == "Yes")
                        {

                            if (dc.nonselcetquery(query))
                            {
                                MessageBox.Show("Data Saved Successfully", "confirmation !");
                            }
                            else
                            {
                                MessageBox.Show("Operation failed", "confirmation !");
                            }

                            cboIteam.Text = "";
                            cboIteam.Focus();
                            AddIteamGroup();

                        }

                    }

                }

               catch
                {

                }
            }


            else
            {
                if (cboIteam.Text == "")
                {
                    MessageBox.Show("Select Iteam Group");
                    cboIteam.Focus();
                    return;
                }

                try
                {
                     squery = "SELECT * FROM  new_Item_Type WHERE itemType= '" + cboIteam.Text + "' and sign= 1 ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate File Type");
                        return;
                    }


                    Scquery = "SELECT Ittype FROM  Challan_Sub WHERE Ittype='" + txtiteam.Text + "' ";

                    dc.selectquery(Scquery);

                    if (dc.selectquery(Scquery).Rows.Count > 0)
                    {
                        MessageBox.Show("Item Group Already Exist In Challan.Data Can not Update");
                        return;
                    }


                    string query = "Update new_Item_Type set itemType='" + cboIteam.Text + "',itemGroup='" + cboIteam.Text
                                  + "',itemShortName='" + (cboIteam.Text.Substring(1, 3)) + "' where itmid= '" + IS.findItmGroupid(txtiteam.Text) + "'";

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

                        cboIteam.Text = "";
                        cboIteam.Focus();
                        AddIteamGroup();
                    }
                }



                catch
                {

                }
            }

        }

        private void btndelete_Click(object sender, EventArgs e)
        {

            try
            {
                string squery = "update   new_Item_Type set sign=0 WHERE itmid= '" + cboIteam.SelectedValue + "'";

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

                    cboIteam.Text = "";
                    cboIteam.Focus();
                }


            }


            catch
            {

            }

        }

  

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        
    }
}
