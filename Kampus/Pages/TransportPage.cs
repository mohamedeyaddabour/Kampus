using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Kampus
{
    // The Transport page: a list of cards with search. Only administrators may add, edit or delete (the database checks this too).
    public partial class TransportPage : UserControl
    {
        public TransportPage()
        {
            InitializeComponent();
        }

        private void TransportPage_Load(object sender, EventArgs e)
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

        // "+ Add route": open the form with a new empty route, save it if the student pressed Save
        private void btnAdd_Click(object sender, EventArgs e)
        {
            TransportRoute newItem = new TransportRoute();

            using (TransportRouteForm form = new TransportRouteForm(newItem))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Routes.Add(newItem);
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
            TransportRoute item = DataStore.Routes.GetById(card.RecordId);
            if (item == null) return;

            using (TransportRouteForm form = new TransportRouteForm(item))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Routes.Update(item);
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

            DialogResult answer = MessageBox.Show("Delete this route?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                DataStore.Routes.Delete(card.RecordId);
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
        // The cards are created in code because there is one card per route (we do not know how many).
        private void LoadCards()
        {
            string query = txtSearch.Text.Trim();
            int shown = 0;

            grid.ClearItems();

            List<TransportRoute> items = new List<TransportRoute>(DataStore.Routes.GetAll());
            items.Sort(Compare);

            foreach (TransportRoute item in items)
            {
                string title = item.Name;
                string meta = item.Operator;
                string body = "Stops: " + item.Stops;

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
            else if (Session.IsAdmin) lblEmpty.Text = "Nothing here yet. Click \"+ Add route\" to create the first one.";
            else lblEmpty.Text = "Nothing here yet.";
            lblEmpty.Visible = shown == 0;

            grid.Rearrange();
        }

        // Sort order of the cards (when two are equal: the older record first)
        private static int Compare(TransportRoute a, TransportRoute b)
        {
            int result = string.Compare(a.Name, b.Name);
            if (result == 0) result = a.Id.CompareTo(b.Id);
            return result;
        }

        private void ShowSaveError(string message)
        {
            MessageBox.Show(message, "Could not save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
