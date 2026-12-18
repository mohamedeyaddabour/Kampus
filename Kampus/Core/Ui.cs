using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    // Small factory and layout helpers shared by all pages and dialogs
    public static class Ui
    {
        public static Label Lbl(string text, Font font, Color color, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = font,
                ForeColor = color,
                BackColor = Color.Transparent,   // transparent: takes the color of the panel behind it
                UseMnemonic = false,
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        public static Label Heading(string text, int x, int y)
        {
            return Lbl(text, Theme.HeadingFont, Theme.TextDark, x, y);
        }

        public static Label Muted(string text, int x, int y)
        {
            return Lbl(text, Theme.BodyFont, Theme.TextMuted, x, y);
        }

        public static Label FieldLabel(string text, int x, int y)
        {
            return Lbl(text, new Font("Segoe UI", 9.5F, FontStyle.Bold), Theme.TextDark, x, y);
        }

        public static LinkLabel Link(string text, int x, int y)
        {
            return new LinkLabel
            {
                Text = text,
                LinkColor = Theme.Primary,
                ActiveLinkColor = Theme.PrimaryDark,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        public static CardPanel Card(int width, int height)
        {
            return new CardPanel { Size = new Size(width, height) };
        }

        public static Guna2TextBox Input(int x, int y, int width)
        {
            Guna2TextBox box = new Guna2TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 42),
                Font = Theme.BodyFont,
                BorderRadius = 10,
                BorderColor = Theme.Border,
                FillColor = Theme.Surface,
                ForeColor = Theme.TextDark
            };
            box.FocusedState.BorderColor = Theme.Primary;
            return box;
        }

        public static Guna2Button PrimaryButton(string text, int x, int y, int width)
        {
            return MakeButton(text, x, y, width, 44, Theme.Primary, Color.White, Theme.PrimaryDark);
        }

        public static Guna2Button OutlineButton(string text, int x, int y, int width)
        {
            Guna2Button button = MakeButton(text, x, y, width, 40, Theme.Surface, Theme.Primary, Theme.SoftBlue);
            button.BorderColor = Theme.Primary;
            button.BorderThickness = 1;
            return button;
        }

        public static Guna2Button DangerButton(string text, int x, int y, int width)
        {
            return MakeButton(text, x, y, width, 40, Theme.Danger, Color.White, Color.FromArgb(185, 28, 28));
        }

        private static Guna2Button MakeButton(string text, int x, int y, int width, int height, Color fill, Color fore, Color hover)
        {
            Guna2Button button = new Guna2Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                FillColor = fill,
                ForeColor = fore,
                BorderRadius = 10,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.HoverState.FillColor = hover;
            return button;
        }

        // Page title and subtitle at the top of a page
        public static Panel PageHeader(string title, string subtitle)
        {
            Panel header = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Theme.Background };
            header.Controls.Add(Lbl(title, Theme.TitleFont, Theme.TextDark, 24, 20));
            header.Controls.Add(Lbl(subtitle, Theme.BodyFont, Theme.TextMuted, 26, 62));
            return header;
        }

        // Keeps a button at the right side of a header, also after the window is resized
        public static void AttachRight(Panel header, Control control, int top)
        {
            control.Location = new Point(Math.Max(0, header.Width - control.Width - 24), top);
            header.Resize += (s, e) => control.Location = new Point(Math.Max(0, header.Width - control.Width - 24), top);
        }

        // Light information strip shown above a list (wraps to the window width)
        public static Panel Banner(string text)
        {
            Panel banner = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Theme.SoftBlue };
            Label label = new Label
            {
                Text = text,
                Font = Theme.BodyFont,
                ForeColor = Theme.TextDark,
                BackColor = Color.Transparent,
                AutoSize = false,
                Location = new Point(24, 14),
                Size = new Size(600, 50)
            };
            banner.Controls.Add(label);
            StretchWidth(banner, 24, label);
            return banner;
        }

        public static CardPanel StatCard(string title, string value, string note, Color accent)
        {
            CardPanel card = Card(230, 130);
            card.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent });
            card.Controls.Add(Lbl(title, Theme.BodyFont, Theme.TextMuted, 24, 20));
            card.Controls.Add(Lbl(value, new Font("Segoe UI", 20F, FontStyle.Bold), Theme.TextDark, 24, 46));
            card.Controls.Add(Lbl(note, Theme.SmallFont, Theme.TextMuted, 24, 98));
            return card;
        }

        // Keeps the given controls as wide as their parent (minus a margin on each side)
        public static void StretchWidth(Control parent, int margin, params Control[] children)
        {
            void Apply()
            {
                foreach (Control child in children)
                {
                    child.Width = Math.Max(120, parent.Width - margin * 2);
                }
            }

            parent.Resize += (s, e) => Apply();
            Apply();
        }

        // Two controls side by side that share the width of the parent
        public static void StretchRow(Control parent, int margin, int gap, Control left, Control right)
        {
            void Apply()
            {
                int half = Math.Max(100, (parent.Width - margin * 2 - gap) / 2);
                left.Left = margin;
                left.Width = half;
                right.Left = margin + half + gap;
                right.Width = half;
            }

            parent.Resize += (s, e) => Apply();
            Apply();
        }

        public static ComboBox Combo(int x, int y, int width, string[] items)
        {
            ComboBox box = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 42),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Surface,
                ForeColor = Theme.TextDark,
                Font = Theme.BodyFont
            };
            box.Items.AddRange(items);
            return box;
        }

        // First letter of the display name, used for avatars
        public static string Initial()
        {
            string name = (AppSettings.DisplayName ?? "").Trim();
            return name.Length > 0 ? char.ToUpper(name[0]).ToString() : "S";
        }

        // Rounded rectangle path, used by cards and menu highlights
        public static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Full path to a file in the Assets folder next to the .exe
        public static string Asset(string name)
        {
            return Path.Combine(Application.StartupPath, "Assets", name);
        }

        // Reads Assets\logo.png. Returns null if the file is missing.
        public static Image LoadLogo()
        {
            string path = Asset("logo.png");
            if (!File.Exists(path)) return null;

            using (Image original = Image.FromFile(path))
            {
                return new Bitmap(original);   // copy, so the file is not kept locked
            }
        }

        public static string MapsUrl(string query)
        {
            return "https://www.google.com/maps/search/?api=1&query=" + Uri.EscapeDataString(query);
        }

        public static void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception)
            {
                MessageBox.Show("The link could not be opened:\n" + url, "Link",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Removes controls from a container and disposes them after the current click has finished
        public static void DisposeLater(Control host, List<Control> controls)
        {
            foreach (Control c in controls)
            {
                Control target = c;
                if (host.IsHandleCreated) host.BeginInvoke(new Action(target.Dispose));
                else target.Dispose();
            }
        }
    }
}
