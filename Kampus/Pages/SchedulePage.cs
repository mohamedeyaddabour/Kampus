using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Kampus
{
    // The Class schedule page: a list of cards with search. Every student sees and manages only their own records.
    public partial class SchedulePage : UserControl
    {
        public SchedulePage()
        {
            InitializeComponent();
        }

        private void SchedulePage_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;   // the Designer must not read the database

            LoadCards();
        }

        // Typing in the search box shows only the matching cards
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCards();
        }

        // "+ Add class": open the form with a new empty class, save it if the student pressed Save
        private void btnAdd_Click(object sender, EventArgs e)
        {
            CourseClass newItem = new CourseClass();

            using (CourseClassForm form = new CourseClassForm(newItem))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Classes.Add(newItem);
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
            CourseClass item = DataStore.Classes.GetById(card.RecordId);
            if (item == null) return;

            using (CourseClassForm form = new CourseClassForm(item))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            try
            {
                DataStore.Classes.Update(item);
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

            DialogResult answer = MessageBox.Show("Delete this class?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                DataStore.Classes.Delete(card.RecordId);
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
        // The cards are created in code because there is one card per class (we do not know how many).
        private void LoadCards()
        {
            string query = txtSearch.Text.Trim();
            int shown = 0;

            grid.ClearItems();

            List<CourseClass> items = new List<CourseClass>(DataStore.Classes.GetAll());
            items.Sort(Compare);

            foreach (CourseClass item in items)
            {
                string title = item.Code + " " + item.Name;
                string meta = item.Day + " " + item.Start.ToString(@"hh\:mm") + " - " + item.End.ToString(@"hh\:mm");
                string body = "Room: " + item.Room + "   Instructor: " + item.Instructor;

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
            else lblEmpty.Text = "Nothing here yet. Click \"+ Add class\" to create the first one.";
            lblEmpty.Visible = shown == 0;

            grid.Rearrange();
        }

        // Sort order of the cards (when two are equal: the older record first)
        private static int Compare(CourseClass a, CourseClass b)
        {
            int result = (((int)a.Day + 6) % 7).CompareTo(((int)b.Day + 6) % 7);   // Monday first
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
