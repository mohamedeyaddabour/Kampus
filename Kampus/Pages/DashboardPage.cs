using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Kampus
{
    // Overview built from the real data: today's classes, open questions, events, lunch and recent activity
    public class DashboardPage : UserControl
    {
        public DashboardPage()
        {
            BackColor = Theme.Background;

            DateTime today = DateTime.Today;
            DayOfWeek day = today.DayOfWeek;

            int classesToday = DataStore.Classes.GetAll().Count(c => c.Day == day);
            int openQuestions = DataStore.Posts.GetAll().Count(p => p.Category == "Question" && p.Replies.Count == 0);
            int eventsThisWeek = DataStore.Events.GetAll().Count(ev => ev.Date >= today && ev.Date < today.AddDays(7));

            MealDay meal = DataStore.Meals.GetAll().FirstOrDefault(m => m.Day == day);
            string lunch = "Not entered";
            if (meal != null && !string.IsNullOrWhiteSpace(meal.MainDish)) lunch = meal.MainDish;
            else if (meal != null && !string.IsNullOrWhiteSpace(meal.Soup)) lunch = meal.Soup;

            ResponsiveGrid grid = new ResponsiveGrid(230);
            grid.AddItem(Ui.StatCard("Classes today", classesToday.ToString(), "From your class schedule", Theme.Primary));
            grid.AddItem(Ui.StatCard("Open questions", openQuestions.ToString(), "Waiting for an answer", Theme.Success));
            grid.AddItem(Ui.StatCard("Events this week", eventsThisWeek.ToString(), "Next 7 days", Theme.Amber));
            grid.AddItem(Ui.StatCard("Cafeteria today", lunch, "Lunch menu", Theme.Violet));
            grid.AddItem(BuildActivity());

            Controls.Add(grid);
            Controls.Add(Ui.PageHeader("Dashboard", "Welcome back! Here is your campus overview."));
        }

        private static CardPanel BuildActivity()
        {
            CardPanel card = Ui.Card(100, 352);
            card.Tag = "wide";
            card.Controls.Add(Ui.Heading("Recent activity", 24, 22));

            List<Tuple<string, DateTime, Color>> entries = new List<Tuple<string, DateTime, Color>>();
            foreach (Post post in DataStore.Posts.GetAll().OrderByDescending(p => p.CreatedAt).Take(3))
            {
                entries.Add(Tuple.Create("New post: " + post.Title, post.CreatedAt, Theme.Primary));
            }
            foreach (Announcement ann in DataStore.Announcements.GetAll().OrderByDescending(a => a.Date).Take(2))
            {
                entries.Add(Tuple.Create("Announcement: " + ann.Title, ann.Date, Theme.Amber));
            }
            foreach (CampusEvent ev in DataStore.Events.GetAll().Where(x => x.Date >= DateTime.Today).OrderBy(x => x.Date).Take(2))
            {
                entries.Add(Tuple.Create("Upcoming: " + ev.Title, ev.Date, Theme.Success));
            }

            entries = entries.OrderByDescending(x => x.Item2).Take(5).ToList();

            if (entries.Count == 0)
            {
                card.Controls.Add(Ui.Muted("Nothing yet. Posts, events and announcements will show up here.", 24, 70));
                return card;
            }

            List<Panel> rows = new List<Panel>();
            int y = 66;
            foreach (Tuple<string, DateTime, Color> entry in entries)
            {
                Panel row = ActivityRow(entry.Item1, entry.Item2.ToString("dd MMM yyyy"), entry.Item3);
                row.Location = new Point(24, y);
                card.Controls.Add(row);
                rows.Add(row);
                y += 56;
            }

            Ui.StretchWidth(card, 24, rows.ToArray());
            return card;
        }

        private static Panel ActivityRow(string title, string time, Color dot)
        {
            Panel row = new Panel { Size = new Size(100, 56), BackColor = Theme.Surface };

            Panel marker = new Panel { Size = new Size(10, 10), Location = new Point(0, 13), BackColor = dot };
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, 10, 10);
                marker.Region = new Region(path);
            }
            row.Controls.Add(marker);

            Label titleLabel = Ui.Lbl(title, new Font("Segoe UI", 10F, FontStyle.Bold), Theme.TextDark, 24, 6);
            titleLabel.AutoSize = false;
            titleLabel.AutoEllipsis = true;
            titleLabel.Size = new Size(300, 20);

            Label timeLabel = Ui.Lbl(time, Theme.SmallFont, Theme.TextMuted, 24, 29);
            timeLabel.AutoSize = false;
            timeLabel.Size = new Size(300, 18);

            row.Controls.Add(titleLabel);
            row.Controls.Add(timeLabel);
            Ui.StretchWidth(row, 24, titleLabel, timeLabel);

            row.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Theme.Border });
            return row;
        }
    }
}
