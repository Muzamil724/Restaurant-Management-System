using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RMS
{
    public partial class loginform : Form
    {
        public loginform()
        {
            InitializeComponent();
            txtboxId.Text = "admin";
            txtboxPass.Text = "123";
        }

        SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-P5V0PGC\SQLEXPRESS;Initial Catalog=RMS;Integrated Security=True;TrustServerCertificate=True");

        private void btncls_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnNxt_Click(object sender, EventArgs e)
        {
            string username = txtboxId.Text;
            string password = txtboxPass.Text;

            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtboxId.Text))
                {
                    MessageBox.Show("Enter USER NAME!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtboxId.Focus();
                    return; // Stop further execution
                }

                if (string.IsNullOrWhiteSpace(txtboxPass.Text))
                {
                    MessageBox.Show("Enter Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtboxPass.Focus();
                    return; // Stop further execution
                }

                // Open connection to the database
                conn.Open();

                // Prepare the query with parameters
                string query = "SELECT * FROM login_form WHERE username = @username AND password = @password";
                SqlCommand cmd = new SqlCommand(query, conn);

                // Add values to parameters
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                // Execute the query and fill the DataTable
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                // Check if the query returned any rows
                if (dt.Rows.Count > 0)
                {
                    Form mainForm = new MainForm(); // Assuming MainForm is the next form to open
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    // Show error if no matching record found
                    MessageBox.Show("INVALID Username or Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtboxId.Clear();
                    txtboxPass.Clear();
                    txtboxId.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // Ensure connection is closed
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
    }
}
