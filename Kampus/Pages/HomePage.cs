using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    // Tiles that open every part of the app
    public class HomePage : UserControl
    {
        public HomePage(Action<string> navigate)
        {
            BackColor = Theme.Background;

            ResponsiveGrid grid = new ResponsiveGrid(200);

            var services = new[]
            {
                new { Text = "Class schedule", Key = "classes" },
                new { Text = "Cafeteria menu", Key = "cafeteria" },
                new { Text = "Library & study rooms", Key = "library" },
                new { Text = "Events", Key = "events" },
                new { Text = "Transport", Key = "transport" },
                new { Text = "Lost & found", Key = "lostfound" },
                new { Text = "Announcements", Key = "announcements" },
                new { Text = "Campus map", Key = "map" },
                new { Text = "Community posts", Key = "posts" },
                new { Text = "Problems & solutions", Key = "solutions" },
                new { Text = "Notifications", Key = "notifications" },
                new { Text = "Help & contacts", Key = "help" }
            };

            foreach (var service in services)
            {
                Guna2Button tile = new Guna2Button
                {
                    Text = service.Text,
                    Size = new Size(200, 116),
                    FillColor = Theme.Surface,
                    ForeColor = Theme.TextDark,
                    BorderColor = Theme.Border,
                    BorderThickness = 1,
                    BorderRadius = 14,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                tile.HoverState.FillColor = Theme.SoftBlue;
                tile.HoverState.ForeColor = Theme.Primary;

                string key = service.Key;
                tile.Click += (s, e) => navigate(key);
                grid.AddItem(tile);
            }

            Controls.Add(grid);
            Controls.Add(Ui.PageHeader("Home", "Everything you need on campus, in one place."));
        }
    }
}
