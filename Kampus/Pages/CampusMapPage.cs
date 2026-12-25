using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Kampus
{
    // The Campus map page: a list of cards with search. Only administrators may add, edit or delete (the database checks this too).
    public partial class CampusMapPage : UserControl
    {
        public CampusMapPage()
        {
            InitializeComponent();
        }

        private void CampusMapPage_Load(object sender, EventArgs e)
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

        // "+ Add place": open the form with a new empty place, save it if the student pressed Save
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Building newItem = new Building();

            using (BuildingForm form = new BuildingForm(newItem))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Buildings.Add(newItem);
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
            Building item = DataStore.Buildings.GetById(card.RecordId);
            if (item == null) return;

            using (BuildingForm form = new BuildingForm(item))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Buildings.Update(item);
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

            DialogResult answer = MessageBox.Show("Delete this place?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                DataStore.Buildings.Delete(card.RecordId);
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

        // The "Open in Maps" button of a card
        private void card_ExtraClicked(object sender, EventArgs e)
        {
            RecordCard card = (RecordCard)sender;
            Building place = DataStore.Buildings.GetById(card.RecordId);
            if (place == null) return;

            Ui.OpenUrl(Ui.MapsUrl(place.MapQuery));
        }

        // Rebuilds all cards from the database, using the text in the search box.
        // The cards are created in code because there is one card per place (we do not know how many).
        private void LoadCards()
        {
            string query = txtSearch.Text.Trim();
            int shown = 0;

            grid.ClearItems();

            List<Building> items = new List<Building>(DataStore.Buildings.GetAll());
            items.Sort(Compare);

            foreach (Building item in items)
            {
                string title = item.Name;
                string meta = item.Category;
                string body = item.Description;

                string allText = title + " " + meta + " " + body;
                if (query.Length > 0 && allText.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0) continue;

                bool canEdit = Session.IsAdmin;
                bool canDelete = Session.IsAdmin;

                RecordCard card = new RecordCard();
                card.RecordId = item.Id;
                card.SetText(title, meta, body);
                card.ShowButtons("Open in Maps", canEdit, canDelete);
                card.EditClicked += card_EditClicked;
                card.DeleteClicked += card_DeleteClicked;
                card.ExtraClicked += card_ExtraClicked;

                grid.AddItem(card);
                shown++;
            }

            if (query.Length > 0) lblEmpty.Text = "No results for \"" + query + "\".";
            else if (Session.IsAdmin) lblEmpty.Text = "Nothing here yet. Click \"+ Add place\" to create the first one.";
            else lblEmpty.Text = "Nothing here yet.";
            lblEmpty.Visible = shown == 0;

            grid.Rearrange();
        }

        // Sort order of the cards (when two are equal: the older record first)
        private static int Compare(Building a, Building b)
        {
            int result = string.Compare(a.Category, b.Category);
            if (result == 0) result = string.Compare(a.Name, b.Name);
            if (result == 0) result = a.Id.CompareTo(b.Id);
            return result;
        }

        private void ShowSaveError(string message)
        {
            MessageBox.Show(message, "Could not save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
