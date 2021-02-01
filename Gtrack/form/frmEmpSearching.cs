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
    public partial class frmEmpSearching : Form
    {

        Gtrack.conn.Mssqlconnect dc = new conn.Mssqlconnect();
        Gtrack.Extra.call com = new Extra.call();
        Gtrack.form.Find IS = new Find();
        string query;
        string search;

        DataTable dt = null;

        public frmEmpSearching()
        {
            InitializeComponent();
        }

        private void frmEmpSearching_Load(object sender, EventArgs e)
        {

            try
            {
                this.cbosubdept.SelectedIndexChanged -= new System.EventHandler(this.cbosubdept_SelectedIndexChanged);
                this.cmbdept.SelectedIndexChanged -= new System.EventHandler(this.cmbdept_SelectedIndexChanged);
                 
                string squery = "SELECT CompID,CompName FROM Company_Information ORDER BY compid ";

                cbocompany.DataSource = dc.selectquery(squery);
                cbocompany.ValueMember = "CompID";
                cbocompany.DisplayMember = "CompName";
                cbocompany.SelectedIndex = -1;
                this.cbocompany.SelectedIndexChanged += new System.EventHandler(this.cbocompany_SelectedIndexChanged);
                
               

            }

            catch
            {

            }

        }

        private void cbocompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.cmbdept.SelectedIndexChanged -= new System.EventHandler(this.cmbdept_SelectedIndexChanged);

            IS.findDept(cmbdept, cbocompany.SelectedValue.ToString());

            cbosubdept.SelectedIndex = -1;
            this.cmbdept.SelectedIndexChanged += new System.EventHandler(this.cmbdept_SelectedIndexChanged);

        }


        private void cmbdept_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {
               
                this.cbosubdept.SelectedIndexChanged -= new System.EventHandler(this.cbosubdept_SelectedIndexChanged);
                string query = "SELECT Distinct A.SubDeptName FROM Sub_Dept_Name AS A Inner join Dept_Name As B On A.CompID=B.CompID And A.DeptName=B.DeptName Where A.CompID='" + cbocompany.SelectedValue + "' And A.Status=0 And A.DeptName='" + cmbdept.SelectedValue + "'";
                cbosubdept.DataSource = dc.selectquery(query);
                cbosubdept.ValueMember = "SubDeptName";
                cbosubdept.DisplayMember = "SubDeptName";
                cbosubdept.SelectedIndex = -1;
                //this.cbosubdept.SelectedIndexChanged += new System.EventHandler(this.cmbdesg_SelectedIndexChanged);
            }

            catch
            {
            }

        }

        private void txtempcode_TextChanged(object sender, EventArgs e)
        {
            if (cbocompany.Text == "")
            {
                MessageBox.Show("select Company Name");
                cbocompany.Focus();
                return;
            }
            try
            {
                listView1.Items.Clear();
                //string query = "select * from View_File_Details_USER Where File_No Like ('" + txtitemname.Text + "%') AND UserId='" + Gtrack.Extra.call.UserInfo.Rows[0]["UserID"].ToString() + "' AND dbo.View_File_Details_USER.CompId='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                string query = "select EmpCode, EMPName,Department,Section From InfoEmp Where EmpCode like ('" + txtempcode.Text + "%') and ComPID='" + cbocompany.SelectedValue + "' and mleft=0 Order by EmpCode  ";
                dt = dc.selectquery(query);
                int a = dt.Rows.Count;
                for (int i = 0; i <= a - 1; i++)
                {
                    ListViewItem lvwFA1er = new ListViewItem(Convert.ToString(i + 1));
                    lvwFA1er.SubItems.Add(dt.Rows[i]["EmpCode"].ToString());
                    lvwFA1er.SubItems.Add(dt.Rows[i]["EMPName"].ToString());
                    lvwFA1er.SubItems.Add(dt.Rows[i]["Department"].ToString());
                    lvwFA1er.SubItems.Add(dt.Rows[i]["Section"].ToString());
                    listView1.Items.Add(lvwFA1er);

                }
            }

            catch
            {
            }

        }

      

      

        private void btnfind_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
             
            try
            {
                if (cmbdept.Text == "" && cbosubdept.Text=="")
                {


                    search = "select EmpCode, EMPName,Department,Section From InfoEmp Where ComPID='" + cbocompany.SelectedValue + "' and mleft=0 Order by Department,Section,EmpCode ";
                dt = dc.selectquery(search);
                }
                else if (cmbdept.Text != "" && cbosubdept.Text == "")
                {
                    search = "select EmpCode, EMPName,Department,Section From InfoEmp Where ComPID='" + cbocompany.SelectedValue + "' And Department ='" + cmbdept.SelectedValue + "' and mleft=0 Order by Department,Section,EmpCode ";
                dt = dc.selectquery(search);
                }
                else if (cmbdept.Text != "" && cbosubdept.Text != "")
                {
                    search = "select EmpCode, EMPName,Department,Section From InfoEmp Where ComPID='" + cbocompany.SelectedValue + "' And Department ='" + cmbdept.SelectedValue + "' AND Section='" + cbosubdept.SelectedValue + "' and mleft=0 Order by Department,Section,EmpCode ";
                    dt = dc.selectquery(search);
                }
                int a = dt.Rows.Count;
                for (int i = 0; i <= a - 1; i++)
                {
                    ListViewItem lvwFA1er = new ListViewItem(Convert.ToString(i + 1));

                    lvwFA1er.SubItems.Add(dt.Rows[i]["EmpCode"].ToString());
                    lvwFA1er.SubItems.Add(dt.Rows[i]["EMPName"].ToString());
                    lvwFA1er.SubItems.Add(dt.Rows[i]["Department"].ToString());
                    lvwFA1er.SubItems.Add(dt.Rows[i]["Section"].ToString());
                    //lvwFA1er.SubItems.Add(dt.Rows[i]["DeptName"].ToString());

                    listView1.Items.Add(lvwFA1er);

                }
                
            }
            catch
            {
            }
        
        }


        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbosubdept_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtname_Leave(object sender, EventArgs e)
        {
           
        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {
            if (cbocompany.Text == "")
            {
                MessageBox.Show("select Company Name");
                cbocompany.Focus();
                return;
            }
            try
            {
                listView1.Items.Clear();
                //string query = "select * from View_File_Details_USER Where File_No Like ('" + txtitemname.Text + "%') AND UserId='" + Gtrack.Extra.call.UserInfo.Rows[0]["UserID"].ToString() + "' AND dbo.View_File_Details_USER.CompId='" + com.CompanyInfo.Rows[0]["CompID"].ToString() + "' ";
                string query = "select EmpCode, EMPName,Department,Section From InfoEmp Where EMPName like ('" + txtname.Text + "%') and ComPID='" + cbocompany.SelectedValue + "' and mleft=0 Order by EmpCode  ";
                dt = dc.selectquery(query);
                int a = dt.Rows.Count;
                for (int i = 0; i <= a - 1; i++)
                {
                    ListViewItem lvwFA1er = new ListViewItem(Convert.ToString(i + 1));
                    lvwFA1er.SubItems.Add(dt.Rows[i]["EmpCode"].ToString());
                    lvwFA1er.SubItems.Add(dt.Rows[i]["EMPName"].ToString());
                    lvwFA1er.SubItems.Add(dt.Rows[i]["Department"].ToString());
                    lvwFA1er.SubItems.Add(dt.Rows[i]["Section"].ToString());
                    listView1.Items.Add(lvwFA1er);

                }
            }

            catch
            {
            }

        }

      
    }
}
