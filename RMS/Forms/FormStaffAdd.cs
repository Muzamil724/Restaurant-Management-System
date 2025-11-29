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

namespace RMS.Forms.Reports
{
    public partial class FormStaffAdd : SampleAdd
    {
        public FormStaffAdd()
        {
            InitializeComponent();
        }

        public int id = 0;

        private void FormStaffAdd_Load(object sender, EventArgs e)
        {

        }

        public override void btnSave_Click(object sender, EventArgs e)
        {
            string qry = "";

            if (id == 0)
            {
                qry = "Insert into staff  Values (@Name, @phone, @role)";
            }
            else
            {
                qry = "Update staff Set sName = @Name, sPhone = @phone, sRole = @role  where staffID = @id";
            }

            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@Name", txtbxName.Text); 
            ht.Add("@phone", txtbxPhone.Text);
            ht.Add("@role", cbRole.Text);

            if (MainClass.SQL(qry, ht) > 0)
            {
                MessageBox.Show("Saved successfully...");
                id = 0;
                txtbxName.Text = "";
                txtbxPhone.Text = "";
                cbRole.SelectedIndex = -1;
                txtbxName.Focus();
            }
        }
    }
}
