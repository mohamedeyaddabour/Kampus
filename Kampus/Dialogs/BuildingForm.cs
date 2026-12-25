using System;
using System.Windows.Forms;

namespace Kampus
{
    // The window for adding a new place or editing an existing one (Week 7: dialog with ShowDialog)
    public partial class BuildingForm : Form
    {
        private Building item;   // the place we are adding or editing

        // The page gives us the place: a new empty one (Add) or an existing one (Edit)
        public BuildingForm(Building item)
        {
            InitializeComponent();
            this.item = item;
        }

        // Fills the boxes with the values of the place
        private void BuildingForm_Load(object sender, EventArgs e)
        {
            if (item.Id == 0) Text = "Add place";
            else Text = "Edit place";

            cmbCategory.Items.AddRange(KbuData.BuildingCategories);
            txtName.Text = item.Name;
            cmbCategory.SelectedItem = item.Category;
            if (cmbCategory.SelectedIndex < 0) cmbCategory.SelectedIndex = 0;
            txtDescription.Text = item.Description;
            txtMapQuery.Text = item.MapQuery;
        }

        // Save: check the boxes, copy them into the place, close with OK
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Name is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (txtMapQuery.Text.Trim() == "")
            {
                MessageBox.Show("Map search text is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMapQuery.Focus();
                return;
            }

            item.Name = txtName.Text.Trim();
            item.Category = cmbCategory.SelectedItem.ToString();
            item.Description = txtDescription.Text.Trim();
            item.MapQuery = txtMapQuery.Text.Trim();

            DialogResult = DialogResult.OK;
        }
    }
}
