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
    public partial class FormTable : SampleView
    {
        public FormTable()
        {
            InitializeComponent();
        }

        private void FormTable_Load(object sender, EventArgs e)
        {
            GetData();
        }

        public void GetData()
        {
            string qry = "Select * From tables where tname like '%" + txtbxSearch.Text + "%' ";
            ListBox lb = new ListBox();
            lb.Items.Add(dgvId);
            lb.Items.Add(dgvName);

            MainClass.LoadData(qry, dgvCtgr, lb);
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            FormTableAdd frm = new FormTableAdd();
            frm.ShowDialog();
            GetData();
        }

        public override void txtbxSearch_TextChanged(object sender, EventArgs e)
        {
            GetData();

        }


        private void dgvCtgr_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCtgr.CurrentCell.OwningColumn.Name == "dgvedit")
            {
                FormTableAdd frm = new FormTableAdd();
                frm.id = Convert.ToInt32(dgvCtgr.CurrentRow.Cells["dgvid"].Value);
                frm.txtbxName.Text = Convert.ToString(dgvCtgr.CurrentRow.Cells["dgvname"].Value);
                frm.ShowDialog();
                GetData();
            }

            if (dgvCtgr.CurrentCell.OwningColumn.Name == "dgvdel")
            {
                //need to confirm before delete


                if (MessageBox.Show("Are you sure you want to delete", "", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    int id = Convert.ToInt32(dgvCtgr.CurrentRow.Cells["dgvid"].Value);
                    string qry = "Delete from tables where tID= " + id + "";
                    Hashtable ht = new Hashtable();
                    MainClass.SQL(qry, ht);

                    MessageBox.Show("Deleted Successfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GetData();
                }
            }
        }
    }

}