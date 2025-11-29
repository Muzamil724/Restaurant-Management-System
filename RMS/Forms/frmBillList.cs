using RMS.Forms.Reports;
using RMS.Reports;
using System;
using System.Collections;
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
    public partial class frmBillList : SampleAdd
    {
        public frmBillList()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmBillList_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        public int MainID = 0;

        private void LoadData()
        {
            string qry = @"Select MainID, TableName, orderType, status, total from tbleMain 
                               where status <> 'Pending'";
            ListBox lb = new ListBox();
            lb.Items.Add(dgvId);
            lb.Items.Add(dgvtable);
            lb.Items.Add(dgvType);
            lb.Items.Add(dgvStatus);
            lb.Items.Add(dgvTotal);

            MainClass.LoadData(qry, dgvBillList, lb);
        }

        private void dgvBillList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            
        }

        private void dgvBillList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvBillList.CurrentCell.OwningColumn.Name == "dgvedit")
            {
                MainID = Convert.ToInt32(dgvBillList.CurrentRow.Cells["dgvId"].Value);
                this.Close();
                    
            }

            if (dgvBillList.CurrentCell.OwningColumn.Name == "dgvdel")
            {
                MainID = Convert.ToInt32(dgvBillList.CurrentRow.Cells["dgvId"].Value);

                string qry = @"Select * from tbleMain m inner join
                            tblDetails d on d.MainID = m.MainID 
                            inner join products p on p.PID = d.ProID 
                            where m.MainID = " + MainID + "";

                SqlCommand cmd = new SqlCommand(qry, MainClass.con);
                MainClass.con.Open();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                MainClass.con.Close();
                FormPrint frm =new FormPrint();
                rptBill cr = new rptBill();

                cr.SetDatabaseLogon("sa", "Admin@123");
                cr.SetDataSource(dt);
                frm.crystalReportViewer1.ReportSource= cr;
                frm.crystalReportViewer1.Refresh();
                frm.Show();
                


            }

        }

    }
}
