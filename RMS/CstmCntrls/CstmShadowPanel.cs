using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RMS.CstmCntrls
{
    internal class CstmSmokyShadowPanel : Panel
    {
        // Shadow properties
        public int ShadowDepth { get; set; } = 15; // Depth of the shadow
        public Color ShadowColor { get; set; } = Color.Black; // Color of the shadow
        public int CornerRadius { get; set; } = 20; // Corner radius for rounded corners
        public bool IsRounded { get; set; } = true; // Toggle rounded or square borders

        public CstmSmokyShadowPanel()
        {
            this.BackColor = Color.White;
            this.DoubleBuffered = true; // Reduce flickering during rendering
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw the smoky shadow effect
            DrawSmokyShadow(g);

            // Draw the panel content
            Rectangle panelRect = new Rectangle(
                ShadowDepth,
                ShadowDepth,
                this.Width - 2 * ShadowDepth,
                this.Height - 2 * ShadowDepth
            );

            using (GraphicsPath panelPath = IsRounded
                ? GetRoundedRectanglePath(panelRect, CornerRadius)
                : GetRectanglePath(panelRect))
            {
                using (Brush panelBrush = new SolidBrush(this.BackColor))
                {
                    g.FillPath(panelBrush, panelPath);
                }
            }
        }

        private void DrawSmokyShadow(Graphics g)
        {
            for (int i = ShadowDepth; i > 0; i--)
            {
                int alpha = (int)(255 * (i / (float)ShadowDepth) * 0.5); // Gradually decrease opacity
                Color shadowColor = Color.FromArgb(alpha, ShadowColor);

                Rectangle shadowRect = new Rectangle(
                    ShadowDepth - i,
                    ShadowDepth - i,
                    this.Width - (ShadowDepth - i) * 2,
                    this.Height - (ShadowDepth - i) * 2
                );

                using (GraphicsPath shadowPath = IsRounded
                    ? GetRoundedRectanglePath(shadowRect, CornerRadius)
                    : GetRectanglePath(shadowRect))
                {
                    using (Brush shadowBrush = new SolidBrush(shadowColor))
                    {
                        g.FillPath(shadowBrush, shadowPath);
                    }
                }
            }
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

        private GraphicsPath GetRectanglePath(Rectangle rect)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(rect);
            return path;
        }
    }
}
