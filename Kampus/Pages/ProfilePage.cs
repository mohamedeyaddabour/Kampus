using System;
using System.Windows.Forms;

namespace Kampus
{
    // The student's information, read from the saved settings
    public partial class ProfilePage : UserControl
    {
        private Action onEdit;   // opens the Settings page

        public ProfilePage(Action onEdit)
        {
            InitializeComponent();
            this.onEdit = onEdit;
        }

        // Puts the saved information of the student into the labels
        private void ProfilePage_Load(object sender, EventArgs e)
        {
            btnAvatar.Text = Ui.Initial();
            lblName.Text = AppSettings.DisplayName;
            lblLine.Text = HeroLine();

            lblNumber.Text = OrFallback(AppSettings.StudentNumber, "Not set");
            lblEmail.Text = AppSettings.Email;
            lblDepartment.Text = OrFallback(AppSettings.Department, "Not set");
            lblYear.Text = OrFallback(AppSettings.Year, "Not set");

            lblAreas.Text = OrFallback(AppSettings.Interests, "None selected");

            if (AppSettings.NewPosts == AppSettings.NewPostsOff) lblNewPosts.Text = "Off";
            else if (AppSettings.NewPosts == AppSettings.NewPostsDepartment) lblNewPosts.Text = "Only posts from my department";
            else lblNewPosts.Text = "All new posts";
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            onEdit();
        }

        // The grey line under the name, for example "Administrator | Computer Engineering | 2nd year"
        private static string HeroLine()
        {
            string role = "";
            if (AppSettings.IsAdmin) role = "Administrator | ";

            if (string.IsNullOrWhiteSpace(AppSettings.Department))
            {
                if (AppSettings.IsAdmin) return "Administrator account";
                return "Student account";
            }

            if (string.IsNullOrWhiteSpace(AppSettings.Year)) return role + AppSettings.Department;
            return role + AppSettings.Department + " | " + AppSettings.Year;
        }

        // Shows the fallback text when the value is empty
        private static string OrFallback(string value, string fallback)
        {
            if (string.IsNullOrWhiteSpace(value)) return fallback;
            return value;
        }
    }
}
