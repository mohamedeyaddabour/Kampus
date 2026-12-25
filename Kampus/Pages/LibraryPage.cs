using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Kampus
{
    // The Library & study rooms page: a list of cards with search. Every student sees and manages only their own records.
    public partial class LibraryPage : UserControl
    {
        public LibraryPage()
        {
            InitializeComponent();
        }

        private void LibraryPage_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;   // the Designer must not read the database

            LoadCards();
        }

        // Typing in the search box shows only the matching cards
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCards();
        }

        // "+ Book a room": open the form with a new empty booking, save it if the student pressed Save
        private void btnAdd_Click(object sender, EventArgs e)
        {
            LibraryBooking newItem = new LibraryBooking();

            using (LibraryBookingForm form = new LibraryBookingForm(newItem))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Bookings.Add(newItem);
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
            LibraryBooking item = DataStore.Bookings.GetById(card.RecordId);
            if (item == null) return;

            using (LibraryBookingForm form = new LibraryBookingForm(item))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Bookings.Update(item);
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

            DialogResult answer = MessageBox.Show("Delete this booking?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                DataStore.Bookings.Delete(card.RecordId);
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
        // The cards are created in code because there is one card per booking (we do not know how many).
        private void LoadCards()
        {
            string query = txtSearch.Text.Trim();
            int shown = 0;

            grid.ClearItems();

            List<LibraryBooking> items = new List<LibraryBooking>(DataStore.Bookings.GetAll());
            items.Sort(Compare);

            foreach (LibraryBooking item in items)
            {
                string title = item.Room;
                string meta = item.Date.ToString("dd MMM yyyy") + " | " + item.Start.ToString(@"hh\:mm") + " - " + item.End.ToString(@"hh\:mm");
                string body = "Booked by " + item.BookedBy + (item.Purpose.Length > 0 ? " - " + item.Purpose : "");

                string allText = title + " " + meta + " " + body;
                if (query.Length > 0 && allText.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0) continue;

                bool canEdit = true;
                bool canDelete = true;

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
            else lblEmpty.Text = "Nothing here yet. Click \"+ Book a room\" to create the first one.";
            lblEmpty.Visible = shown == 0;

            grid.Rearrange();
        }

        // Sort order of the cards (when two are equal: the older record first)
        private static int Compare(LibraryBooking a, LibraryBooking b)
        {
            int result = a.Date.CompareTo(b.Date);
            if (result == 0) result = a.Start.CompareTo(b.Start);
            if (result == 0) result = a.Id.CompareTo(b.Id);
            return result;
        }

        private void ShowSaveError(string message)
        {
            MessageBox.Show(message, "Could not save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
