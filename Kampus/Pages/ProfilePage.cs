using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    // The student's information, read from the saved settings
    public class ProfilePage : UserControl
    {
        public ProfilePage(Action onEdit)
        {
            BackColor = Theme.Background;

            ResponsiveGrid grid = new ResponsiveGrid(360);

            CardPanel hero = Ui.Card(100, 132);
            hero.Tag = "wide";
            hero.Controls.Add(new Guna2Button
            {
                Text = Ui.Initial(),
                Size = new Size(84, 84),
                Location = new Point(24, 24),
                BorderRadius = 42,
                FillColor = Theme.Primary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 26F, FontStyle.Bold)
            });
            hero.Controls.Add(Ui.Lbl(AppSettings.DisplayName, new Font("Segoe UI", 16F, FontStyle.Bold), Theme.TextDark, 130, 30));
            hero.Controls.Add(Ui.Lbl(HeroLine(), Theme.BodyFont, Theme.TextMuted, 130, 68));

            Guna2Button edit = Ui.PrimaryButton("Edit profile", 0, 0, 150);
            edit.Click += (s, e) => onEdit();
            hero.Controls.Add(edit);
            hero.Resize += (s, e) => edit.Location = new Point(hero.Width - edit.Width - 24, 44);
            grid.AddItem(hero);

            CardPanel student = Ui.Card(360, 290);
            student.Controls.Add(Ui.Heading("Student information", 24, 22));
            AddInfo(student, "Student number", Or(AppSettings.StudentNumber, "Not set"), 62, false);
            AddInfo(student, "Email", AppSettings.Email, 118, false);
            AddInfo(student, "Department", Or(AppSettings.Department, "Not set"), 174, false);
            AddInfo(student, "Year", Or(AppSettings.Year, "Not set"), 230, false);
            grid.AddItem(student);

            CardPanel interests = Ui.Card(360, 210);
            interests.Controls.Add(Ui.Heading("Interests and notifications", 24, 22));
            AddInfo(interests, "Areas of interest", Or(AppSettings.Interests, "None selected"), 62, true);
            AddInfo(interests, "New posts", NewPostsText(), 150, false);
            grid.AddItem(interests);

            Controls.Add(grid);
            Controls.Add(Ui.PageHeader("My profile", "Your student information and preferences."));
        }

        private static string HeroLine()
        {
            string role = AppSettings.IsAdmin ? "Administrator | " : "";
            if (string.IsNullOrWhiteSpace(AppSettings.Department)) return AppSettings.IsAdmin ? "Administrator account" : "Student account";
            return role + (string.IsNullOrWhiteSpace(AppSettings.Year)
                ? AppSettings.Department
                : AppSettings.Department + " | " + AppSettings.Year);
        }

        private static string NewPostsText()
        {
            if (AppSettings.NewPosts == AppSettings.NewPostsOff) return "Off";
            if (AppSettings.NewPosts == AppSettings.NewPostsDepartment) return "Only posts from my department";
            return "All new posts";
        }

        private static string Or(string value, string fallback)
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }

        private static void AddInfo(CardPanel card, string label, string value, int y, bool multiline)
        {
            card.Controls.Add(Ui.Lbl(label, Theme.SmallFont, Theme.TextMuted, 24, y));

            Label valueLabel = Ui.Lbl(value, new Font("Segoe UI", 10.5F, FontStyle.Bold), Theme.TextDark, 24, y + 22);
            valueLabel.AutoSize = false;
            valueLabel.AutoEllipsis = !multiline;
            valueLabel.Size = new Size(300, multiline ? 56 : 26);
            card.Controls.Add(valueLabel);
            Ui.StretchWidth(card, 24, valueLabel);
        }
    }
}
