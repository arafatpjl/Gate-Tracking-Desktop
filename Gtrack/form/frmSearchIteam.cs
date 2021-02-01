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
    public partial class frmSearchIteam : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        string squery = "";
        int lngLastID;
        DataTable dt = null;
       


        public frmSearchIteam()
        {
            InitializeComponent();
        }

        private void frmSearchIteam_Load(object sender, EventArgs e)
        {


         

        }

        private void btnfind_Click(object sender, EventArgs e)
        {

            if (txtiteam.Text == "")
            {
                MessageBox.Show("Type Iteam Name");
                txtiteam.Focus();
                return;
            }
            squery = "SELECT itemType FROM  new_Item_Name WHERE itemName= '" + txtiteam.Text + "' and sign= 1 ";

            dt=dc.selectquery(squery);

            if (dt.Rows.Count > 0)
            {
                txtiteamgroup.Text = dt.Rows[0]["itemType"].ToString();
            }
            else
            {
                MessageBox.Show("Item Not Found");

                return;
            }

        }




 

       

      

       

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
      

     

       
    }
}
