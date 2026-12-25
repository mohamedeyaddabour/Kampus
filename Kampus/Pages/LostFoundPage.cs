using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Kampus
{
    // The Lost & found page: a list of cards with search. Everyone can add. Students edit their own records; administrators may also delete.
    public partial class LostFoundPage : UserControl
    {
        public LostFoundPage()
        {
            InitializeComponent();
        }

        private void LostFoundPage_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;   // the Designer must not read the database

            LoadCards();
        }

        // Typing in the search box shows only the matching cards
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCards();
        }

        // "+ Report item": open the form with a new empty lost or found item, save it if the student pressed Save
        private void btnAdd_Click(object sender, EventArgs e)
        {
            LostItem newItem = new LostItem();

            using (LostItemForm form = new LostItemForm(newItem))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.LostItems.Add(newItem);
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
            LostItem item = DataStore.LostItems.GetById(card.RecordId);
            if (item == null) return;

            using (LostItemForm form = new LostItemForm(item))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.LostItems.Update(item);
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

            DialogResult answer = MessageBox.Show("Delete this lost or found item?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                DataStore.LostItems.Delete(card.RecordId);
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
        // The cards are created in code because there is one card per lost or found item (we do not know how many).
        private void LoadCards()
        {
            string query = txtSearch.Text.Trim();
            int shown = 0;

            grid.ClearItems();

            List<LostItem> items = new List<LostItem>(DataStore.LostItems.GetAll());
            items.Sort(Compare);

            foreach (LostItem item in items)
            {
                string title = (item.IsLost ? "LOST: " : "FOUND: ") + item.Title;
                string meta = item.Date.ToString("dd MMM yyyy") + " | " + item.Location;
                string body = (item.Contact.Length > 0 ? "Contact: " + item.Contact + ". " : "") + item.Description;

                string allText = title + " " + meta + " " + body;
                if (query.Length > 0 && allText.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0) continue;

                bool canEdit = item.StudentId > 0 && item.StudentId == Session.CurrentStudentId;
                bool canDelete = canEdit || Session.IsAdmin;   // an administrator may delete any (moderation)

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
            else lblEmpty.Text = "Nothing here yet. Click \"+ Report item\" to create the first one.";
            lblEmpty.Visible = shown == 0;

            grid.Rearrange();
        }

        // Sort order of the cards (when two are equal: the older record first)
        private static int Compare(LostItem a, LostItem b)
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
