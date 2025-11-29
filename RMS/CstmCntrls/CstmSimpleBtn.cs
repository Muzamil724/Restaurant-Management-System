using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RMS.CstmCntrls
{
    public class CstmSimpleBtn : Control
    {
        // Properties
        public Color FillColor { get; set; } = Color.LightGray;
        public Color SelectedColor { get; set; } = Color.LightBlue; // Color when selected
        public bool IsRadioButton { get; set; } = false;
        public string RadioGroupName { get; set; } = string.Empty;
        public string ButtonText { get; set; } = "Button";
        public bool IsSelected { get; private set; } = false;

        public CstmSimpleBtn()
        {
            this.Size = new Size(100, 40); // Default size
            this.DoubleBuffered = true; // Reduce flickering
        }

        // Paint the button
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Use the SelectedColor if the button is selected, otherwise use FillColor
            Color currentFillColor = IsSelected ? SelectedColor : FillColor;

            // Draw the button background
            using (Brush fillBrush = new SolidBrush(currentFillColor))
            {
                g.FillRectangle(fillBrush, this.ClientRectangle);
            }

            // Draw the button border
            using (Pen borderPen = new Pen(Color.Black, 2))
            {
                g.DrawRectangle(borderPen, 0, 0, this.Width - 1, this.Height - 1);
            }

            // Draw the button text with white font color
            TextRenderer.DrawText(
                g,
                ButtonText,
                this.Font,
                this.ClientRectangle,
                Color.White, // Change font color to white
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }


        // Handle click events
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            if (IsRadioButton)
            {
                SelectRadioButton();
            }
        }

        // Handle radio button behavior
        private void SelectRadioButton()
        {
            if (!string.IsNullOrEmpty(RadioGroupName))
            {
                // Deselect other buttons in the same group
                foreach (Control control in this.Parent.Controls)
                {
                    if (control is CstmSimpleBtn button &&
                        button != this &&
                        button.IsRadioButton &&
                        button.RadioGroupName == this.RadioGroupName)
                    {
                        button.IsSelected = false;
                        button.Invalidate(); // Redraw the button to show it's deselected
                    }
                }
            }

            // Select this button and update the appearance
            IsSelected = true;
            Invalidate(); // Redraw the button to show it's selected

            // Debugging: Check if the button's selected state is correctly set
            Console.WriteLine($"Button '{ButtonText}' selected: {IsSelected}");
        }
    }
}
