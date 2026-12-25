using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Kampus
{
    // The Notifications page: a list of cards with search. Read-only list.
    public partial class NotificationsPage : UserControl
    {
        public NotificationsPage()
        {
            InitializeComponent();
        }

        private void NotificationsPage_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;   // the Designer must not read the database

            lblBanner.Text = Describe();
            LoadCards();
        }

        // Typing in the search box shows only the matching cards
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCards();
        }

        // The "Open" button of a card: show the post with its replies
        private void card_ExtraClicked(object sender, EventArgs e)
        {
            RecordCard card = (RecordCard)sender;
            Post post = DataStore.Posts.GetById(card.RecordId);
            if (post == null) return;

            bool changed;
            using (PostDetailForm form = new PostDetailForm(post))
            {
                form.ShowDialog(FindForm());
                changed = form.Changed;
            }

            // The student wrote a reply: save the post with its new reply
            if (changed)
            {
                try
                {
                    DataStore.Posts.Update(post);
                }
                catch (DataAccessException ex)
                {
                    ShowSaveError(ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    ShowSaveError(ex.Message);
                }
            }

            LoadCards();
        }

        // Rebuilds all cards from the database, using the text in the search box.
        // The cards are created in code because there is one card per post (we do not know how many).
        private void LoadCards()
        {
            string query = txtSearch.Text.Trim();
            int shown = 0;

            grid.ClearItems();

            List<Post> items = new List<Post>(GetNotificationPosts());
            items.Sort(Compare);

            foreach (Post item in items)
            {
                string title = item.Title;
                string meta = item.Category + " | " + item.Department + " | " + item.Replies.Count + " replies | " + item.CreatedAt.ToString("dd MMM yyyy");
                string body = item.Body;

                string allText = title + " " + meta + " " + body;
                if (query.Length > 0 && allText.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0) continue;

                bool canEdit = false;
                bool canDelete = false;

                RecordCard card = new RecordCard();
                card.RecordId = item.Id;
                card.SetText(title, meta, body);
                card.ShowButtons("Open", canEdit, canDelete);
                card.ExtraClicked += card_ExtraClicked;

                grid.AddItem(card);
                shown++;
            }

            if (query.Length > 0) lblEmpty.Text = "No results for \"" + query + "\".";
            else lblEmpty.Text = "Nothing here yet.";
            lblEmpty.Visible = shown == 0;

            grid.Rearrange();
        }

        // Sort order of the cards (when two are equal: the older record first)
        private static int Compare(Post a, Post b)
        {
            int result = b.CreatedAt.CompareTo(a.CreatedAt);
            if (result == 0) result = a.Id.CompareTo(b.Id);
            return result;
        }

        // The posts that match the student's new-post setting (none, all, or only the department)
        private static List<Post> GetNotificationPosts()
        {
            List<Post> result = new List<Post>();
            if (AppSettings.NewPosts == AppSettings.NewPostsOff) return result;

            foreach (Post post in DataStore.Posts.GetAll())
            {
                if (AppSettings.NewPosts == AppSettings.NewPostsDepartment
                    && post.Department != AppSettings.Department
                    && post.Department != "All departments") continue;

                result.Add(post);
            }
            return result;
        }

        // The sentence in the blue strip
        private static string Describe()
        {
            if (AppSettings.NewPosts == AppSettings.NewPostsOff)
                return "New-post notifications are off. You can turn them on in Settings.";

            if (AppSettings.NewPosts == AppSettings.NewPostsDepartment)
            {
                string department = AppSettings.Department;
                if (string.IsNullOrWhiteSpace(department)) department = "your department";
                return "Showing posts from " + department + " and posts for all departments.";
            }

            return "Showing all new posts. You can change this in Settings.";
        }

        private void ShowSaveError(string message)
        {
            MessageBox.Show(message, "Could not save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
