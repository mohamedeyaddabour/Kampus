using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Kampus
{
    // Student profile, interests, notifications, privacy and account
    public partial class SettingsPage : UserControl
    {
        private Action onSignOut;   // asks the main window to log out
        private Action onSaved;     // asks the main window to refresh the name and avatar

        public SettingsPage(Action onSignOut, Action onSaved)
        {
            InitializeComponent();
            this.onSignOut = onSignOut;
            this.onSaved = onSaved;
        }

        // Puts the saved settings of the student into the boxes
        private void SettingsPage_Load(object sender, EventArgs e)
        {
            txtName.Text = AppSettings.DisplayName;
            txtStudentNo.Text = AppSettings.StudentNumber;
            txtEmail.Text = AppSettings.Email;

            cmbDepartment.Items.AddRange(AppSettings.Departments);
            cmbYear.Items.AddRange(AppSettings.Years);
            cmbDepartment.SelectedIndex = Array.IndexOf(AppSettings.Departments, AppSettings.Department);
            cmbYear.SelectedIndex = Array.IndexOf(AppSettings.Years, AppSettings.Year);

            // Tick the interests that the student chose before
            List<string> chosen = AppSettings.InterestList();
            foreach (Control control in cardInterests.Controls)
            {
                CheckBox box = control as CheckBox;
                if (box != null) box.Checked = chosen.Contains(box.Text);
            }

            if (AppSettings.NewPosts == AppSettings.NewPostsOff) rdoNewPostsOff.Checked = true;
            else if (AppSettings.NewPosts == AppSettings.NewPostsDepartment) rdoNewPostsDepartment.Checked = true;
            else rdoNewPostsAll.Checked = true;

            chkNotifyReplies.Checked = AppSettings.NotifyReplies;
            chkNotifyClasses.Checked = AppSettings.NotifyClasses;
            chkNotifyEvents.Checked = AppSettings.NotifyEvents;
            chkNotifyCafeteria.Checked = AppSettings.NotifyCafeteria;
            chkShowProfile.Checked = AppSettings.ShowProfile;

            lblSignedIn.Text = "Signed in as " + AppSettings.Email;
            if (AppSettings.IsAdmin) lblSignedIn.Text = lblSignedIn.Text + " (administrator)";
        }

        // "Save changes": check the boxes, copy them into AppSettings, save to the database
        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string number = txtStudentNo.Text.Trim();
            string mail = txtEmail.Text.Trim();

            if (name.Length == 0)
            {
                Warn("Please enter your full name.", "Missing information");
                txtName.Focus();
                return;
            }

            if (number.Length == 0)
            {
                Warn("Please enter your student number.", "Missing information");
                txtStudentNo.Focus();
                return;
            }

            if (!AuthService.IsValidEmail(mail))
            {
                Warn("Please enter a valid email address.", "Invalid email");
                txtEmail.Focus();
                return;
            }

            // Administrator accounts have no faculty or year in the lists, so they may leave them as they are
            if (cmbDepartment.SelectedIndex < 0 && !AppSettings.IsAdmin)
            {
                Warn("Please choose your faculty or department.", "Missing information");
                cmbDepartment.Focus();
                return;
            }

            if (cmbYear.SelectedIndex < 0 && !AppSettings.IsAdmin)
            {
                Warn("Please choose your year.", "Missing information");
                cmbYear.Focus();
                return;
            }

            List<string> chosen = new List<string>();
            foreach (Control control in cardInterests.Controls)
            {
                CheckBox box = control as CheckBox;
                if (box != null && box.Checked) chosen.Add(box.Text);
            }

            AppSettings.DisplayName = name;
            AppSettings.StudentNumber = number;
            AppSettings.Email = mail;
            if (cmbDepartment.SelectedIndex >= 0) AppSettings.Department = cmbDepartment.SelectedItem.ToString();
            if (cmbYear.SelectedIndex >= 0) AppSettings.Year = cmbYear.SelectedItem.ToString();
            AppSettings.Interests = string.Join(", ", chosen);

            if (rdoNewPostsOff.Checked) AppSettings.NewPosts = AppSettings.NewPostsOff;
            else if (rdoNewPostsDepartment.Checked) AppSettings.NewPosts = AppSettings.NewPostsDepartment;
            else AppSettings.NewPosts = AppSettings.NewPostsAll;

            AppSettings.NotifyReplies = chkNotifyReplies.Checked;
            AppSettings.NotifyClasses = chkNotifyClasses.Checked;
            AppSettings.NotifyEvents = chkNotifyEvents.Checked;
            AppSettings.NotifyCafeteria = chkNotifyCafeteria.Checked;
            AppSettings.ShowProfile = chkShowProfile.Checked;

            if (AppSettings.Save())
            {
                MessageBox.Show("Your settings were saved.", "Settings saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                onSaved();
            }
            else if (string.IsNullOrEmpty(AppSettings.LastError))
            {
                Warn("Your settings could not be saved. Please try again.", "Settings");
            }
            else
            {
                Warn(AppSettings.LastError, "Settings");
            }
        }

        // "Change password": open the small password window
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            using (ChangePasswordForm form = new ChangePasswordForm())
            {
                form.ShowDialog(FindForm());
            }
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            onSignOut();
        }

        private static void Warn(string text, string title)
        {
            MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
