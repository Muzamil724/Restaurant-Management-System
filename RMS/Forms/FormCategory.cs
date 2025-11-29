using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace RMS.Forms
{
    public partial class FormCategory : SampleView
    {
        public FormCategory()
        {
            InitializeComponent();
        }

        public void GetData()
        {
            string qry = "Select * From category where catName like '%" + txtbxSearch.Text + "%' ";
            ListBox lb = new ListBox();
            lb.Items.Add(dgvId);
            lb.Items.Add(dgvName);

            MainClass.LoadData(qry, dgvCtgr, lb);
        }

        private void FormCategory_Load(object sender, EventArgs e)
        {
            GetData();
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            formCategoryAdd frm = new formCategoryAdd();
            frm.ShowDialog();
            GetData();
        }

        public override void txtbxSearch_TextChanged(object sender, EventArgs e)
        {
            GetData();

        }


        private void dgvCtgr_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dgvCtgr.CurrentCell.OwningColumn.Name =="dgvedit")
            {
                formCategoryAdd frm = new formCategoryAdd();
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
                    string qry = "Delete from category where catID= " + id + "";
                    Hashtable ht = new Hashtable();
                    MainClass.SQL(qry, ht);

                    MessageBox.Show("Deleted Successfully","", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GetData();
                }
                

            }
        }

       

    }
}
