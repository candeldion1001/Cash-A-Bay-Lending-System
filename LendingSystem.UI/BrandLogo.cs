using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LendingSystem.UI
{
    public sealed class BrandLogo : Control
    {
        private static readonly Bitmap Logo = Properties.Resources.CashABayLogo;

        public BrandLogo()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            TabStop = false;
            AccessibleRole = AccessibleRole.Graphic;
            AccessibleName = "Cash-A-Bay";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int size = Math.Min(ClientSize.Width, ClientSize.Height) - 2;
            if (size < 4) return;

            int x = (ClientSize.Width - size) / 2;
            int y = (ClientSize.Height - size) / 2;
            int height = size * Logo.Height / Logo.Width;
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.FillEllipse(Brushes.White, x, y, size, size);

            // Clip the white corners of the artwork inside the smooth outer edge.
            using (var circle = new GraphicsPath())
            {
                circle.AddEllipse(x + 1, y + 1, size - 2, size - 2);
                graphics.SetClip(circle, CombineMode.Intersect);
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.Half;
                graphics.DrawImage(Logo, x, y + (size - height) / 2, size, height);
            }
        }
    }
}
