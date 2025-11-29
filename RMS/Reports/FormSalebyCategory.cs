using RMS.Forms.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RMS.Reports
{
    public partial class FormSalebyCategory : Form
    {
        public FormSalebyCategory()
        {
            InitializeComponent();
        }

        private void btnRprt_Click(object sender, EventArgs e)
        {
            string qry = @"select * from tbleMain m
                          inner join tblDetails d on m.MainID = d.MainID
                          inner join products p on p.pID = d.proID
                          inner join category c on c.catID = p.CategoryID
                          where m.aDate between @sdate and @edate ";

            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@sdate", Convert.ToDateTime(sDate.Value).Date);
            cmd.Parameters.AddWithValue("@edate", Convert.ToDateTime(eDate.Value).Date);
            MainClass.con.Open();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            MainClass.con.Close();
            FormPrint frm = new FormPrint();
            rptSalebyCtgry cr = new rptSalebyCtgry();

            cr.SetDatabaseLogon("sa", "Admin@123");
            cr.SetDataSource(dt);
            frm.crystalReportViewer1.ReportSource = cr;
            frm.crystalReportViewer1.Refresh();
            frm.Show();
        }
    }
}
