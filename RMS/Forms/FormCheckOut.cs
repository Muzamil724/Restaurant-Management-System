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
    public partial class FormCheckOut : SampleAdd
    {
        public FormCheckOut()
        {
            InitializeComponent();

        }

        private void btnclse_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public double amt;
        public int MainID = 0;

        private void txtbxPaymentReceived_TextChanged(object sender, EventArgs e)
        {
            double amt = 0;
            double receipt = 0;
            double change = 0;

            double.TryParse(txtbxBillAmount.Text, out amt);
            double.TryParse(txtbxPaymentReceived.Text, out receipt);

            change = Math.Abs(amt - receipt); // convert positive or negative to always positive

            txtbxChange.Text=change.ToString();
        }

        public override void btnSave_Click(object sender, EventArgs e)
        {
            string qry = @"Update tbleMain set total = @total, recieved = @rec, change = @change,
                                status = 'Paid' where MainID = @id";

            Hashtable ht = new Hashtable();
            ht.Add("@id", MainID);
            ht.Add("@total", txtbxBillAmount.Text);
            ht.Add("@rec", txtbxPaymentReceived.Text);
            ht.Add("@change", txtbxChange.Text);

            if (MainClass.SQL(qry, ht) > 0)
            {
                MessageBox.Show("Saved Successfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void FormCheckOut_Load(object sender, EventArgs e)
        {
            txtbxBillAmount.Text=amt.ToString();

        }
    }
}
