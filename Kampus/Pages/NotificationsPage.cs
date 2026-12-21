using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kampus
{
    // The posts that match the student's new-post setting (none, all, or only the department)
    public class NotificationsPage : PostsPage
    {
        protected override string Heading { get { return "Notifications"; } }
        protected override string Subheading { get { return "New posts that match your notification settings."; } }
        protected override bool ReadOnly { get { return true; } }

        protected override Panel InfoPanel()
        {
            return Ui.Banner(Describe());
        }

        protected override IEnumerable<Post> Source()
        {
            if (AppSettings.NewPosts == AppSettings.NewPostsOff)
                return new Post[0];

            if (AppSettings.NewPosts == AppSettings.NewPostsDepartment)
                return Repository.GetAll().Where(p =>
                    p.Department == AppSettings.Department || p.Department == "All departments");

            return Repository.GetAll();
        }

        private static string Describe()
        {
            if (AppSettings.NewPosts == AppSettings.NewPostsOff)
                return "New-post notifications are off. You can turn them on in Settings.";

            if (AppSettings.NewPosts == AppSettings.NewPostsDepartment)
            {
                string department = string.IsNullOrWhiteSpace(AppSettings.Department)
                    ? "your department" : AppSettings.Department;
                return "Showing posts from " + department + " and posts for all departments.";
            }

            return "Showing all new posts. You can change this in Settings.";
        }
    }
}
