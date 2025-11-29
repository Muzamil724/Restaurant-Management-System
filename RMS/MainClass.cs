using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RMS
{
    class MainClass
    {
        public static readonly string con_string = @"Data Source=DESKTOP-P5V0PGC\SQLEXPRESS;Initial Catalog=RMS;Integrated Security=True;TrustServerCertificate=True";
        public static SqlConnection con = new SqlConnection(con_string);

        //public static readonly string con_string = @"Data Source=(localdb)\localhost;Initial Catalog = RMS; User ID = sa; Password=Admin@123";
        //public static SqlConnection con = new SqlConnection(con_string);

        //Method For CRUD operation

        public static int SQL(string qry, Hashtable ht)
        {
            int res = 0;

            try
            {
                SqlCommand cmd = new SqlCommand(qry, con);
                cmd.CommandType = CommandType.Text;

                foreach (DictionaryEntry item in ht) 
                {
                    cmd.Parameters.AddWithValue(item.Key.ToString(), item.Value);
                }  
                if (con.State== ConnectionState.Closed) { con.Open(); }
                res = cmd.ExecuteNonQuery();
                if (con.State == ConnectionState.Open) { con.Close(); }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                con.Close();
                
            }

            return res;
        }

        //For loading data from data base

        public static void LoadData(String qry , System.Windows.Forms.DataGridView gv, ListBox lb)
        {
            //Serial number in gridveiw
            gv.CellFormatting += new DataGridViewCellFormattingEventHandler(gv_CellFormatting);

            try
            {
                SqlCommand cmd = new SqlCommand(qry, con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                for (int i = 0; i < lb.Items.Count; i++)
                {
                    string colName1 = ((DataGridViewColumn)lb.Items[i]).Name;
                    gv.Columns[colName1].DataPropertyName = dt.Columns[i].ToString();
                }

                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                con.Close();

            }
        }

        private static void gv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridViewRow gv = (DataGridViewRow)sender;
            int count = 0;

            foreach (System.Windows.Forms.DataGridViewRow row in gv.Rows) 
            { 
                count++;
                row.Cells[0].Value = count;
            
            }
        }

        //For Combo Box Fill
        public static void CBFill (string qry, ComboBox cb)
        {
            SqlCommand cmd = new SqlCommand(qry, con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cb.DisplayMember = "Name";
            cb.ValueMember = "id";
            cb.DataSource = dt;
            cb.SelectedIndex = -1;
        }
    }

}
    