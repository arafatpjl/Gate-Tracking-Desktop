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
    public partial class frmPurpuse : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();
         //userid = int.Parse("" + com.UserInfo.Rows[0]["UserID"].ToString() + "");


        string query = "";

        public frmPurpuse()
        {
            InitializeComponent();
        }

        private void frmPurpuseName_Load(object sender, EventArgs e)
        {


            btnnew.Text = "New";
            btnsave.Text = "Save";
            txtpurpuse.Visible = false;
            btndelete.Enabled = false;


        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            if (btnnew.Text == "Edit")
            {
                btnnew.Text = "New";
                btnsave.Text = "Save";
                btndelete.Enabled = false;
                cbopurpuse.Text = "";
                cbopurpuse.SelectedIndex=-1;
                txtpurpuse.Visible = false;
                cbopurpuse.DropDownStyle = ComboBoxStyle.Simple;

                
            }
            else
            {
                newupdate();
                
            }

        }
        
        private void cbopurpuse_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtpurpuse.Text = cbopurpuse.Text;

        }


        private void btnsave_Click(object sender, EventArgs e)
        {

            
            if (btnsave.Text == "Save")
            {
                

                if (cbopurpuse.Text == "")
                {
                    MessageBox.Show("Type Purpose Name");
                    cbopurpuse.Focus();
                    return;
                }


                try
                {


                    string squery = "SELECT purpose FROM new_purpose WHERE purpose='" + cbopurpuse.Text + "'and DeleteRow=1 and CompId=" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "  and UserID='" + com.UserInfo.Rows[0]["UserID"].ToString() + "' ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate Type of Purpose");
                        return;
                    }

                    else
                    {


                        query = "INSERT INTO new_purpose(purpose,UserID,CompId,PCName,DeleteRow,EntryDate,EntryTime) VALUES ('" + cbopurpuse.Text + "','"
                                 + com.UserInfo.Rows[0]["UserID"].ToString() + "'," + com.CompanyInfo.Rows[0]["CompID"].ToString() + ",'" 
                                 + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',0,'"
                                 + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("hh:mm:ss") + "')";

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
                        cbopurpuse.Text = "";

                    }

                }



                catch
                {

                }
            }


            else
            {
                if (cbopurpuse.Text == "")
                {
                    MessageBox.Show("Type Vehicel Name");
                    cbopurpuse.Focus();
                    return;
                }
               

                try
                {

                    string query = "UPDATE new_purpose SET  purpose='" + cbopurpuse.Text + "',UserID='" + com.UserInfo.Rows[0]["UserID"].ToString() + 
                                    "',PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',EntryDate='" + DateTime.Now.ToString("dd-MMM-yyyy") +
                                    "',CompId=" + com.CompanyInfo.Rows[0]["CompID"].ToString() + ",EntryTime='" + DateTime.Now.ToString("hh:mm:ss") +
                                    "' WHERE pid= '" + IS.findPurposeid(txtpurpuse.Text) + "'";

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
                    txtpurpuse.Text = "";
                    cbopurpuse.SelectedIndex = -1;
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
            cbopurpuse.Enabled = true;
            //txtMarchandiser.Visible = true;
            cbopurpuse.DropDownStyle = ComboBoxStyle.DropDown;
            try
            {

                query = "SELECT purpose FROM new_purpose WHERE DeleteRow=0 and CompId=" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "  and UserID='" + com.UserInfo.Rows[0]["UserID"].ToString() + "' order by purpose ";
                cbopurpuse.DataSource = dc.selectquery(query);
                cbopurpuse.ValueMember = "purpose";
                cbopurpuse.DisplayMember = "purpose";
                cbopurpuse.SelectedIndex = -1;
                this.cbopurpuse.SelectedIndexChanged += new System.EventHandler(this.cbopurpuse_SelectedIndexChanged);

            }
            catch
            {
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {

            try
            {
                query = "SELECT pid FROM   Challan_Main WHERE pid= '" + IS.findPurposeid(txtpurpuse.Text) + "' and UserID='" + com.UserInfo.Rows[0]["UserID"].ToString() + "' ";

                dc.selectquery(query);

                if (dc.selectquery(query).Rows.Count > 0)
                {
                    MessageBox.Show("Purpuse Exist In Challan.Data Can not Delete");
                    return;
                }
            }
            catch
            {
            }
            try
            {
                string squery = "update   new_purpose set DeleteRow=1,UserID='" + com.UserInfo.Rows[0]["UserID"].ToString() + "',PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString() +
                                    "',EntryDate='" + DateTime.Now.ToString("dd-MMM-yyyy") + "',EntryTime='" + DateTime.Now.ToString("hh:mm:ss") +
                                    "',CompId=" + com.CompanyInfo.Rows[0]["CompID"].ToString() + " WHERE pid= '" + IS.findPurposeid(txtpurpuse.Text) + "'";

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
                    cbopurpuse.Text = "";

                }
                newupdate();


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
