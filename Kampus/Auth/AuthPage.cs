using System;
using System.Drawing;
using System.Windows.Forms;

namespace Kampus
{
    // Login and register: the form on the left, a brand panel with the logo on the right.
    // The layout is recalculated on every resize and whenever the page appears.
    public abstract class AuthPage : UserControl
    {
        protected readonly CardPanel Card;
        private readonly Panel formSide;
        private readonly Panel brandSide;
        private readonly Control brandMark;
        private readonly Label brandTagline;
        private readonly Label brandSub;

        protected AuthPage(int cardHeight)
        {
            BackColor = Theme.Background;

            brandSide = new Panel { Dock = DockStyle.Right, Width = 420, BackColor = Theme.PrimaryDark };

            Image logo = Ui.LoadLogo();
            if (logo != null)
            {
                brandMark = new PictureBox
                {
                    Image = logo,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Size = new Size(320, 104),
                    BackColor = Color.Transparent
                };
            }
            else
            {
                brandMark = Ui.Lbl("Kampüs", new Font("Segoe UI", 36F, FontStyle.Bold), Color.White, 0, 0);
            }

            brandTagline = Ui.Lbl("Everything your campus needs, in one place.",
                new Font("Segoe UI", 12F), Color.FromArgb(219, 234, 254), 0, 0);
            brandSub = Ui.Lbl("Classes, cafeteria, library, events and help requests.",
                Theme.SmallFont, Color.FromArgb(147, 197, 253), 0, 0);

            brandSide.Controls.Add(brandMark);
            brandSide.Controls.Add(brandTagline);
            brandSide.Controls.Add(brandSub);

            formSide = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background };
            Card = Ui.Card(400, cardHeight);
            formSide.Controls.Add(Card);

            // Docking rule: Fill first, then Right
            Controls.Add(formSide);
            Controls.Add(brandSide);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutAuth();
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            LayoutAuth();          // sizes the brand panel before the docking is done
            base.OnLayout(levent);
        }

        private void LayoutAuth()
        {
            if (Width <= 0 || Height <= 0) return;

            bool showBrand = Width >= 780;
            brandSide.Visible = showBrand;
            if (showBrand)
            {
                brandSide.Width = Math.Min(480, Math.Max(340, Width * 42 / 100));
            }

            int formWidth = showBrand ? Width - brandSide.Width : Width;
            Card.Width = Math.Min(400, Math.Max(280, formWidth - 48));
            Card.Location = new Point(
                Math.Max(0, (formWidth - Card.Width) / 2),
                Math.Max(0, (Height - Card.Height) / 2));

            int top = Math.Max(40, (Height - 260) / 2);
            brandMark.Location = new Point((brandSide.Width - brandMark.Width) / 2, top);
            brandTagline.Location = new Point((brandSide.Width - brandTagline.Width) / 2, brandMark.Bottom + 28);
            brandSub.Location = new Point((brandSide.Width - brandSub.Width) / 2, brandTagline.Bottom + 8);
        }
    }
}
