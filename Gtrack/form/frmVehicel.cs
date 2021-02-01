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
    public partial class frmVehicel : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";

        public frmVehicel()
        {
            InitializeComponent();
        }

        private void frmVehicelName_Load(object sender, EventArgs e)
        {


            btnnew.Text = "New";
            btnsave.Text = "Save";
            txtVehicel.Visible = false;
            btndelete.Enabled = false;


        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            if (btnnew.Text == "Edit")
            {
                btnnew.Text = "New";
                btnsave.Text = "Save";
                btndelete.Enabled = false;
                cboVehicel.Text = "";
                cboVehicel.SelectedIndex=-1;
                txtVehicel.Visible = false;
                cboVehicel.DropDownStyle = ComboBoxStyle.Simple;

                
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
                

                if (cboVehicel.Text == "")
                {
                    MessageBox.Show("Type Vehicel Name");
                    cboVehicel.Focus();
                    return;
                }


                try
                {


                    string squery = "SELECT Vehicleno FROM INFOVehicle WHERE SIGN=1 and Vehicleno='" + cboVehicel.Text + "' order by Vehicleno  ";

                    dc.selectquery(squery);

                    if (dc.selectquery(squery).Rows.Count > 0)
                    {
                        MessageBox.Show("Duplicate Type of Vehicleno");
                        return;
                    }

                    else
                    {


                        query = "INSERT INTO INFOVehicle(Vehicleno,UserID,PCName,EntryDate,EntryTime) VALUES ('" + cboVehicel.Text + "','" 
                                 + com.UserInfo.Rows[0]["UserID"].ToString() + "','" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "','"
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
                        cboVehicel.Text = "";

                    }

                }



                catch
                {

                }
            }


            else
            {
                if (cboVehicel.Text == "")
                {
                    MessageBox.Show("Type Vehicel Name");
                    cboVehicel.Focus();
                    return;
                }
               

                try
                {

                    string query = "UPDATE INFOVehicle SET  Vehicleno='" + cboVehicel.Text + "',UserID='" + com.UserInfo.Rows[0]["UserID"].ToString() + 
                                    "',PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',EntryDate='" + DateTime.Now.ToString("dd-MMM-yyyy") +
                                    "',EntryTime='" + DateTime.Now.ToString("hh:mm:ss") + "' WHERE VehicleID= '" + IS.findVehicelid(txtVehicel.Text) + "'";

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
                    txtVehicel.Text = "";
                    cboVehicel.SelectedIndex = -1;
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
            cboVehicel.Enabled = true;
            //txtMarchandiser.Visible = true;
            cboVehicel.DropDownStyle = ComboBoxStyle.DropDown;
            try
            {

                query = "SELECT Vehicleno FROM INFOVehicle WHERE SIGN=1 order by Vehicleno ";
                cboVehicel.DataSource = dc.selectquery(query);
                cboVehicel.ValueMember = "Vehicleno";
                cboVehicel.DisplayMember = "Vehicleno";
                cboVehicel.SelectedIndex = -1;
                this.cboVehicel.SelectedIndexChanged += new System.EventHandler(this.cboVehicel_SelectedIndexChanged);

            }
            catch
            {
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {

            try
            {
                query = "SELECT Vehicleno FROM   Challan_Main WHERE Vehicleno= '" + cboVehicel.SelectedValue + "' ";

                dc.selectquery(query);

                if (dc.selectquery(query).Rows.Count > 0)
                {
                    MessageBox.Show("Vehicleno  Exist In Challan.Data Can not delete");
                    return;
                }
            }
            catch
            {
            }
            try
            {
                string squery = "update   INFOVehicle set sign=0,UserID='" + com.UserInfo.Rows[0]["UserID"].ToString() + "',PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString() +
                                    "',EntryDate='" + DateTime.Now.ToString("dd-MMM-yyyy") + "',EntryTime='" + DateTime.Now.ToString("hh:mm:ss") +
                                    "' WHERE VehicleID= '" + IS.findVehicelid(txtVehicel.Text) + "'";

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
                    cboVehicel.Text = "";

                }
                newupdate();


            }


            catch
            {

            }
        }



        private void cboVehicel_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtVehicel.Text = cboVehicel.Text;

        }

       

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

       

       
    }
}
