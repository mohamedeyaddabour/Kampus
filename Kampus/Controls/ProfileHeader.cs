using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Kampus
{
    // Top of the profile dropdown: avatar, name and email
    public class ProfileHeader : Panel
    {
        public ProfileHeader()
        {
            BackColor = Theme.Surface;
            DoubleBuffered = true;
            Controls.Add(Ui.Lbl(AppSettings.DisplayName, new Font("Segoe UI", 11F, FontStyle.Bold), Theme.TextDark, 84, 26));
            Controls.Add(Ui.Lbl(AppSettings.Email, Theme.SmallFont, Theme.TextMuted, 84, 50));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle circle = new Rectangle(18, 21, 50, 50);
            using (Brush brush = new SolidBrush(Theme.Primary))
            {
                e.Graphics.FillEllipse(brush, circle);
            }

            using (Font font = new Font("Segoe UI", 16F, FontStyle.Bold))
            using (StringFormat format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                e.Graphics.DrawString(Ui.Initial(), font, Brushes.White, circle, format);
            }
        }
    }
}
