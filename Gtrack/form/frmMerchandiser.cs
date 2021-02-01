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
    public partial class frmmarchandiser : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";

        public frmmarchandiser()
        {
            InitializeComponent();
        }

        private void frmmarchandiserName_Load(object sender, EventArgs e)
        {


            btnnew.Text = "New";
            btnsave.Text = "Save";
            txtMarchandiser.Visible = false;
            btndelete.Enabled = false;


        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            if (btnnew.Text == "Edit")
            {
                btnnew.Text = "New";
                btnsave.Text = "Save";
                btndelete.Enabled = false;
                cbomerchant.Text = "";
                cbomerchant.SelectedIndex=-1;
                txtMarchandiser.Visible = false;
                cbomerchant.DropDownStyle = ComboBoxStyle.Simple;

                
            }
            else
            {
                newupdate();
                
            }

        }


        private void btnsave_Click(object sender, EventArgs e)
        {

            
            if (btnsave.Text == "Save")
            {
                

                if (cbomerchant.Text == "")
                {
                    MessageBox.Show("Type Merchandiser Name");
                    cbomerchant.Focus();
                    return;
                }


                try
                {


                    string squery = "SELECT Merchandiser FROM New_Merchandiser WHERE SIGN=0 and Merchandiser='" + cbomerchant.Text + "' order by Merchandiser  ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate Type Data");
                        return;
                    }

                    else
                    {


                        query = "INSERT INTO New_Merchandiser(Merchandiser) VALUES ('" + cbomerchant.Text + "')";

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

                          
                        }
                        cbomerchant.Text = "";

                    }

                }



                catch
                {

                }
            }


            else
            {
                if (cbomerchant.Text == "")
                {
                    MessageBox.Show("Type Merchandiser Name");
                    cbomerchant.Focus();
                    return;
                }
               

                try
                {

                    string query = "UPDATE New_Merchandiser SET Merchandiser='" + cbomerchant.Text + "' WHERE Merchandiser= '" + txtMarchandiser.Text + "'";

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

                    }
                    txtMarchandiser.Text = "";
                    cbomerchant.SelectedIndex = -1;
                    newupdate();
                }

                catch
                {

                }
            }

        }
        public void newupdate()
        {
            btnsave.Text = "&Update";
            btnnew.Text = "Edit";
            btndelete.Enabled = true;
            cbomerchant.Enabled = true;
            //txtMarchandiser.Visible = true;
            cbomerchant.DropDownStyle = ComboBoxStyle.DropDown;
            try
            {

                query = "SELECT Merchandiser FROM New_Merchandiser WHERE SIGN=0 order by Merchandiser ";
                cbomerchant.DataSource = dc.selectquery(query);
                cbomerchant.ValueMember = "Merchandiser";
                cbomerchant.DisplayMember = "Merchandiser";
                cbomerchant.SelectedIndex = -1;
                this.cbomerchant.SelectedIndexChanged += new System.EventHandler(this.cbomerchant_SelectedIndexChanged);

            }
            catch
            {
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                string squery = "Update   New_Merchandiser set sign=1 WHERE Merchandiser= '" + cbomerchant.Text + "'";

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
                    cbomerchant.Text = "";

                }
                newupdate();


            }


            catch
            {

            }
        }
       


        private void cbomerchant_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtMarchandiser.Text = cbomerchant.Text;

        }

       

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

       

       
    }
}
