using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Data;
using System.Configuration;

namespace Gtrack.conn
{
    class Mssqlconnect
    {
        public SqlDataAdapter adp;
        public  static string Connectionstring;
        public static SqlConnection conn;


        
        public  Mssqlconnect()
    
        {
        }
        public static bool sqlconnectopen()
        {
           
                    try
                    {

                        string ServerType = ConfigurationManager.AppSettings["ServerType"].ToString();
                        string Server = ConfigurationManager.AppSettings["Server"].ToString();
                        string Database = ConfigurationManager.AppSettings["Database"].ToString();
                        string User = ConfigurationManager.AppSettings["User"].ToString();
                        string Password = ConfigurationManager.AppSettings["Password"].ToString();


                        //string serverName = Gtrack.Properties.Settings.Default.ServerName;
                        //string DBName = Gtrack.Extra.call.DatabaseName;
                        // Connectionstring = "Data Source=soft07;Initial Catalog=Gtrack;User ID=sa;Password=SOFT2ooo;connection timeout=120";
                        //Connectionstring = "Data Source=" + serverName + "\\;Initial Catalog=" + DBName + ";User ID=sa;Password=admin$123;connection timeout=60";

                        Connectionstring = "Data Source=" + Server + "\\;Initial Catalog=" + Database + ";User ID=sa;Password=SOFT2ooo;connection timeout=60";
                        conn = new SqlConnection(Connectionstring);
                        conn.Open();
                        return true;
                    }
                    catch
                    {
                        return false;
                    }

                        //catch (SqlException ex)
                        //{
                        //    MessageBox.Show(GetErrorMessage(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        //    return false;
                        //}

        }
     
        public DataTable selectquery(string sql)
        {
            DataTable dt = new DataTable();
            if (conn.State == ConnectionState.Closed || conn.State == ConnectionState.Broken)
            {
                conn.Open();
            }

            try
            {
                adp = new SqlDataAdapter(sql, conn);
                adp.Fill(dt);

            }

            catch (Exception ex)
            {

                MessageBox.Show("SQL : " + sql + "Database Error : " + ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // MessageBox.Show("Database Error : " + "Operation Failed !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }


        public DataSet selectqueryds(string sql)
        {
            DataSet ds = new DataSet();
            if (conn.State == ConnectionState.Closed || conn.State == ConnectionState.Broken)
            {
                conn.Open();
            }
            try
            {
                adp = new SqlDataAdapter(sql, conn);
                adp.Fill(ds);
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL : " + sql + "Database Error : " + ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            return ds;
        }

        public bool nonselcetquery(string sql)
        {

            SqlCommand cmd = null;
            if (conn.State == ConnectionState.Closed || conn.State == ConnectionState.Broken)
            {
                conn.Open();
            }
            try
            {

                cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL : " + sql + "Database Error : " + ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            //return cmd.ExecuteNonQuery();
        }

    }

}
