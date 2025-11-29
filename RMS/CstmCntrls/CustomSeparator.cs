using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RMS
{
    public class CustomSeparator : Control
    {
        public enum Orientation
        {
            Horizontal,
            Vertical
        }

        private Color separatorColor = Color.Gray;
        private int thickness = 1;
        private Orientation orientation = Orientation.Horizontal;

        public CustomSeparator()
        {
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            this.Height = thickness;  // Default height for horizontal separator
            this.Width = 100;         // Default width for horizontal separator
        }

        public Color SeparatorColor
        {
            get { return separatorColor; }
            set { separatorColor = value; Invalidate(); }
        }

        public int Thickness
        {
            get { return thickness; }
            set
            {
                thickness = value;
                if (orientation == Orientation.Horizontal)
                    Height = thickness;
                else
                    Width = thickness;
                Invalidate();
            }
        }

        public Orientation SeparatorOrientation
        {
            get { return orientation; }
            set
            {
                orientation = value;
                if (orientation == Orientation.Horizontal)
                {
                    Height = thickness;
                    Width = 100;
                }
                else
                {
                    Width = thickness;
                    Height = 100;
                }
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (Pen pen = new Pen(separatorColor, thickness))
            {
                if (orientation == Orientation.Horizontal)
                {
                    e.Graphics.DrawLine(pen, 0, this.Height / 2, this.Width, this.Height / 2);
                }
                else
                {
                    e.Graphics.DrawLine(pen, this.Width / 2, 0, this.Width / 2, this.Height);
                }
            }
        }
    }
}
