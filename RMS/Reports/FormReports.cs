using RMS.Forms.Reports;
using RMS.Reports;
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

namespace RMS.Forms
{
    public partial class FormReports : Form
    {
        public FormReports()
        {
            InitializeComponent();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            string qry = @"select * from products ";

            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            MainClass.con.Open();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            MainClass.con.Close();
            FormPrint frm = new FormPrint();
            rptMenu cr = new rptMenu();

            cr.SetDatabaseLogon("sa", "Admin@123");
            cr.SetDataSource(dt);
            frm.crystalReportViewer1.ReportSource = cr;
            frm.crystalReportViewer1.Refresh();
            frm.Show();

        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            string qry = @"select * from staff ";

            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            MainClass.con.Open();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            MainClass.con.Close();
            FormPrint frm = new FormPrint();
            rptStaff cr = new rptStaff();

            cr.SetDatabaseLogon("sa", "Admin@123");
            cr.SetDataSource(dt);
            frm.crystalReportViewer1.ReportSource = cr;
            frm.crystalReportViewer1.Refresh();
            frm.Show();
        }

        private void btnSaleCtgr_Click(object sender, EventArgs e)
        {
            FormSalebyCategory frm = new FormSalebyCategory();
            frm.ShowDialog();
        }
    }
}
