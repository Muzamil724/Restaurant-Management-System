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
    public partial class FormProducts : SampleView
    {
        public FormProducts()
        {
            InitializeComponent();
        }

        private void FormProducts_Load(object sender, EventArgs e)
        {
            GetData();
        }

        public void GetData()
        {
            string qry = "select pID,pName,pPrice,CategoryID,c.catName from products p inner join category c on c.catID = p.CategoryID where pName like '%" + txtbxSearch.Text + "%'";
            ListBox lb = new ListBox();
            lb.Items.Add(dgvId);
            lb.Items.Add(dgvName);
            lb.Items.Add(dgvPrice);
            lb.Items.Add(dgvcatID);
            lb.Items.Add(dgvcat);

            MainClass.LoadData(qry, dgvProduct, lb);
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            FormProductAdd frm = new FormProductAdd();
            frm.ShowDialog();
            GetData();
        }

        public override void txtbxSearch_TextChanged(object sender, EventArgs e)
        {
            GetData();

        }

        private void dgvCtgr_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure the clicked cell and row are valid
            if (dgvProduct.CurrentCell != null && dgvProduct.CurrentRow != null)
            {
                // Handle Edit
                if (dgvProduct.CurrentCell.OwningColumn?.Name == "dgvedit")
                {
                    try
                    {
                        // Retrieve values safely
                        int id = Convert.ToInt32(dgvProduct.CurrentRow.Cells["dgvid"].Value);
                        int cID = Convert.ToInt32(dgvProduct.CurrentRow.Cells["dgvcatId"].Value);

                        // Open the edit form
                        FormProductAdd frm = new FormProductAdd
                        {
                            id = id,
                            cID = cID
                        };

                        frm.ShowDialog();
                        GetData(); // Refresh the data after editing
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Handle Delete
                if (dgvProduct.CurrentCell.OwningColumn?.Name == "dgvdel")
                {
                    try
                    {
                        // Confirm before delete
                        if (MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete",
                            MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            int id = Convert.ToInt32(dgvProduct.CurrentRow.Cells["dgvid"].Value);

                            // Use parameterized query
                            string qry = "DELETE FROM products WHERE pID = @id";
                            Hashtable ht = new Hashtable
                    {
                        { "@id", id }
                    };

                            MainClass.SQL(qry, ht);

                            MessageBox.Show("Deleted successfully.", "Deleted",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            GetData(); // Refresh the data after deletion
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

    }
}
