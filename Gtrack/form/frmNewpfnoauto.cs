using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

namespace Gtrack.form
{
    public partial class frmNewpfnoauto : Form
    {


        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();



        string query = "";
        int lngLastID;
        DataTable dt = null;
        string PFNO = "";



        public frmNewpfnoauto()
        {
            InitializeComponent();
        }

        private void frmNewpfnoautoName_Load(object sender, EventArgs e)
        {
            clrtxt();
            cboPFNO.Focus();
            btnnew.Text = "New";
            btnsave.Text = "Save";
            cboPFNO.Enabled = false;

            try
            {
                query = "SELECT  DISTINCT BuyerName FROM New_Buyer WHERE SIGN=1 ORDER BY BuyerName";

                cboBuyer.DataSource = dc.selectquery(query);
                cboBuyer.ValueMember = "BuyerName";
                cboBuyer.DisplayMember = "BuyerName";
                cboBuyer.SelectedIndex = -1;

                this.cboBuyer.SelectedIndexChanged += new System.EventHandler(this.cboBuyer_SelectedIndexChanged);


                query = "SELECT Merchandiser FROM New_Merchandiser  order by Merchandiser";

                cbomerchandiser.DataSource = dc.selectquery(query);
                cbomerchandiser.ValueMember = "Merchandiser";
                cbomerchandiser.DisplayMember = "Merchandiser";
                cbomerchandiser.SelectedIndex = -1;




            }

            catch
            {

            }

        }


        private void btnsave_Click(object sender, EventArgs e)
        {
            if (txtDate.Text == "")
            {
                MessageBox.Show("Type Date");
                txtDate.Focus();
                return;
            }


            if (cboBuyer.Text == "")
            {
                MessageBox.Show("Select Buyer Name");
                cboBuyer.Focus();
                return;
            }

            if (txtQty.Text == "")
            {
                MessageBox.Show("Type PF Quantity");
                txtQty.Focus();
                return;
            }
            if (cbomerchandiser.Text == "")
            {
                MessageBox.Show("Select Merchandiser");
                cbomerchandiser.Focus();
                return;
            }


            if (btnsave.Text == "Save")
            {


                DialogResult YesNO = MessageBox.Show("Do you want to save ?", "confirmation !", MessageBoxButtons.YesNo);
                if (YesNO.ToString() == "Yes")
                {


                    try
                    {



                        string query = "SELECT MAX(PFID) AS MAXPFNO  FROM New_PFNO_Auto";
                        dt = dc.selectquery(query);
                        if (dt.Rows.Count > 0)
                        {
                            lngLastID = 1 + int.Parse(dt.Rows[0]["MAXPFNO"].ToString());
                        }
                        else
                        {
                            lngLastID = 1;
                        }

                        PFNO = "PF#" + lngLastID.ToString();

                        string queryAuto = "INSERT INTO New_PFNO_Auto VALUES (" + lngLastID + ",'" + PFNO + "','"
                                + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("hh:mm:ss") + "','"
                                + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "')";

                        //dc.nonselcetquery(query);


                        string queryPF = @"INSERT INTO New_PFNo(PFNo,Cr_Date,Qty,BuyerName,MainBuyerName,Ref,BuyerID,Merchandiser,
                                Description,UserID,PCName,EntryDate,EntryTime,SIGN) VALUES('" + PFNO + "','" + txtDate.Text + "','"
                                + txtQty.Text + "','" + cboBuyer.Text + "','" + txtMainBuyer.Text + "','" + TxtRef.Text + "','"
                                + IS.findBuyerid(cboBuyer.Text) + "','" + cbomerchandiser.Text + "','" + txtdescription.Text + "','"
                                + com.UserInfo.Rows[0]["UserID"].ToString() + "','" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "','"
                                + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("hh:mm:ss") + "',1)";


                        string query_main = queryAuto + queryPF;

                        if (dc.nonselcetquery(query_main))
                        {
                            MessageBox.Show("Data Save Successfully", "confirmation !");
                        }
                        else
                        {
                            MessageBox.Show("Operation failed", "confirmation !");
                        }

                        clrtxt();
                        cboPFNO.Text = PFNO;
                    }
                    catch
                    {

                    }

                }
            }

            else
            {


                query = "update   New_PFNo set Ref='" + TxtRef.Text + "',BuyerName='" + cboBuyer.Text + "',MainBuyerName='"
                        + txtMainBuyer.Text + "',BuyerID=" + IS.findBuyerid(cboBuyer.Text) + ",Qty=" + txtQty.Text + ",Merchandiser='"
                        + cbomerchandiser.Text + "',Description='" + txtdescription.Text + "',UserID= " + com.UserInfo.Rows[0]["UserID"].ToString()
                        + ", PCName='" + com.SysConfigInfo.Rows[0]["ComName"].ToString() + "',EntryDate = '"
                        + DateTime.Now.ToString("dd-MMM-yyyy") + "',EntryTime = '" + DateTime.Now.ToString("hh:mm:ss") + "' WHERE PFNo='"
                        + cboPFNO.Text + "'";

                DialogResult YesNO = MessageBox.Show("Do you want to save ?", "confirmation !", MessageBoxButtons.YesNo);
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

                    clrtxt();


                }
            }



        }


        private void btnnew_Click(object sender, EventArgs e)
        {
            clrtxt();
            cboPFNO.Enabled = true;


            //cboPFNO.Text = "";


            if (btnnew.Text == "Edit")
            {
                //this.cboPFNO.SelectedIndexChanged -= new System.EventHandler(this.cboPFNO_SelectedIndexChanged);
                btnnew.Text = "New";
                btnsave.Text = "Save";
                cboPFNO.Enabled = false;
                cboBuyer.Text = "";
                cboPFNO.DropDownStyle = ComboBoxStyle.Simple;
                txtDate.Enabled = true;
                cboPFNO.Text = "";
            }
            else
            {
                txtDate.Enabled = false;
                try
                {

                    this.cboPFNO.SelectedIndexChanged -= new System.EventHandler(this.cboPFNO_SelectedIndexChanged);

                    query = "SELECT PFNo FROM New_PFNo WHERE SIGN=1 ORDER BY CAST(SUBSTRING(PFNo,4,8) AS INTEGER)  DESC ";
                    cboPFNO.DataSource = dc.selectquery(query);
                    cboPFNO.ValueMember = "PFNo";
                    cboPFNO.DisplayMember = "PFNo";
                    cboPFNO.SelectedIndex = -1;


                    this.cboPFNO.SelectedIndexChanged += new System.EventHandler(this.cboPFNO_SelectedIndexChanged);

                }
                catch
                {
                }
                btnsave.Text = "&Update";
                btnnew.Text = "Edit";
                cboPFNO.DropDownStyle = ComboBoxStyle.DropDownList;



            }
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void clrtxt()
        {
            TxtRef.Text = "";
            txtQty.Text = "";
            cbomerchandiser.SelectedIndex = -1;
            txtdescription.Text = "";
            txtDate.Text = "";
            cboBuyer.SelectedIndex = -1;
            txtMainBuyer.Text = "";


        }


        private void cboPFNO_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPFNO.Text != "")
            {
                clrtxt();

                try
                {
                    query = "SELECT Qty,Merchandiser,Description,Cr_Date,BuyerName,Ref FROM  New_PFNo   Where PFNo='" + cboPFNO.Text + "' AND sign=1 ";
                    dt = dc.selectquery(query);
                    if (dt.Rows.Count > 0)
                    {
                        txtQty.Text = dt.Rows[0]["Qty"].ToString();
                        cbomerchandiser.Text = dt.Rows[0]["Merchandiser"].ToString();
                        txtdescription.Text = dt.Rows[0]["Description"].ToString();
                        txtDate.Text = DateTime.Parse(dt.Rows[0]["Cr_Date"].ToString()).ToShortDateString();
                        cboBuyer.Text = dt.Rows[0]["BuyerName"].ToString();
                        txtMainBuyer.Text = IS.findMainBuyer(cboBuyer.Text);
                        TxtRef.Text = dt.Rows[0]["Ref"].ToString();
                    }
                }
                catch
                {
                }
            }

        }

        private void cboBuyer_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtMainBuyer.Text = "";
            try
            {
                query = "SELECT  mainBuyerName FROM New_Buyer WHERE BuyerName='" + cboBuyer.Text + "' and SIGN=1 ORDER BY BuyerName";
                DataTable dt1 = dc.selectquery(query);
                if (dt1.Rows.Count > 0)
                {
                    txtMainBuyer.Text = dt1.Rows[0]["mainBuyerName"].ToString();
                }
            }
            catch
            {
            }
        }



        private void txtDate_Leave(object sender, EventArgs e)
        {
            IS.txtDate(sender, e);

        }
        public void keyDownNext(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                this.SelectNextControl(this.ActiveControl, true, true, true, true);
            }
        }
        private void txtDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }

        private void txtMainBuyer_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }

        private void TxtRef_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }

        private void txtdescription_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }

        private void cboBuyer_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);

        }

        private void cbomerchandiser_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.keyDownNext(sender, e);
        }


    }
}
