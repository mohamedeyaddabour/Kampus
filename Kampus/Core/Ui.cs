using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace Kampus
{
    // Small helper functions used by several forms and pages
    public static class Ui
    {
        // First letter of the display name, used for avatars
        public static string Initial()
        {
            string name = (AppSettings.DisplayName ?? "").Trim();
            if (name.Length == 0) return "S";
            return char.ToUpper(name[0]).ToString();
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

        // Opens a website in the default browser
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

        // Disposes old controls after the current click has finished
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
