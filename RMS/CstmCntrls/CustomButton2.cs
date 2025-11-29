using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RMS.CstmCntrls
{
    internal class CustomButton2 : Button
    {
        // Properties
        public bool IsRounded { get; set; } = true;
        public int CornerRadius { get; set; } = 10;

        public bool IsRadioButton { get; set; } = false;
        public string RadioGroupName { get; set; } = string.Empty;

        public Color SelectedColor { get; set; } = Color.LightBlue;
        public Color DefaultColor { get; set; } = SystemColors.Control;

        private bool _isSelected = false;

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                this.BackColor = _isSelected ? SelectedColor : DefaultColor;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle buttonRectangle = new Rectangle(0, 0, this.Width, this.Height);

            if (IsRounded)
            {
                using (GraphicsPath path = GetRoundedRectanglePath(buttonRectangle, CornerRadius))
                {
                    using (Brush brush = new SolidBrush(this.BackColor))
                    {
                        g.FillPath(brush, path);
                    }

                    using (Pen pen = new Pen(this.ForeColor, 1))
                    {
                        g.DrawPath(pen, path);
                    }

                    this.Region = new Region(path);
                }
            }
            else
            {
                // Draw default rectangular background
                using (Brush brush = new SolidBrush(this.BackColor))
                {
                    g.FillRectangle(brush, buttonRectangle);
                }

                using (Pen pen = new Pen(this.ForeColor, 1))
                {
                    g.DrawRectangle(pen, buttonRectangle);
                }

                this.Region = new Region(buttonRectangle);
            }

            // Draw the button's text
            TextRenderer.DrawText(
                g,
                this.Text,
                this.Font,
                buttonRectangle,
                this.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }


        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            if (IsRadioButton)
            {
                if (!IsSelected)
                {
                    SelectRadioButton();
                }
            }
        }

        private void SelectRadioButton()
        {
            if (!string.IsNullOrEmpty(RadioGroupName))
            {
                // Deselect other buttons in the same group
                foreach (Control control in this.Parent.Controls)
                {
                    if (control is CustomButton2 button &&
                        button != this &&
                        button.IsRadioButton &&
                        button.RadioGroupName == this.RadioGroupName)
                    {
                        button.IsSelected = false;
                    }
                }
            }

            // Select the current button
            this.IsSelected = true;
        }

        private GraphicsPath GetRoundedRectanglePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            int diameter = radius * 2;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}
