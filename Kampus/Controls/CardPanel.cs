using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Kampus
{
    // White rounded panel with a thin border. Labels placed on it stay transparent.
    public class CardPanel : Panel
    {
        private const int Radius = 14;

        public CardPanel()
        {
            BackColor = Theme.Surface;
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width > 2 && Height > 2)
            {
                using (GraphicsPath path = Ui.RoundedPath(new Rectangle(0, 0, Width, Height), Radius))
                {
                    Region = new Region(path);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 3 || Height < 3) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Ui.RoundedPath(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
            using (Pen pen = new Pen(Theme.Border))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }
    }
}
