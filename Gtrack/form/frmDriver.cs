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
    public partial class frmDriver : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string iteamname = "";
        int lngLastID;
        DataTable dt = null;
       

        DataGridViewRow rowuser;

        public frmDriver()
        {
            InitializeComponent();
        }

        private void frmDriver_Load(object sender, EventArgs e)
        {


            btnnew.Text = "New";
            btnsave.Text = "Save";
            btndelete.Enabled = false;
            txtdriver.Visible = false;

        }

       

        private void btnsave_Click(object sender, EventArgs e)
        {
            

            
            if (btnsave.Text == "Save")
            {
                if (cbodriver.Text == "")
                {
                    MessageBox.Show("Type Driver Name");
                    cbodriver.Focus();
                    return;
                }
                
                if (txtlicence.Text == "")
                {
                    MessageBox.Show("Type Licence No");
                    txtlicence.Focus();
                    return;
                }



                try
                {
                    try
                    {
                        lngLastID = 1;

                        string query = "SELECT Max(DID) AS LastID FROM InfoDriver HAVING Max(DID) Is Not Null";
                        dt = dc.selectquery(query);
                        if (dt.Rows.Count > 0)
                        {
                            lngLastID = lngLastID + int.Parse(dt.Rows[0]["LastID"].ToString());
                        }
                    }
                    catch
                    {
                    }

                    string squery = "SELECT * FROM  InfoDriver WHERE Dname= '" + cbodriver.Text + "'  AND Dlicence='" + txtlicence.Text + "' and sign= 1 ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate File Type");
                        return;
                    }

                    else
                    {


                        query = "INSERT INTO InfoDriver(DID,Dname,Dlicence,UserID,PCName,EntryDate,EntryTime) VALUES (" + lngLastID + ",'"
                                 + cbodriver.Text + "','" + txtlicence.Text + "','" + com.UserInfo.Rows[0]["UserID"].ToString() + "','"
                                 + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','"
                                 + DateTime.Now.ToString("hh:mm:ss") + "')";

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

                            cbodriver.Text = "";
                            txtlicence.Text = "";
                            cbodriver.Focus();

                        }

                    }

                }



                catch
                {

                }
            }


            else
            {
                
                if (cbodriver.Text == "")
                {
                    MessageBox.Show("Type Driver Name");
                    txtdriver.Focus();
                    return;
                }
                

                try
                {
                    string squery = "SELECT Dname FROM  InfoDriver WHERE Dname= '" + cbodriver.Text + "' and Dlicence='" + txtlicence.Text + "' and sign= 1 ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate File Type");
                        return;
                    }


                    string query = "UPDATE InfoDriver SET  Dname='" + cbodriver.Text + "',Dlicence='" + txtlicence.Text +
                                    "',UserID='" + com.UserInfo.Rows[0]["UserID"].ToString() + "',PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString() +
                                    "',EntryDate='" + DateTime.Now.ToString("dd-MMM-yyyy") + "',EntryTime='" + DateTime.Now.ToString("hh:mm:ss") +
                                    "' WHERE DID= '" + IS.findDid(txtdriver.Text) + "'";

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
                        txtdriver.Text = "";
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

            if (cbodriver.Text == "")
            {
                MessageBox.Show("Type Driver Name");
                cbodriver.Focus();
                return;
            }

            try
            {
                query = "SELECT DriverID FROM  Challan_Main WHERE DriverID= '" + cbodriver.SelectedValue + "' ";

                dc.selectquery(query);

                if (dc.selectquery(query).Rows.Count > 0)
                {
                    MessageBox.Show("ID Exist In Challan.Data Can not delete");
                    return;
                }
            }
            catch
            {
            }


            try
            {
                string squery = "update   InfoDriver set sign=0,UserID='" + com.UserInfo.Rows[0]["UserID"].ToString() + "',PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString() +
                                    "',EntryDate='" + DateTime.Now.ToString("dd-MMM-yyyy") + "',EntryTime='" + DateTime.Now.ToString("hh:mm:ss") +
                                    "' WHERE DID= '" + IS.findDid(txtdriver.Text) + "'";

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

                    cbodriver.Text = "";
                    txtlicence.Text = "";
                    cbodriver.Focus();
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
                cbodriver.DropDownStyle = ComboBoxStyle.Simple;
                txtdriver.Visible = false;
                cbodriver.Text="";
                txtlicence.Text = "";

            }
            else
            {

                newbtn();


            }
        }

        public void newbtn()
        {
            btndelete.Enabled = true;
            cbodriver.Visible = true;
            
            txtlicence.Text = "";


            // cbodriver.Visible = false;
            cbodriver.DropDownStyle = ComboBoxStyle.DropDownList;
            try
            {
                this.cbodriver.SelectedIndexChanged -= new System.EventHandler(this.cbodriver_SelectedIndexChanged);

                query = "SELECT DID, DNAME FROM INFODRIVER WHERE Sign=1 ORDER BY DNAME";

                cbodriver.DataSource = dc.selectquery(query);
                cbodriver.ValueMember = "DID";
                cbodriver.DisplayMember = "DNAME";
                // cboTransactionID.Text = "";
                cbodriver.SelectedIndex = -1;


                this.cbodriver.SelectedIndexChanged += new System.EventHandler(this.cbodriver_SelectedIndexChanged);

            }
            catch
            {
            }

            btnsave.Text = "&Update";
            btnnew.Text = "Edit";
            //txtiteam.Visible = true;
         }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      


        private void cbodriver_SelectedIndexChanged(object sender, EventArgs e)
        {
            query = "SELECT DLICENCE FROM infodriver WHERE DID='" + cbodriver.SelectedValue + "'";
            dt = dc.selectquery(query);
            txtlicence.Text = dt.Rows[0]["DLICENCE"].ToString();
            //cbodriver.SelectedIndex = -1;
            txtdriver.Text = cbodriver.Text;
        }

       
    }
}
