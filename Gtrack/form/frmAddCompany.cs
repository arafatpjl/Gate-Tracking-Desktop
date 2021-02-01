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
    public partial class frmAddCompany : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string iteamname = "";
        int lngLastID;
        DataTable dt = null;
       

        DataGridViewRow rowuser;

        public frmAddCompany()
        {
            InitializeComponent();
        }

        private void frmAddCompany_Load(object sender, EventArgs e)
        {


            btnnew.Text = "New";
            btnsave.Text = "Save";
            cbocomname.DropDownStyle = ComboBoxStyle.Simple;
            

        }


        private void btnsave_Click(object sender, EventArgs e)
        {

            
            if (btnsave.Text == "Save")
            {
                if (cbocomname.Text == "")
                {
                    MessageBox.Show("Type Company Name");
                    cbocomname.Focus();
                    return;
                }



                try
                {

                    string squery = "SELECT * FROM Out_Company_Information WHERE CompName='" + cbocomname.Text + "' AND DELETEROW=0";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("This Company is Already Exist");
                        return;
                    }


                        DialogResult YesNO = MessageBox.Show("Do you want to save ?", "confirmation !", MessageBoxButtons.YesNo);
                        if (YesNO.ToString() == "Yes")
                        {
                            query = "INSERT INTO Out_Company_Information(CompName, CompAdd, DeleteRow, UserID, PCName, EntryDate, EntryTime) VALUES ('" + cbocomname.Text + "','" + txtaddress.Text
                                    + "',0," + com.UserInfo.Rows[0]["UserID"].ToString() + ",'" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "','"
                                    + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("hh:mm:ss") + "')";
                            dc.nonselcetquery(query);
                            MessageBox.Show("Data Successfully Save");
                            cbocomname.Text = "";
                            txtaddress.Text = "";
                        }

                    //}

                }



                catch
                {

                }
            }


            else
            {
                if (cbocomname.Text == "")
                {
                    MessageBox.Show("Type Company Name");
                    txtiteam.Focus();
                    return;
                }

                try
                {
                    


                    
                    DialogResult YesNO = MessageBox.Show("Do you want to Upadte ?", "confirmation !", MessageBoxButtons.YesNo);
                    if (YesNO.ToString() == "Yes")
                    {
                        string query = "UPDATE Out_Company_Information SET  CompAdd='" + txtaddress.Text + "' WHERE CompName= '" + cbocomname.Text + "'";

                        if (dc.nonselcetquery(query))
                        {
                            MessageBox.Show("Data Update Successfully", "confirmation !");
                            txtaddress.Text = "";
                        }
                        else
                        {
                            MessageBox.Show("Operation failed", "confirmation !");
                        }

                        
                        //txtiteam.Focus();
                        //newbtn();

                    }
                }



                catch
                {

                }
            }

        }

       

        private void btnnew_Click(object sender, EventArgs e)
        {


            if (btnnew.Text == "New")
            {
                txtaddress.Text = "";
                btnnew.Text = "Edit";
                btnsave.Text = "Update";
               
                cbocomname.DropDownStyle = ComboBoxStyle.DropDownList;
                query = "SELECT CompID, CompName FROM Out_Company_Information WHERE DELETEROW=0";

                cbocomname.DataSource = dc.selectquery(query);
                cbocomname.ValueMember = "CompID";
                cbocomname.DisplayMember = "CompName";
                // cboTransactionID.Text = "";
                cbocomname.SelectedIndex = -1;

                

            }
            else
            {

                cbocomname.DropDownStyle = ComboBoxStyle.Simple;
                cbocomname.Text = "";
                txtaddress.Text = "";
                btnnew.Text = "New";
                btnsave.Text = "Save";
            }
        }

        

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void cbocomname_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtaddress.Text = "";
            if (cbocomname.Text != "")
            {
                string squery = "SELECT CompAdd FROM Out_Company_Information WHERE CompName='" + cbocomname.Text + "' AND DELETEROW=0";

                DataTable dt = dc.selectquery(squery);
                if (dt.Rows.Count > 0)
                {
                    txtaddress.Text = dt.Rows[0]["CompAdd"].ToString();
                }
            }

        }

       
    }
}
