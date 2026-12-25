using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Kampus
{
    // The Events page: a list of cards with search, Add, Edit and Delete.
    // Only administrators may add, edit or delete events (the database checks this too).
    public partial class EventsPage : UserControl
    {
        public EventsPage()
        {
            InitializeComponent();
        }

        private void EventsPage_Load(object sender, EventArgs e)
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

        // "+ Add event": open the form with a new empty event, save it if the student pressed Save
        private void btnAdd_Click(object sender, EventArgs e)
        {
            CampusEvent newEvent = new CampusEvent();

            using (EventForm form = new EventForm(newEvent))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Events.Add(newEvent);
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
            CampusEvent item = DataStore.Events.GetById(card.RecordId);
            if (item == null) return;

            using (EventForm form = new EventForm(item))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Events.Update(item);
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

            DialogResult answer = MessageBox.Show("Delete this event?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                DataStore.Events.Delete(card.RecordId);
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
        // The cards are created in code because there is one card per event (we do not know how many).
        private void LoadCards()
        {
            string query = txtSearch.Text.Trim();
            int shown = 0;

            grid.ClearItems();

            List<CampusEvent> events = new List<CampusEvent>(DataStore.Events.GetAll());
            events.Sort(CompareByDate);

            foreach (CampusEvent item in events)
            {
                string meta = item.Date.ToString("dd MMM yyyy") + " | " + item.Location + " | " + item.Category;

                string allText = item.Title + " " + meta + " " + item.Description;
                if (query.Length > 0 && allText.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0) continue;

                RecordCard card = new RecordCard();
                card.RecordId = item.Id;
                card.SetText(item.Title, meta, item.Description);
                card.ShowButtons("", Session.IsAdmin, Session.IsAdmin);
                card.EditClicked += card_EditClicked;
                card.DeleteClicked += card_DeleteClicked;

                grid.AddItem(card);
                shown++;
            }

            if (query.Length > 0) lblEmpty.Text = "No results for \"" + query + "\".";
            else if (Session.IsAdmin) lblEmpty.Text = "Nothing here yet. Click \"+ Add event\" to create the first one.";
            else lblEmpty.Text = "Nothing here yet.";
            lblEmpty.Visible = shown == 0;

            grid.Rearrange();
        }

        // Earliest event first (same date: the older record first)
        private static int CompareByDate(CampusEvent a, CampusEvent b)
        {
            int result = a.Date.CompareTo(b.Date);
            if (result == 0) result = a.Id.CompareTo(b.Id);
            return result;
        }

        private void ShowSaveError(string message)
        {
            MessageBox.Show(message, "Could not save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
