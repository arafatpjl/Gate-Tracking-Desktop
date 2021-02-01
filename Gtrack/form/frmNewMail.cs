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
    public partial class frmNewMail : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string squery = "";
        string iteamname = "";
        int Employeecode;
        DataTable dt = null;
        string new_Empcode;
       

        DataGridViewRow rowuser;

        public frmNewMail()
        {
            InitializeComponent();
        }

        private void frmNewMail_Load(object sender, EventArgs e)
        {


            btnsave.Text = "Save";

            try
            {


                query = "SELECT CompID,CompName FROM Company_Information ORDER BY compid";

                cbocomname.DataSource = dc.selectquery(query);
                cbocomname.ValueMember = "CompID";
                cbocomname.DisplayMember = "CompName";
                cbocomname.SelectedIndex = -1;


             
            }

            catch
            {

            }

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

                if (txtempcode.Text == "")
                {
                    MessageBox.Show("Type Employee Code");
                    txtempcode.Focus();
                    return;
                }

                if (txtmail.Text == "")
                {
                    MessageBox.Show("Type Mail Id");
                    txtmail.Focus();
                    return;
                }

                squery = "SELECT Empcode FROM InfoEmp WHERE empcode='" + txtempcode.Text + "' and  CompId=" + cbocomname.SelectedValue + "  ";

                dc.selectquery(squery);

                if (dc.selectquery(squery).Rows.Count > 0)
               
                {

                    squery = "SELECT MailId FROM New_mail WHERE empcode='" + txtempcode.Text + "' and MailId='" + txtmail.Text
                              + "' AND  CompId=" + cbocomname.SelectedValue + "  ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("MailId Already Exist");
                        return;
                    }


                    try
                    {
                        string query_mail = @"INSERT INTO New_mail(CompID,CompName,Empcode,MailId,EntryDate,EntryTime,UserID,PCName) 
                                             VALUES ( '" + cbocomname.SelectedValue + "','" + cbocomname.Text + "','" + txtempcode.Text
                                              + "','" + txtmail.Text + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','"
                                              + DateTime.Now.ToString("hh:mm:ss") + "','" + com.UserInfo.Rows[0]["UserID"].ToString() + "','"
                                              + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "')";

                        dc.nonselcetquery(query_mail);

                        MessageBox.Show("Data Successfully Save");
                        txtempcode.Text = "";
                        cbocomname.Text = "";

                    }

                    catch
                    {
                    }


                }
                else 
                {
                    {
                        MessageBox.Show("Employeecode Not  Exist");
                        return;
                    }
                }

            }



                
            }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        
        }


            

        }



        

        

       
       
    
}
