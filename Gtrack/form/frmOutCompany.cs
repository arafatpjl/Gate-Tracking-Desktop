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
    public partial class frmOutCompany : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string iteamname = "";
        int Employeecode;
        DataTable dt = null;
        string new_Empcode;
       

        DataGridViewRow rowuser;

        public frmOutCompany()
        {
            InitializeComponent();
        }

        private void frmOutCompany_Load(object sender, EventArgs e)
        {


            //btnnew.Text = "New";
            btnsave.Text = "Save";

            try
            {
                query = "SELECT CompID,CompName FROM Out_Company_Information WHERE DELETEROW= 0 order by CompName";

                cbocomname.DataSource = dc.selectquery(query);
                cbocomname.ValueMember = "CompID";
                cbocomname.DisplayMember = "CompName";
                cbocomname.SelectedIndex = -1;

             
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
                if (cbocomname.Text == "")
                {
                    MessageBox.Show("Type Company Name");
                    cbocomname.Focus();
                    return;
                }

                if (txtReceiver.Text == "")
                {
                    MessageBox.Show("Type Receiver Name");
                    txtReceiver.Focus();
                    return;
                }


                try
                {
                    try
                    {
                        Employeecode = 1;
                        

                         query = "SELECT MAX(Empcode)AS A  FROM OutCmpy_InfoEmp where CompID='" + cbocomname.SelectedValue + "'";
                        dt = dc.selectquery(query);
                        if (dt.Rows.Count > 0 && (dt.Rows[0]["A"].ToString())!="" )
                        {
                            Employeecode = Employeecode + int.Parse(dt.Rows[0]["A"].ToString());
                            if ((Employeecode > 0) && (Employeecode < 10))
                            {
                                new_Empcode = "0000" + Employeecode.ToString();
                            }
                            else if ((Employeecode > 9) && (Employeecode < 100))
                            {
                                new_Empcode = "000" + Employeecode.ToString();

                            }
                            else if ((Employeecode > 99) && (Employeecode < 1000))
                            {
                                new_Empcode = "00" + Employeecode.ToString();

                            }
                            else if ((Employeecode > 999) && (Employeecode < 10000))
                            {
                                new_Empcode = "0" + Employeecode.ToString();

                            }
                            else if ((Employeecode > 9999) && (Employeecode < 100000))
                            {
                                new_Empcode =  Employeecode.ToString();

                            }
                            else
                            {
                                new_Empcode = "00001";
                            }

                        }
                        else
                        {
                            new_Empcode = "00001";
                        }
                    }
                    catch
                    {
                    }
                     
                  

                    string squery = @"INSERT INTO OutCmpy_InfoEmp(CompID, Empname, Empcode, Department,Mleft, Wstatus, ASign,JSign, UserID, 
                                      PCName, EntryDate, EntryTime) VALUES('" + cbocomname.SelectedValue + "','" + txtReceiver.Text + "','" + new_Empcode
                                      + "','" + cbocomname.Text + "',0,'S',0,0," + com.UserInfo.Rows[0]["UserID"].ToString() + ",'"
                                      + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "','" + DateTime.Now.ToString("dd-MMM-yyyy")
                                      + "','" + DateTime.Now.ToString("hh:mm:ss") + "') ";

                    dc.nonselcetquery(squery);

                    MessageBox.Show("Data Successfully Save");
                    txtReceiver.Text = "";

                }



                catch
                {

                }
            }


            

        }

        private void btndelete_Click(object sender, EventArgs e)
        {



        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Gtrack.form.frmAddCompany shw = new form.frmAddCompany();
            shw.ShowDialog();
                       
        }

         public void newbtn()
         {
         }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbocomname.Text = (cbocomname.Text.ToUpper());
            txtReceiver.Text = cbocomname.Text;
            //cboUnder.Text = IS.findItemType(cboItem.Text);
        }

       
    }
}
