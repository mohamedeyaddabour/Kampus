using System;
using System.Windows.Forms;

namespace Kampus
{
    // The window for adding a new event or editing an existing one (Week 7: dialog with ShowDialog)
    public partial class EventForm : Form
    {
        private CampusEvent item;   // the event we are adding or editing

        // The page gives us the event: a new empty one (Add) or an existing one (Edit)
        public EventForm(CampusEvent item)
        {
            InitializeComponent();
            this.item = item;
        }

        // Fills the boxes with the event's values
        private void EventForm_Load(object sender, EventArgs e)
        {
            if (item.Id == 0) Text = "Add event";
            else Text = "Edit event";

            cmbCategory.Items.AddRange(KbuData.EventCategories);

            txtTitle.Text = item.Title;
            dtpDate.Value = item.Date;
            txtLocation.Text = item.Location;
            txtDescription.Text = item.Description;

            cmbCategory.SelectedItem = item.Category;
            if (cmbCategory.SelectedIndex < 0) cmbCategory.SelectedIndex = 0;
        }

        // Save: check the boxes, copy them into the event, close with OK
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text.Trim() == "")
            {
                MessageBox.Show("Title is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (txtLocation.Text.Trim() == "")
            {
                MessageBox.Show("Location is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLocation.Focus();
                return;
            }

            item.Title = txtTitle.Text.Trim();
            item.Date = dtpDate.Value.Date;
            item.Location = txtLocation.Text.Trim();
            item.Category = cmbCategory.SelectedItem.ToString();
            item.Description = txtDescription.Text.Trim();

            DialogResult = DialogResult.OK;
        }
    }
}
