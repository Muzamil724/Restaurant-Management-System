using RMS.Forms;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RMS
{
    public partial class MainForm : Form
    {
        private Button previousButton = null;
        private Color originalBtnclsColor;
        private Color originalBtnBackColor;
        private Color originalBtnForeColor;
        private Font originalButtonFont;

        public MainForm()
        {
            InitializeComponent();
            this.Load += MainForm_Load;
            this.btncls.Click += btncls_Click;
            this.btncls.MouseEnter += Btncls_MouseEnter;
            this.btncls.MouseLeave += Btncls_MouseLeave;
        }

        private void OpenFormInPanel(Form form, string title)
        {
            // Close any existing form within the PanelDesktopPane
            foreach (Control control in PanelDesktopPane.Controls)
            {
                control.Dispose(); // Dispose of the existing form
            }

            form.TopLevel = false; // Set the form to be a child of the panel
            form.FormBorderStyle = FormBorderStyle.None; // Remove form borders
            form.Dock = DockStyle.Fill; // Fill the panel
            PanelDesktopPane.Controls.Add(form); // Add the form to the panel
            form.BringToFront(); // Bring the form to the front
            form.Show(); // Show the form

            // Update the title label text
            lbltitle.Text = title;
        }

        private void ButtonClickHandler(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            // If there is a previously clicked button, reset its appearance
            if (previousButton != null)
            {
                // Restore the original appearance of the previously clicked button
                previousButton.BackColor = originalBtnBackColor;
                previousButton.ForeColor = originalBtnForeColor;
                previousButton.Font = originalButtonFont;
            }

            // Save the original appearance of the clicked button
            originalBtnBackColor = clickedButton.BackColor;
            originalBtnForeColor = clickedButton.ForeColor;
            originalButtonFont = clickedButton.Font;

            // Set the appearance of the clicked button with custom color
            clickedButton.BackColor = Color.FromArgb(211, 84, 0); // Set to RGB(211, 84, 0)
            clickedButton.ForeColor = Color.White; // Set the font color to white for the selected button
            clickedButton.Font = new Font(clickedButton.Font.FontFamily, clickedButton.Font.Size * 1.5f);

            // Store the clicked button as the previous button for the next click
            previousButton = clickedButton;

            // Open the corresponding form within the PanelDesktopPane and update the title
            if (clickedButton == btnProduct)
            {
                OpenFormInPanel(new FormProducts(), "Products");
            }
            else if (clickedButton == btnCategory)
            {
                OpenFormInPanel(new FormCategory(), "Category");
            }
            else if (clickedButton == btnTable)
            {
                OpenFormInPanel(new FormTable(), "Table");
            }
            else if (clickedButton == btnReports)
            {
                OpenFormInPanel(new FormReports(), "Reports");
            }
            else if (clickedButton == btnKitchen)
            {
                OpenFormInPanel(new FormKitchenView(), "Kitchen");
            }
            else if (clickedButton == btnStaff)
            {
                OpenFormInPanel(new FormStaffView(), "Staff");
            }
        }

        private void ButtonMouseEnter(object sender, EventArgs e)
        {
            Button hoveredButton = sender as Button;

            if (hoveredButton != previousButton)
            {
                hoveredButton.BackColor = Color.Transparent;
                hoveredButton.UseVisualStyleBackColor = true;
                hoveredButton.ForeColor = Color.Black; // Ensure the font color is black when hovered
            }
        }

        private void ButtonMouseLeave(object sender, EventArgs e)
        {
            Button hoveredButton = sender as Button;

            if (hoveredButton != previousButton)
            {
                hoveredButton.BackColor = Color.Transparent;
                hoveredButton.UseVisualStyleBackColor = true;
                hoveredButton.ForeColor = Color.Gainsboro; // Change the font color to Gainsboro when mouse leaves
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Assign click, mouse enter, and mouse leave event handlers
            btnProduct.Click += ButtonClickHandler;
            btnPos.Click += ButtonClickHandler;
            btnCategory.Click += ButtonClickHandler;
            btnTable.Click += ButtonClickHandler;
            btnReports.Click += ButtonClickHandler;
            btnKitchen.Click += ButtonClickHandler;
            btnStaff.Click += ButtonClickHandler;

            // Attach MouseEnter and MouseLeave handlers
            btnProduct.MouseEnter += ButtonMouseEnter;
            btnProduct.MouseLeave += ButtonMouseLeave;

            btnPos.MouseEnter += ButtonMouseEnter;
            btnPos.MouseLeave += ButtonMouseLeave;

            btnCategory.MouseEnter += ButtonMouseEnter;
            btnCategory.MouseLeave += ButtonMouseLeave;

            btnTable.MouseEnter += ButtonMouseEnter;
            btnTable.MouseLeave += ButtonMouseLeave;

            btnReports.MouseEnter += ButtonMouseEnter;
            btnReports.MouseLeave += ButtonMouseLeave;

            btnKitchen.MouseEnter += ButtonMouseEnter;
            btnKitchen.MouseLeave += ButtonMouseLeave;

            btnStaff.MouseEnter += ButtonMouseEnter;
            btnStaff.MouseLeave += ButtonMouseLeave;

            // Save the original color of btncls
            originalBtnclsColor = btncls.BackColor;
        }

        private void btnPos_Click(object sender, EventArgs e)
        {
            Form form = new FormPos();
            form.Show();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            // Find the current form in the PanelDesktopPane and dispose it
            foreach (Control control in PanelDesktopPane.Controls)
            {
                if (control is Form form)
                {
                    form.Close(); // Close the form
                    form.Dispose(); // Dispose of the form
                }
            }

            // Optionally, reset the title label to a default value
            lbltitle.Text = "HOME"; // Change this to whatever default text you want

            // Reset the previously activated button to its original state
            if (previousButton != null)
            {
                // Restore the original appearance of the previously activated button
                previousButton.BackColor = originalBtnBackColor;
                previousButton.ForeColor = originalBtnForeColor;
                previousButton.Font = originalButtonFont;
                previousButton = null; // Reset previousButton to null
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

        private void btnBackup_Click(object sender, EventArgs e)
        {
            string databaseName = "RMS";
            string connectionString = @"Data Source=(localdb)\localhost;Initial Catalog = RMS; User ID = sa; Password=Admin@123";

            // Set the backup file path
            string backupFolder = @"C:\mypr\Database Backup";
            string backupFileName = $"{ databaseName}_Backup_{DateTime.Now:dd-MM-yyyy-HHmmss}.bak";
            string backupFilePath = Path.Combine(backupFolder, backupFileName);

            try
            {
                if (!Directory.Exists(backupFolder))
                {
                    Directory.CreateDirectory(backupFolder);
                }

                string backupQuery = $"BACKUP DATABASE [{databaseName}] TO DISK = '{backupFilePath}'";

                // Execute the command
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(backupQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                }
                MessageBox.Show($"Database backup successful!\nBackup file: {backupFilePath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error during backup: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }
    }
}
