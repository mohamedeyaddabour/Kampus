using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Kampus
{
    // The Announcements page: a list of cards with search. Only administrators may add, edit or delete (the database checks this too).
    public partial class AnnouncementsPage : UserControl
    {
        public AnnouncementsPage()
        {
            InitializeComponent();
        }

        private void AnnouncementsPage_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;   // the Designer must not read the database

            btnAdd.Visible = Session.IsAdmin;
            LoadCards();
        }

        // Typing in the search box shows only the matching cards
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCards();
        }

        // "+ Add announcement": open the form with a new empty announcement, save it if the student pressed Save
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Announcement newItem = new Announcement();

            using (AnnouncementForm form = new AnnouncementForm(newItem))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Announcements.Add(newItem);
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
            Announcement item = DataStore.Announcements.GetById(card.RecordId);
            if (item == null) return;

            using (AnnouncementForm form = new AnnouncementForm(item))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Announcements.Update(item);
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

            DialogResult answer = MessageBox.Show("Delete this announcement?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                DataStore.Announcements.Delete(card.RecordId);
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

        // Rebuilds all cards from the database, using the text in the search box.
        // The cards are created in code because there is one card per announcement (we do not know how many).
        private void LoadCards()
        {
            string query = txtSearch.Text.Trim();
            int shown = 0;

            grid.ClearItems();

            List<Announcement> items = new List<Announcement>(DataStore.Announcements.GetAll());
            items.Sort(Compare);

            foreach (Announcement item in items)
            {
                string title = item.Title;
                string meta = item.Date.ToString("dd MMM yyyy") + (item.Source.Length > 0 ? " | " + item.Source : "");
                string body = item.Body;

                string allText = title + " " + meta + " " + body;
                if (query.Length > 0 && allText.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0) continue;

                bool canEdit = Session.IsAdmin;
                bool canDelete = Session.IsAdmin;

                RecordCard card = new RecordCard();
                card.RecordId = item.Id;
                card.SetText(title, meta, body);
                card.ShowButtons("", canEdit, canDelete);
                card.EditClicked += card_EditClicked;
                card.DeleteClicked += card_DeleteClicked;

                grid.AddItem(card);
                shown++;
            }

            if (query.Length > 0) lblEmpty.Text = "No results for \"" + query + "\".";
            else if (Session.IsAdmin) lblEmpty.Text = "Nothing here yet. Click \"+ Add announcement\" to create the first one.";
            else lblEmpty.Text = "Nothing here yet.";
            lblEmpty.Visible = shown == 0;

            grid.Rearrange();
        }

        // Sort order of the cards (when two are equal: the older record first)
        private static int Compare(Announcement a, Announcement b)
        {
            int result = b.Date.CompareTo(a.Date);
            if (result == 0) result = a.Id.CompareTo(b.Id);
            return result;
        }

        private void ShowSaveError(string message)
        {
            MessageBox.Show(message, "Could not save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
