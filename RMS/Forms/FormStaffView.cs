using RMS.Forms.Reports;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RMS.Forms
{
    public partial class FormStaffView : SampleView
    {
        public FormStaffView()
        {
            InitializeComponent();
        }

        private void FormStaffView_Load(object sender, EventArgs e)
        {
            GetData();
        }

        public void GetData()
        {
            string qry = "Select * From staff where sName like '%" + txtbxSearch.Text + "%' ";
            ListBox lb = new ListBox();
            lb.Items.Add(dgvId);
            lb.Items.Add(dgvName);
            lb.Items.Add(dgvPhone);
            lb.Items.Add(dgvRole);

            MainClass.LoadData(qry, dgvStaff, lb);
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            FormStaffAdd frm = new  FormStaffAdd();
            frm.ShowDialog();
            GetData();
        }

        public override void txtbxSearch_TextChanged(object sender, EventArgs e)
        {
            GetData();

        }


        private void dgvStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvStaff.CurrentCell.OwningColumn.Name == "dgvedit")
            {
                FormStaffAdd frm = new FormStaffAdd();
                frm.id = Convert.ToInt32(dgvStaff.CurrentRow.Cells["dgvid"].Value);
                frm.txtbxName.Text = Convert.ToString(dgvStaff.CurrentRow.Cells["dgvname"].Value);
                frm.txtbxPhone.Text = Convert.ToString(dgvStaff.CurrentRow.Cells["dgvPhone"].Value);
                frm.cbRole.Text = Convert.ToString(dgvStaff.CurrentRow.Cells["dgvRole"].Value);

                frm.ShowDialog();
                GetData();
            }

            if (dgvStaff.CurrentCell.OwningColumn.Name == "dgvdel")
            {
                //need to confirm before delete


                if (MessageBox.Show("Are you sure you want to delete", "", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    int id = Convert.ToInt32(dgvStaff.CurrentRow.Cells["dgvid"].Value);
                    string qry = "Delete from staff where staffID= " + id + "";
                    Hashtable ht = new Hashtable();
                    MainClass.SQL(qry, ht);

                    MessageBox.Show("Deleted Successfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GetData();
                }


            }
        }
    }
}
