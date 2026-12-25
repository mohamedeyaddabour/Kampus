using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Kampus
{
    // Overview built from the real data: today's classes, open questions, events, lunch and recent activity
    public partial class DashboardPage : UserControl
    {
        // One line of "Recent activity"
        private class ActivityEntry
        {
            public string Text;
            public DateTime Date;
            public Color DotColor;
        }

        public DashboardPage()
        {
            InitializeComponent();
        }

        private void DashboardPage_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;   // the Designer must not read the database

            ShowNumbers();
            ShowActivity();
        }

        // The four number cards at the top
        private void ShowNumbers()
        {
            DateTime today = DateTime.Today;
            DayOfWeek day = today.DayOfWeek;

            int classesToday = 0;
            foreach (CourseClass item in DataStore.Classes.GetAll())
            {
                if (item.Day == day) classesToday++;
            }

            int openQuestions = 0;
            foreach (Post post in DataStore.Posts.GetAll())
            {
                if (post.Category == "Question" && post.Replies.Count == 0) openQuestions++;
            }

            int eventsThisWeek = 0;
            foreach (CampusEvent item in DataStore.Events.GetAll())
            {
                if (item.Date >= today && item.Date < today.AddDays(7)) eventsThisWeek++;
            }

            string lunch = "Not entered";
            foreach (MealDay meal in DataStore.Meals.GetAll())
            {
                if (meal.Day != day) continue;

                if (!string.IsNullOrWhiteSpace(meal.MainDish)) lunch = meal.MainDish;
                else if (!string.IsNullOrWhiteSpace(meal.Soup)) lunch = meal.Soup;
                break;
            }

            lblClassesValue.Text = classesToday.ToString();
            lblQuestionsValue.Text = openQuestions.ToString();
            lblEventsValue.Text = eventsThisWeek.ToString();
            lblCafeteriaValue.Text = lunch;
        }

        // "Recent activity": the newest 3 posts, 2 announcements and 2 coming events, then the newest 5 of them
        private void ShowActivity()
        {
            List<ActivityEntry> entries = new List<ActivityEntry>();

            List<Post> posts = new List<Post>(DataStore.Posts.GetAll());
            posts.Sort(NewestPostFirst);
            for (int i = 0; i < posts.Count && i < 3; i++)
            {
                entries.Add(MakeEntry("New post: " + posts[i].Title, posts[i].CreatedAt, Theme.Primary));
            }

            List<Announcement> announcements = new List<Announcement>(DataStore.Announcements.GetAll());
            announcements.Sort(NewestAnnouncementFirst);
            for (int i = 0; i < announcements.Count && i < 2; i++)
            {
                entries.Add(MakeEntry("Announcement: " + announcements[i].Title, announcements[i].Date, Theme.Amber));
            }

            List<CampusEvent> comingEvents = new List<CampusEvent>();
            foreach (CampusEvent item in DataStore.Events.GetAll())
            {
                if (item.Date >= DateTime.Today) comingEvents.Add(item);
            }
            comingEvents.Sort(EarliestEventFirst);
            for (int i = 0; i < comingEvents.Count && i < 2; i++)
            {
                entries.Add(MakeEntry("Upcoming: " + comingEvents[i].Title, comingEvents[i].Date, Theme.Success));
            }

            entries.Sort(NewestEntryFirst);

            lblNoActivity.Visible = entries.Count == 0;

            int y = 66;
            for (int i = 0; i < entries.Count && i < 5; i++)
            {
                ActivityRow row = new ActivityRow();
                row.SetEntry(entries[i].Text, entries[i].Date.ToString("dd MMM yyyy"), entries[i].DotColor);
                row.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                row.Location = new Point(24, y);
                row.Width = cardActivity.Width - 48;
                cardActivity.Controls.Add(row);
                y = y + 56;
            }
        }

        private static ActivityEntry MakeEntry(string text, DateTime date, Color dotColor)
        {
            ActivityEntry entry = new ActivityEntry();
            entry.Text = text;
            entry.Date = date;
            entry.DotColor = dotColor;
            return entry;
        }

        private static int NewestPostFirst(Post a, Post b) { return b.CreatedAt.CompareTo(a.CreatedAt); }
        private static int NewestAnnouncementFirst(Announcement a, Announcement b) { return b.Date.CompareTo(a.Date); }
        private static int EarliestEventFirst(CampusEvent a, CampusEvent b) { return a.Date.CompareTo(b.Date); }
        private static int NewestEntryFirst(ActivityEntry a, ActivityEntry b) { return b.Date.CompareTo(a.Date); }
    }
}
