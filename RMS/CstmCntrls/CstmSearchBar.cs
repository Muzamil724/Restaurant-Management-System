using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RMS.CstmCntrls
{
    internal class CstmSearchBar : UserControl
    {
        private TextBox txtSearch;
        private PictureBox picSearch;

        [Category("Custom Properties")]
        public string PlaceholderText { get; set; } = "Search...";

        [Category("Custom Properties")]
        public Image SearchIcon
        {
            get => picSearch.Image;
            set => picSearch.Image = value;
        }

        public CstmSearchBar()
        {
            // Initialize controls
            txtSearch = new TextBox();
            picSearch = new PictureBox();

            // Set default styles
            this.Height = 30;
            this.Width = 200;

            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Margin = new Padding(30, 0, 0, 0);
            txtSearch.TextChanged += TxtSearch_TextChanged;
            txtSearch.GotFocus += TxtSearch_GotFocus;
            txtSearch.LostFocus += TxtSearch_LostFocus;

            picSearch.Width = 20;
            picSearch.Dock = DockStyle.Left;
            picSearch.SizeMode = PictureBoxSizeMode.Zoom;
            picSearch.Image = Properties.Resources.searchIcon; // Set a default icon here
            picSearch.Padding = new Padding(5);

            // Add controls to the UserControl
            this.Controls.Add(txtSearch);
            this.Controls.Add(picSearch);

            // Placeholder setup
            SetPlaceholder();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text.Length > 0)
            {
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void TxtSearch_GotFocus(object sender, EventArgs e)
        {
            if (txtSearch.Text == PlaceholderText)
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void TxtSearch_LostFocus(object sender, EventArgs e)
        {
            SetPlaceholder();
        }

        private void SetPlaceholder()
        {
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                txtSearch.Text = PlaceholderText;
                txtSearch.ForeColor = Color.Gray;
            }
        }

        // Expose the Text property for the search text box
        [Category("Custom Properties")]
        public override string Text
        {
            get => txtSearch.Text;
            set => txtSearch.Text = value;
        }
    }
}
