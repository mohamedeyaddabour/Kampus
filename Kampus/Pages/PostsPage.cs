using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Kampus
{
    // The Community posts page: a list of cards with search. Everyone can add. Students edit their own records; administrators may also delete.
    public partial class PostsPage : UserControl
    {
        public PostsPage()
        {
            InitializeComponent();
        }

        private void PostsPage_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;   // the Designer must not read the database

            LoadCards();
        }

        // Typing in the search box shows only the matching cards
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCards();
        }

        // "+ Ask for help": open the form with a new empty post, save it if the student pressed Save
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Post newItem = new Post { Author = AppSettings.DisplayName, CreatedAt = DateTime.Now };

            using (PostForm form = new PostForm(newItem))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Posts.Add(newItem);
            }
            catch (DataAccessException ex)
            {
                ShowSaveError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowSaveError(ex.Message);
            }

            LoadCards();
        }

        // The "Edit" button of a card
        private void card_EditClicked(object sender, EventArgs e)
        {
            RecordCard card = (RecordCard)sender;
            Post item = DataStore.Posts.GetById(card.RecordId);
            if (item == null) return;

            using (PostForm form = new PostForm(item))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Posts.Update(item);
            }
            catch (DataAccessException ex)
            {
                ShowSaveError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowSaveError(ex.Message);
            }

            LoadCards();
        }

        // The "Delete" button of a card
        private void card_DeleteClicked(object sender, EventArgs e)
        {
            RecordCard card = (RecordCard)sender;

            DialogResult answer = MessageBox.Show("Delete this post?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                DataStore.Posts.Delete(card.RecordId);
            }
            catch (DataAccessException ex)
            {
                ShowSaveError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowSaveError(ex.Message);
            }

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

            List<Post> items = new List<Post>(DataStore.Posts.GetAll());
            items.Sort(Compare);

            foreach (Post item in items)
            {
                string title = item.Title;
                string meta = item.Category + " | " + item.Department + " | " + item.Replies.Count + " replies | " + item.CreatedAt.ToString("dd MMM yyyy");
                string body = item.Body;

                string allText = title + " " + meta + " " + body;
                if (query.Length > 0 && allText.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0) continue;

                bool canEdit = item.StudentId > 0 && item.StudentId == Session.CurrentStudentId;
                bool canDelete = canEdit || Session.IsAdmin;   // an administrator may delete any (moderation)

                RecordCard card = new RecordCard();
                card.RecordId = item.Id;
                card.SetText(title, meta, body);
                card.ShowButtons("Open", canEdit, canDelete);
                card.EditClicked += card_EditClicked;
                card.DeleteClicked += card_DeleteClicked;
                card.ExtraClicked += card_ExtraClicked;

                grid.AddItem(card);
                shown++;
            }

            if (query.Length > 0) lblEmpty.Text = "No results for \"" + query + "\".";
            else lblEmpty.Text = "Nothing here yet. Click \"+ Ask for help\" to create the first one.";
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

        private void ShowSaveError(string message)
        {
            MessageBox.Show(message, "Could not save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
