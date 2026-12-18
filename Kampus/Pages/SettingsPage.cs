using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    // Student profile, interests, notifications, privacy and account
    public class SettingsPage : UserControl
    {
        private readonly Guna2TextBox nameBox;
        private readonly Guna2TextBox studentNoBox;
        private readonly Guna2TextBox emailBox;
        private readonly ComboBox departmentBox;
        private readonly ComboBox yearBox;
        private readonly List<CheckBox> interestBoxes = new List<CheckBox>();
        private readonly RadioButton newPostsOff;
        private readonly RadioButton newPostsAll;
        private readonly RadioButton newPostsDepartment;
        private readonly CheckBox notifyReplies;
        private readonly CheckBox notifyClasses;
        private readonly CheckBox notifyEvents;
        private readonly CheckBox notifyCafeteria;
        private readonly CheckBox showProfile;
        private readonly Action onSaved;

        public SettingsPage(Action onSignOut, Action onSaved)
        {
            BackColor = Theme.Background;
            this.onSaved = onSaved;

            ResponsiveGrid grid = new ResponsiveGrid(340);

            // Student profile
            CardPanel profile = Ui.Card(360, 300);
            profile.Controls.Add(Ui.Heading("Student profile", 24, 22));
            profile.Controls.Add(Ui.FieldLabel("Full name", 24, 60));
            nameBox = Ui.Input(24, 84, 300);
            nameBox.Text = AppSettings.DisplayName;
            profile.Controls.Add(nameBox);
            profile.Controls.Add(Ui.FieldLabel("Student number", 24, 136));
            studentNoBox = Ui.Input(24, 160, 300);
            studentNoBox.Text = AppSettings.StudentNumber;
            profile.Controls.Add(studentNoBox);
            profile.Controls.Add(Ui.FieldLabel("Student email", 24, 212));
            emailBox = Ui.Input(24, 236, 300);
            emailBox.Text = AppSettings.Email;
            profile.Controls.Add(emailBox);
            Ui.StretchWidth(profile, 24, nameBox, studentNoBox, emailBox);
            grid.AddItem(profile);

            // Academic information
            CardPanel academic = Ui.Card(360, 220);
            academic.Controls.Add(Ui.Heading("Academic information", 24, 22));
            academic.Controls.Add(Ui.FieldLabel("Faculty / department", 24, 60));
            departmentBox = Ui.Combo(24, 84, 300, AppSettings.Departments);
            departmentBox.SelectedIndex = Array.IndexOf(AppSettings.Departments, AppSettings.Department);
            academic.Controls.Add(departmentBox);
            academic.Controls.Add(Ui.FieldLabel("Year", 24, 136));
            yearBox = Ui.Combo(24, 160, 300, AppSettings.Years);
            yearBox.SelectedIndex = Array.IndexOf(AppSettings.Years, AppSettings.Year);
            academic.Controls.Add(yearBox);
            Ui.StretchWidth(academic, 24, departmentBox, yearBox);
            grid.AddItem(academic);

            // Areas of interest
            CardPanel interests = Ui.Card(360, 276);
            interests.Controls.Add(Ui.Heading("Areas of interest", 24, 22));
            List<string> chosen = AppSettings.InterestList();
            int y = 60;
            foreach (string option in AppSettings.InterestOptions)
            {
                CheckBox box = Check(option, chosen.Contains(option), y);
                interestBoxes.Add(box);
                interests.Controls.Add(box);
                y += 30;
            }
            Ui.StretchWidth(interests, 24, interestBoxes.ToArray());
            grid.AddItem(interests);

            // New posts: none, all, or only from my department
            CardPanel newPosts = Ui.Card(360, 190);
            newPosts.Controls.Add(Ui.Heading("New posts", 24, 22));
            newPostsOff = Radio("Don't notify me", AppSettings.NewPosts == AppSettings.NewPostsOff, 60);
            newPostsAll = Radio("Notify me about all new posts", AppSettings.NewPosts == AppSettings.NewPostsAll, 94);
            newPostsDepartment = Radio("Only posts from my department", AppSettings.NewPosts == AppSettings.NewPostsDepartment, 128);
            newPosts.Controls.Add(newPostsOff);
            newPosts.Controls.Add(newPostsAll);
            newPosts.Controls.Add(newPostsDepartment);
            Ui.StretchWidth(newPosts, 24, newPostsOff, newPostsAll, newPostsDepartment);
            grid.AddItem(newPosts);

            // Other notifications
            CardPanel other = Ui.Card(360, 200);
            other.Controls.Add(Ui.Heading("Other notifications", 24, 22));
            notifyReplies = Check("New replies to my questions", AppSettings.NotifyReplies, 60);
            notifyClasses = Check("Class reminders", AppSettings.NotifyClasses, 94);
            notifyEvents = Check("Event announcements", AppSettings.NotifyEvents, 128);
            notifyCafeteria = Check("Cafeteria menu updates", AppSettings.NotifyCafeteria, 162);
            other.Controls.Add(notifyReplies);
            other.Controls.Add(notifyClasses);
            other.Controls.Add(notifyEvents);
            other.Controls.Add(notifyCafeteria);
            Ui.StretchWidth(other, 24, notifyReplies, notifyClasses, notifyEvents, notifyCafeteria);
            grid.AddItem(other);

            // Privacy
            CardPanel privacy = Ui.Card(360, 150);
            privacy.Controls.Add(Ui.Heading("Privacy", 24, 22));
            showProfile = Check("Show my profile to other students", AppSettings.ShowProfile, 60);
            privacy.Controls.Add(showProfile);
            Ui.StretchWidth(privacy, 24, showProfile);
            privacy.Controls.Add(Ui.Lbl("Your name appears on your posts and replies.", Theme.SmallFont, Theme.TextMuted, 24, 98));
            grid.AddItem(privacy);

            // Account
            CardPanel account = Ui.Card(360, 210);
            account.Controls.Add(Ui.Heading("Account", 24, 22));
            Label signedIn = Ui.Lbl("Signed in as " + AppSettings.Email + (AppSettings.IsAdmin ? " (administrator)" : ""), Theme.SmallFont, Theme.TextMuted, 24, 62);
            signedIn.AutoSize = false;
            signedIn.AutoEllipsis = true;
            signedIn.Size = new Size(300, 18);
            Guna2Button changePassword = Ui.OutlineButton("Change password", 24, 92, 300);
            changePassword.Click += (s, e) => ChangePassword();
            Guna2Button signOut = Ui.DangerButton("Sign out", 24, 146, 300);
            signOut.Click += (s, e) => onSignOut();
            account.Controls.Add(signedIn);
            account.Controls.Add(changePassword);
            account.Controls.Add(signOut);
            Ui.StretchWidth(account, 24, signedIn, changePassword, signOut);
            grid.AddItem(account);

            Panel header = Ui.PageHeader("Settings", "Your student profile, interests and notifications.");
            Guna2Button save = Ui.PrimaryButton("Save changes", 0, 0, 170);
            save.Click += (s, e) => Save();
            header.Controls.Add(save);
            Ui.AttachRight(header, save, 28);

            Controls.Add(grid);
            Controls.Add(header);
        }

        private void Save()
        {
            string name = nameBox.Text.Trim();
            string number = studentNoBox.Text.Trim();
            string mail = emailBox.Text.Trim();

            if (name.Length == 0)
            {
                Warn("Please enter your full name.", "Missing information");
                nameBox.Focus();
                return;
            }

            if (number.Length == 0)
            {
                Warn("Please enter your student number.", "Missing information");
                studentNoBox.Focus();
                return;
            }

            if (!AuthService.IsValidEmail(mail))
            {
                Warn("Please enter a valid email address.", "Invalid email");
                emailBox.Focus();
                return;
            }

            // Administrator accounts have no faculty or year in the lists, so they may leave them as they are
            if (departmentBox.SelectedIndex < 0 && !AppSettings.IsAdmin)
            {
                Warn("Please choose your faculty or department.", "Missing information");
                departmentBox.Focus();
                return;
            }

            if (yearBox.SelectedIndex < 0 && !AppSettings.IsAdmin)
            {
                Warn("Please choose your year.", "Missing information");
                yearBox.Focus();
                return;
            }

            List<string> chosen = new List<string>();
            foreach (CheckBox box in interestBoxes)
            {
                if (box.Checked) chosen.Add(box.Text);
            }

            AppSettings.DisplayName = name;
            AppSettings.StudentNumber = number;
            AppSettings.Email = mail;
            if (departmentBox.SelectedIndex >= 0) AppSettings.Department = departmentBox.SelectedItem.ToString();
            if (yearBox.SelectedIndex >= 0) AppSettings.Year = yearBox.SelectedItem.ToString();
            AppSettings.Interests = string.Join(", ", chosen);
            AppSettings.NewPosts = newPostsOff.Checked ? AppSettings.NewPostsOff
                : newPostsDepartment.Checked ? AppSettings.NewPostsDepartment
                : AppSettings.NewPostsAll;
            AppSettings.NotifyReplies = notifyReplies.Checked;
            AppSettings.NotifyClasses = notifyClasses.Checked;
            AppSettings.NotifyEvents = notifyEvents.Checked;
            AppSettings.NotifyCafeteria = notifyCafeteria.Checked;
            AppSettings.ShowProfile = showProfile.Checked;

            if (AppSettings.Save())
            {
                MessageBox.Show("Your settings were saved.", "Settings saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                onSaved();
            }
            else
            {
                Warn(string.IsNullOrEmpty(AppSettings.LastError)
                    ? "Your settings could not be saved. Please try again."
                    : AppSettings.LastError, "Settings");
            }
        }

        private void ChangePassword()
        {
            using (ChangePasswordDialog dialog = new ChangePasswordDialog())
            {
                dialog.ShowDialog(FindForm());
            }
        }

        private static void Warn(string text, string title)
        {
            MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static CheckBox Check(string text, bool isChecked, int y)
        {
            return new CheckBox
            {
                Text = text,
                Checked = isChecked,
                Location = new Point(24, y),
                Size = new Size(300, 28),
                AutoSize = false,
                BackColor = Theme.Surface,
                ForeColor = Theme.TextDark,
                Font = Theme.BodyFont,
                Cursor = Cursors.Hand
            };
        }

        private static RadioButton Radio(string text, bool isChecked, int y)
        {
            return new RadioButton
            {
                Text = text,
                Checked = isChecked,
                Location = new Point(24, y),
                Size = new Size(300, 28),
                AutoSize = false,
                BackColor = Theme.Surface,
                ForeColor = Theme.TextDark,
                Font = Theme.BodyFont,
                Cursor = Cursors.Hand
            };
        }
    }
}
