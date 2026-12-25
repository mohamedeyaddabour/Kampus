using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Kampus
{
    // The Cafeteria menu page: a list of cards with search. Only administrators may add, edit or delete (the database checks this too).
    public partial class CafeteriaPage : UserControl
    {
        public CafeteriaPage()
        {
            InitializeComponent();
        }

        private void CafeteriaPage_Load(object sender, EventArgs e)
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

        // "+ Add menu": open the form with a new empty menu day, save it if the student pressed Save
        private void btnAdd_Click(object sender, EventArgs e)
        {
            MealDay newItem = new MealDay();

            using (MealDayForm form = new MealDayForm(newItem))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Meals.Add(newItem);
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
            MealDay item = DataStore.Meals.GetById(card.RecordId);
            if (item == null) return;

            using (MealDayForm form = new MealDayForm(item))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Meals.Update(item);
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

            DialogResult answer = MessageBox.Show("Delete this menu day?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                DataStore.Meals.Delete(card.RecordId);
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
        // The cards are created in code because there is one card per menu day (we do not know how many).
        private void LoadCards()
        {
            string query = txtSearch.Text.Trim();
            int shown = 0;

            grid.ClearItems();

            List<MealDay> items = new List<MealDay>(DataStore.Meals.GetAll());
            items.Sort(Compare);

            foreach (MealDay item in items)
            {
                string title = item.Day.ToString();
                string meta = "Lunch";
                string body = MealText(item);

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
            else if (Session.IsAdmin) lblEmpty.Text = "Nothing here yet. Click \"+ Add menu\" to create the first one.";
            else lblEmpty.Text = "Nothing here yet.";
            lblEmpty.Visible = shown == 0;

            grid.Rearrange();
        }

        // Sort order of the cards (when two are equal: the older record first)
        private static int Compare(MealDay a, MealDay b)
        {
            int result = (((int)a.Day + 6) % 7).CompareTo(((int)b.Day + 6) % 7);   // Monday first
            if (result == 0) result = a.Id.CompareTo(b.Id);
            return result;
        }

        // Joins the dishes of one day into one line
        private static string MealText(MealDay item)
        {
            string text = "";
            string[] parts = { item.Soup, item.MainDish, item.SideDish, item.Dessert };

            foreach (string part in parts)
            {
                if (string.IsNullOrWhiteSpace(part)) continue;
                if (text != "") text = text + "  |  ";
                text = text + part;
            }

            if (text == "") text = "Not entered yet.";
            return text;
        }

        private void ShowSaveError(string message)
        {
            MessageBox.Show(message, "Could not save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
