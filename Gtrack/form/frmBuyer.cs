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
    public partial class frmBuyer : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();


        string query = "";
        int lngLastID;
        DataTable dt = null;


        public frmBuyer()
        {
            InitializeComponent();
        }

        private void frmBuyerName_Load(object sender, EventArgs e)
        {


            btnnew.Text = "New";
            btnsave.Text = "Save";
            btndelete.Enabled = false;
            cbobuyer.Visible = false;
            txtEditItem.Visible = false;
            //label3.Visible = false;
            //txtBuyer
            cbomain.DropDownStyle = ComboBoxStyle.DropDown;

            newbtnM();

        }
        private void cbomain_SelectedIndexChanged(object sender, EventArgs e)
        {
            newbtn();

        }

        private void cbobuyer_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbobuyer.Text = (cbobuyer.Text.ToUpper());
            txtEditItem.Text = cbobuyer.Text;
            cbomain.Text = IS.findMainBuyer(cbobuyer.Text);

        }

        private void btnsave_Click(object sender, EventArgs e)
        {


            if (btnsave.Text == "Save")
            {
                //if (txtbuyer.Text == "")
                //{
                //    MessageBox.Show("Type Buyer Name");
                //    txtbuyer.Focus();
                //    return;
                //}

                if (cbomain.Text == "")
                {
                    MessageBox.Show("Type Main Buyer Name");
                    cbomain.Focus();
                    return;
                }
                if (txtBuyer.Text == "")
                {
                    MessageBox.Show("Type  Buyer Name");
                    cbomain.Focus();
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

                    string squery = "SELECT * FROM  New_Buyer WHERE BuyerName= '" + txtBuyer.Text + "'  AND MainBuyerName='" + cbomain.Text + "' and sign= 1 ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate File Type");
                        return;
                    }

                    else
                    {


                        query = "INSERT INTO New_Buyer(BuyerID,BuyerName,MainBuyerName,Sign) VALUES (" + lngLastID + ",'" + txtBuyer.Text + "','" + cbomain.Text + "',1)";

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

                            cbomain.Text = "";
                            cbomain.Focus();
                            txtBuyer.Text = "";
                            newbtnM();
                        }

                    }

                }



                catch
                {

                }
            }


            else
            {
                if (cbobuyer.Text == "")
                {
                    MessageBox.Show("Type Buyer Name");
                    cbobuyer.Focus();
                    return;
                }

                try
                {
                    //txtEditItem.Text = cbobuyer.Text;
                    string squery = "SELECT BuyerName FROM  New_Buyer WHERE BuyerName= '" + cbobuyer.Text + "' and sign= 1 ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate File Type");
                        return;
                    }


                    string queryC = "SELECT BuyerID FROM  Challan_Sub WHERE BuyerID= '" + IS.findBuyerid(cbobuyer.Text) + "' ";

                    dc.selectquery(queryC);

                    if (dc.selectquery(queryC).Rows.Count > 0)
                    {
                        MessageBox.Show("Buyer  Exist In Challan.Data Can not Update");
                        return;
                    }



                    string query = "UPDATE New_Buyer SET  BuyerName='" + cbobuyer.Text + "',MainBuyerName='" + cbomain.SelectedValue + "' WHERE BuyerID= '" + IS.findBuyerid(txtEditItem.Text) + "'";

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

                        //txtbuyer.Text = "";
                        //txtbuyer.Focus();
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

            if (cbobuyer.Text == "")
            {
                MessageBox.Show("Type Buyer Name");
                cbobuyer.Focus();
                return;
            }
            try
            {
                query = "SELECT BuyerID FROM  Challan_Sub WHERE BuyerID= '" + IS.findBuyerid(cbobuyer.Text) + "' ";

                dc.selectquery(query);

                if (dc.selectquery(query).Rows.Count > 0)
                {
                    MessageBox.Show("Buyer Already Exist In Challan.Data Can not delete");
                    return;
                }
            }
            catch
            {
            }


            try
            {
                DialogResult YesNO = MessageBox.Show("Do you want to Delete ?", "confirmation !", MessageBoxButtons.YesNo);
                if (YesNO.ToString() == "Yes")
                {

                    string squery = "update   New_Buyer set sign=0 WHERE BuyerID= '" + IS.findBuyerid(txtEditItem.Text) + "'";


                    if (dc.nonselcetquery(squery))
                    {
                        MessageBox.Show("Data Delete Successfully", "confirmation !");
                    }
                    else
                    {
                        MessageBox.Show("Operation failed", "confirmation !");
                    }

                    cbobuyer.Text = "";
                    cbomain.Text = "";
                    cbobuyer.Focus();
                    newbtn();
                    newbtnM();
                }


            }


            catch
            {

            }

        }

        public void newbtn()
        {
            try
            {
                this.cbobuyer.SelectedIndexChanged -= new System.EventHandler(this.cbobuyer_SelectedIndexChanged);

                query = "SELECT BuyerName FROM New_Buyer where MainBuyerName='" + cbomain.SelectedValue + "' and sign=1 order by BuyerName ";
                cbobuyer.DataSource = dc.selectquery(query);
                cbobuyer.ValueMember = "BuyerName";
                cbobuyer.DisplayMember = "BuyerName";
                cbobuyer.SelectedIndex = -1;


                this.cbobuyer.SelectedIndexChanged += new System.EventHandler(this.cbobuyer_SelectedIndexChanged);

            }
            catch
            {
            }
        }

        public void newbtnM()
        {
            try
            {
                this.cbomain.SelectedIndexChanged -= new System.EventHandler(this.cbomain_SelectedIndexChanged);

                query = "SELECT  DISTINCT MainBuyerName FROM New_Buyer WHERE SIGN=1 ORDER BY MainBuyerName";
                cbomain.DataSource = dc.selectquery(query);
                cbomain.ValueMember = "MainBuyerName";
                cbomain.DisplayMember = "MainBuyerName";
                cbomain.SelectedIndex = -1;

                this.cbomain.SelectedIndexChanged += new System.EventHandler(this.cbomain_SelectedIndexChanged);

            }
            catch
            {
            }
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            btndelete.Enabled = true;
            cbobuyer.Visible = true;
            //txtbuyer.Visible = false;
            cbomain.Text = "";
            txtBuyer.Text = "";

            newbtn();
            if (btnnew.Text == "Edit")
            {
                btnnew.Text = "New";
                btnsave.Text = "Save";
                btndelete.Enabled = false;
                cbobuyer.Visible = false;
                //label3.Visible = false;
                cbomain.DropDownStyle = ComboBoxStyle.DropDown;
                cbomain.Text = "";
                txtBuyer.Visible = true;

            }
            else
            {
                btnsave.Text = "&Update";
                btnnew.Text = "Edit";
                label3.Visible = true;
                txtBuyer.Visible = false;
                cbomain.DropDownStyle = ComboBoxStyle.DropDownList;
                newbtnM();





            }
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }






    }
}
