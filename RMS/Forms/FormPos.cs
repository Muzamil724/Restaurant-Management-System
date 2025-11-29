using RMS.CstmCntrls;
using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RMS.Forms
{
    public partial class FormPos : Form
    {
        private Button previousButton = null;
        private Color originalBtnclsColor;
        private Color originalButtonBackColor;
        private Color originalButtonForeColor;
        private Font originalButtonFont;


        public FormPos()
        {
            InitializeComponent();

            // Initialize originalBtnclsColor with the current color of btncls
            originalBtnclsColor = btncls.BackColor;


            // Set up event handlers
            btncls.Click += btncls_Click;
            btncls.MouseEnter += Btncls_MouseEnter;
            btncls.MouseLeave += Btncls_MouseLeave;
        }

        

        public int MainID = 0;
        public string OrderType="";
        public int driverID = 0;
        public string customerPhone = "";
        public string customerName = "";
        public int detailID;

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
            ResetPreviousButton();
           
        }
        // Reset the previously activated button to its original state

        private void ResetPreviousButton()
        {
            if (previousButton != null)
            {
                previousButton.BackColor = originalButtonBackColor;
                previousButton.ForeColor = originalButtonForeColor;
                previousButton.Font = originalButtonFont;
                previousButton = null;
            }
        }


        private void Btncls_MouseEnter(object sender, EventArgs e)
        {
            btncls.BackColor = Color.FromArgb(209, 26, 42); // Change to RGB(209, 26, 42)
        }

        private void Btncls_MouseLeave(object sender, EventArgs e)
        {
            btncls.BackColor = originalBtnclsColor; // Reset to original color
        }

        private void FormPos_Load(object sender, EventArgs e)
        {
            dgvPrdct.BorderStyle = BorderStyle.FixedSingle;
            AddCategory();

            ProductPanel.Controls.Clear();
            LoadProducts();

        }

        private void AddCategory()
        {
            try
            {
                string qry = "Select * from Category";
                SqlCommand cmd = new SqlCommand(qry, MainClass.con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        Button b = new Button
                        {
                            BackColor = Color.IndianRed,
                            ForeColor = Color.White,
                            Size = new Size(148, 46),
                            Text = row["catName"].ToString()
                        };

                        b.Click += b_Click;
                        categoryPanel.Controls.Add(b);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load categories. Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void b_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            
            foreach (var item in ProductPanel.Controls)
            {
                var pro = (ucProduct)item;
                pro.Visible = pro.PCategory.ToLower().Contains(b.Text.Trim().ToLower());
            }
        }

        private void AddItems(string id, string proID, string name, string cat, string price, Image pimage)
        {
            var w = new ucProduct()
            {
                PName = name,
                PPrice = price,
                PCategory = cat,
                PImage = pimage,
                id = Convert.ToInt32(proID)
            };

            ProductPanel.Controls.Add(w);

            w.onSelect += (ss, ee) =>
            {
                var wdg = (ucProduct)ss;

                foreach (System.Windows.Forms.DataGridViewRow item in dgvPrdct.Rows)
                {
                    //this will check it product alrady there then a one to quantity and update price
                    if (Convert.ToInt32(item.Cells["dgvproID"].Value) == wdg.id)
                    {
                        item.Cells["dgvQty"].Value = int.Parse(item.Cells["dgvQty"].Value.ToString()) + 1 ;
                        item.Cells["dgvAmount"].Value = int.Parse(item.Cells["dgvQty"].Value.ToString()) *
                                                        double.Parse(item.Cells["dgvPrice"].Value.ToString());
                        return;
                    }
                }
                // This line add new Product
                dgvPrdct.Rows.Add(new object[] {0, 0, wdg.id, wdg.PName, 1, wdg.PPrice, wdg.PPrice });
                GetTotal();
            };
        }

        //Getting product from Database

        private void LoadProducts()
        {
            string qry = "Select * from products inner join category on catID = CategoryID";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow item in dt.Rows)
            {
                Image productImage = Properties.Resources.DefaultImage; // Set default image
                if (item["pImage"] != DBNull.Value)
                {
                    try
                    {
                        Byte[] imageArray = (byte[])item["pImage"];
                        productImage = Image.FromStream(new MemoryStream(imageArray));
                    }
                    catch
                    {
                        // Log or handle invalid image
                    }
                }

                AddItems("0", item["pID"].ToString(), item["pName"].ToString(), item["catName"].ToString(),
                    item["pPrice"].ToString(), productImage);
            }
        }




        private void dgvPrdct_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 0) // Assuming Serial Number is the first column
            {
                e.Value = e.RowIndex + 1;
            }
        }


        private void GetTotal()
        {
            double tot = 0;
            lblTot.Text = "";
            foreach (System.Windows.Forms.DataGridViewRow item in dgvPrdct.Rows)
            {
                tot += double.Parse(item.Cells["dgvAmount"].Value.ToString());
            }

            lblTot.Text = tot.ToString("N2");
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            lblOrderType.Text = "";
            lblTable.Text = "";
            lblTable.Visible = false;
            dgvPrdct.Rows.Clear();
            MainID = 0;
            lblTot.Text = "0.00";
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            lblOrderType.Text = "Delivery";
            lblTable.Text = "";
            lblTable.Visible = false;
            OrderType = "Delivery";

            frmAddCustomer frm = new frmAddCustomer();
            frm.mainID = MainID;
            frm.orderType = OrderType;
            frm.ShowDialog();

            if (frm.txtbxName.Text != "") //as take away did not have driver info 
            {
                driverID = frm.driverID;
                lbDriverName.Text = "Customer Name: " + frm.txtbxName.Text + " Phone: " + frm.txtbxPhone.Text + " Driver: " + frm.cbDriver.Text;
                lbDriverName.Visible = true;
                customerName = frm.txtbxName.Text;
                customerPhone = frm.txtbxPhone.Text;

            }

        }

        private void btnTakeAway_Click(object sender, EventArgs e)
        {
            lblTable.Text = "";
            lblTable.Visible = false;
            OrderType = "Take Away";
            lblOrderType.Text = OrderType;


            frmAddCustomer frm = new frmAddCustomer();
            frm.mainID = MainID;
            frm.orderType= OrderType;
            frm.ShowDialog();

            if (frm.txtbxName.Text != "") //as take away did not have driver info 
            {
                driverID= frm.driverID;
                lbDriverName.Text = "Customer Name: " + frm.txtbxName.Text + " Phone: " + frm.txtbxPhone.Text;
                lbDriverName.Visible = true;
                customerName = frm.txtbxName.Text;
                customerPhone = frm.txtbxPhone.Text;

            }
        }

        private void btnDineIn_Click(object sender, EventArgs e)
        {
            lblOrderType.Text = OrderType;
            OrderType = "Dine In";
            lbDriverName.Visible = false;
            FormTableSelect frm = new FormTableSelect();
            frm.ShowDialog();
            if (frm.TableName != "")
            {
                lblTable.Text = frm.TableName;
                lblTable.Visible = true;

            }
            else
            {
                lblTable.Text = "";
                lblTable.Visible = false;
            }
        }

        private void btnAllCtgr_Click(object sender, EventArgs e)
        {
            txtbxSearch.Text = "1";
            txtbxSearch.Text = "";
        }

        private void txtbxSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtbxSearch.Text.Trim().ToLower();
            foreach (var item in ProductPanel.Controls)
            {
                if (item is ucProduct pro)
                {
                    pro.Visible = pro.PName.ToLower().Contains(searchText) ||
                                  pro.PCategory.ToLower().Contains(searchText) ||
                                  pro.PPrice.ToLower().Contains(searchText);
                }
            }
        }

        private void btnKot_Click(object sender, EventArgs e)
        {
            string qry1 = "";   // Main Table query
            string qry2 = "";   // Detail Table query

            try
            {
                // Begin transaction
                using (SqlConnection con = new SqlConnection(MainClass.con_string))
                {
                    con.Open();
                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        // Insert or Update Main Table
                        if (MainID == 0) // Insert
                        {
                            qry1 = @"Insert into tbleMain (aDate, aTime, TableName, status, orderType, total, recieved, change, driverID, CustName, CustPhone) 
                             Values (@aDate, @aTime, @TableName, @status, @orderType, @total, @recieved, @change, @driverID, @CustName, @CustPhone);
                             SELECT SCOPE_IDENTITY();";
                        }
                        else // Update
                        {
                            qry1 = @"Update tbleMain 
                             Set status = @status, total = @total, recieved = @recieved, change = @change 
                             Where MainID = @ID";
                        }

                        using (SqlCommand cmd = new SqlCommand(qry1, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ID", MainID);
                            cmd.Parameters.AddWithValue("@aDate", DateTime.Now.Date);
                            cmd.Parameters.AddWithValue("@aTime", DateTime.Now.ToShortTimeString());
                            cmd.Parameters.AddWithValue("@TableName", lblTable.Text);
                            cmd.Parameters.AddWithValue("@status", "Pending");
                            cmd.Parameters.AddWithValue("@orderType", OrderType);
                            cmd.Parameters.AddWithValue("@total", Convert.ToDouble(lblTot.Text));
                            cmd.Parameters.AddWithValue("@recieved", 0.0);
                            cmd.Parameters.AddWithValue("@change", 0.0);
                            cmd.Parameters.AddWithValue("@driverID", driverID);
                            cmd.Parameters.AddWithValue("@CustName", customerName);
                            cmd.Parameters.AddWithValue("@CustPhone", customerPhone);


                            if (MainID == 0)
                            {
                                MainID = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                            else
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Insert or Update Detail Table
                        foreach (System.Windows.Forms.DataGridViewRow row in dgvPrdct.Rows)
                        {
                            int detailID = Convert.ToInt32(row.Cells["dgvid"].Value);
                            if (detailID == 0) // Insert
                            {
                                qry2 = @"Insert into tblDetails (MainID, proID, qty, price, amount) 
                                 Values (@MainID, @proID, @qty, @price, @amount)";
                            }
                            else // Update
                            {
                                qry2 = @"Update tblDetails 
                                 Set proID = @proID, qty = @qty, price = @price, amount = @amount 
                                 Where DetailID = @ID";
                            }

                            using (SqlCommand cmd2 = new SqlCommand(qry2, con, transaction))
                            {
                                cmd2.Parameters.AddWithValue("@ID", detailID);
                                cmd2.Parameters.AddWithValue("@MainID", MainID);
                                cmd2.Parameters.AddWithValue("@proID", Convert.ToInt32(row.Cells["dgvproID"].Value));
                                cmd2.Parameters.AddWithValue("@qty", Convert.ToInt32(row.Cells["dgvQty"].Value));
                                cmd2.Parameters.AddWithValue("@price", Convert.ToDouble(row.Cells["dgvPrice"].Value));
                                cmd2.Parameters.AddWithValue("@amount", Convert.ToDouble(row.Cells["dgvAmount"].Value));

                                cmd2.ExecuteNonQuery();
                            }
                        }
                        
                        // Commit transaction
                        transaction.Commit();

                        // Reset UI
                        MessageBox.Show("Saved Successfully...", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ResetForm()
        {
            MainID = 0;
            detailID = 0;
            dgvPrdct.Rows.Clear();
            lblTable.Text = "";
            lblTable.Visible = false;
            lblTot.Text = "0.00";
            lblOrderType.Text = "";
            lbDriverName.Text= "";

        }

        public int id = 0;

        private void btnBillList_Click(object sender, EventArgs e)
        {
            frmBillList frm = new frmBillList();
            frm.ShowDialog();

            if (frm.MainID >0)
            {
                id= frm.MainID;
                MainID = frm.MainID;
                LoadEntries();
            }
        }

        private void LoadEntries()
        {
            string qry = @"Select * from tbleMain m
                                inner join tblDetails d on m.MainID= d.MainID
                                inner join products p on p.pID = d.proID
                                    where m.MainID =" + id + "";

            SqlCommand cmd2 = new SqlCommand(qry, MainClass.con);
            DataTable dt2 = new DataTable();
            SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
            da2.Fill(dt2);

            if (dt2.Rows[0]["OrderType"].ToString() == "Delivery")
            {
                btnDelivery.Focus();
                lblTable.Visible=false;
                lblOrderType.Text = dt2.Rows[0]["OrderType"].ToString();
            }
            else if (dt2.Rows[0]["OrderType"].ToString() == "Take Away")
            {
                btnTakeAway.Focus();
                lblTable.Visible=false;
                lblOrderType.Text = dt2.Rows[0]["OrderType"].ToString();

            }
            else
            {
                btnDineIn.Focus();
                lblTable.Visible = true;
                lblOrderType.Text = dt2.Rows[0]["OrderType"].ToString();

            }

            dgvPrdct.Rows.Clear();

            foreach (DataRow item in dt2.Rows)
            {
                lblTable.Text = item["TableName"].ToString();

                string detailid = item["DetailID"].ToString();
                string proName = item["pName"].ToString();
                string proid = item["proID"].ToString();
                string qty = item["qty"].ToString();
                string price = item["price"].ToString();
                string amount = item["amount"].ToString();

                object[] obj = { 0, detailid, proid, proName, qty, price, amount };
                dgvPrdct.Rows.Add(obj);
            }
            GetTotal();
        }

        private void btnCheckOut_Click_1(object sender, EventArgs e)
        {
            FormCheckOut frm = new FormCheckOut();
            frm.MainID = id;
            frm.amt = Convert.ToDouble(lblTot.Text);
            frm.ShowDialog();

            MainID = 0;
            dgvPrdct.Rows.Clear();
            lblTable.Text = "";
            lblTable.Visible = false;
            lblTot.Text = "0.00";
            lblOrderType.Text = "";

        }

        private void btnHold_Click(object sender, EventArgs e)
        {
            string qry1 = "";   // Main Table query
            string qry2 = "";   // Detail Table query

            if (OrderType=="")
            {
                MessageBox.Show("Please select Order Type");
                return;
            }

            try
            {
                // Begin transaction
                using (SqlConnection con = new SqlConnection(MainClass.con_string))
                {
                    con.Open();
                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        // Insert or Update Main Table
                        if (MainID == 0) // Insert
                        {
                            qry1 = @"Insert into tbleMain (aDate, aTime, TableName, status, orderType, total, recieved, change, driverID, CustName, CustPhone) 
                             Values (@aDate, @aTime, @TableName, @status, @orderType, @total, @recieved, @change, @driverID, @CustName, @CustPhone);
                             SELECT SCOPE_IDENTITY();";
                        }
                        else // Update
                        {
                            qry1 = @"Update tbleMain 
                             Set status = @status, total = @total, recieved = @recieved, change = @change 
                             Where MainID = @ID";
                        }

                        using (SqlCommand cmd = new SqlCommand(qry1, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ID", MainID);
                            cmd.Parameters.AddWithValue("@aDate", DateTime.Now.Date);
                            cmd.Parameters.AddWithValue("@aTime", DateTime.Now.ToShortTimeString());
                            cmd.Parameters.AddWithValue("@TableName", lblTable.Text);
                            cmd.Parameters.AddWithValue("@status", "Hold");
                            cmd.Parameters.AddWithValue("@orderType", OrderType);
                            cmd.Parameters.AddWithValue("@total", Convert.ToDouble(lblTot.Text));
                            cmd.Parameters.AddWithValue("@recieved", 0.0);
                            cmd.Parameters.AddWithValue("@change", 0.0);
                            cmd.Parameters.AddWithValue("@driverID", driverID);
                            cmd.Parameters.AddWithValue("@CustName", customerName);
                            cmd.Parameters.AddWithValue("@CustPhone", customerPhone);

                            if (MainID == 0)
                            {
                                MainID = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                            else
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Insert or Update Detail Table
                        foreach (System.Windows.Forms.DataGridViewRow row in dgvPrdct.Rows)
                        {
                            int detailID = Convert.ToInt32(row.Cells["dgvid"].Value);
                            if (detailID == 0) // Insert
                            {
                                qry2 = @"Insert into tblDetails (MainID, proID, qty, price, amount) 
                                 Values (@MainID, @proID, @qty, @price, @amount)";
                            }
                            else // Update
                            {
                                qry2 = @"Update tblDetails 
                                 Set proID = @proID, qty = @qty, price = @price, amount = @amount 
                                 Where DetailID = @ID";
                            }

                            using (SqlCommand cmd2 = new SqlCommand(qry2, con, transaction))
                            {
                                cmd2.Parameters.AddWithValue("@ID", detailID);
                                cmd2.Parameters.AddWithValue("@MainID", MainID);
                                cmd2.Parameters.AddWithValue("@proID", Convert.ToInt32(row.Cells["dgvproID"].Value));
                                cmd2.Parameters.AddWithValue("@qty", Convert.ToInt32(row.Cells["dgvQty"].Value));
                                cmd2.Parameters.AddWithValue("@price", Convert.ToDouble(row.Cells["dgvPrice"].Value));
                                cmd2.Parameters.AddWithValue("@amount", Convert.ToDouble(row.Cells["dgvAmount"].Value));

                                cmd2.ExecuteNonQuery();
                            }
                        }

                        // Commit transaction
                        transaction.Commit();

                        // Reset UI
                        MessageBox.Show("Saved Successfully...", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
    
}
