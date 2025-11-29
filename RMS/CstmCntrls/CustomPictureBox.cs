using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RMS
{
    public class CustomPictureBox : Control
    {
        private Image image;
        private int borderThickness = 2;
        private Color borderColor = Color.Gray;
        private PictureBoxSizeMode sizeMode = PictureBoxSizeMode.Zoom;

        [Category("Appearance")]
        [Description("The image displayed in the picture box.")]
        public Image Image
        {
            get { return image; }
            set { image = value; Invalidate(); }
        }

        [Category("Appearance")]
        [Description("The border color of the picture box.")]
        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        [Description("The thickness of the border around the picture box.")]
        public int BorderThickness
        {
            get { return borderThickness; }
            set
            {
                borderThickness = Math.Max(0, value);
                Invalidate();
            }
        }

        [Category("Appearance")]
        [Description("The size mode for displaying the image.")]
        public PictureBoxSizeMode SizeMode
        {
            get { return sizeMode; }
            set { sizeMode = value; Invalidate(); }
        }

        public CustomPictureBox()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw border
            using (Pen borderPen = new Pen(borderColor, borderThickness))
            {
                Rectangle borderRect = new Rectangle(0, 0, Width - 1, Height - 1);
                e.Graphics.DrawRectangle(borderPen, borderRect);
            }

            // Draw image with specified size mode
            if (image != null)
            {
                Rectangle imageRect = new Rectangle(
                    borderThickness,
                    borderThickness,
                    Width - (2 * borderThickness),
                    Height - (2 * borderThickness)
                );

                switch (sizeMode)
                {
                    case PictureBoxSizeMode.StretchImage:
                        e.Graphics.DrawImage(image, imageRect);
                        break;
                    case PictureBoxSizeMode.Zoom:
                        DrawImageZoom(e.Graphics, image, imageRect);
                        break;
                    case PictureBoxSizeMode.CenterImage:
                        e.Graphics.DrawImage(image, new Point((Width - image.Width) / 2, (Height - image.Height) / 2));
                        break;
                    case PictureBoxSizeMode.Normal:
                        e.Graphics.DrawImage(image, new Point(borderThickness, borderThickness));
                        break;
                }
            }
        }

        private void DrawImageZoom(Graphics g, Image img, Rectangle rect)
        {
            float imageAspect = (float)img.Width / img.Height;
            float controlAspect = (float)rect.Width / rect.Height;
            Rectangle drawRect = rect;

            if (imageAspect > controlAspect)
            {
                drawRect.Height = (int)(rect.Width / imageAspect);
                drawRect.Y += (rect.Height - drawRect.Height) / 2;
            }
            else
            {
                drawRect.Width = (int)(rect.Height * imageAspect);
                drawRect.X += (rect.Width - drawRect.Width) / 2;
            }

            g.DrawImage(img, drawRect);
        }
    }
}
