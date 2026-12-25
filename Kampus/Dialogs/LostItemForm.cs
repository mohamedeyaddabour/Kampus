using System;
using System.Windows.Forms;

namespace Kampus
{
    // The window for adding a new lost or found item or editing an existing one (Week 7: dialog with ShowDialog)
    public partial class LostItemForm : Form
    {
        private LostItem item;   // the lost or found item we are adding or editing

        // The page gives us the lost or found item: a new empty one (Add) or an existing one (Edit)
        public LostItemForm(LostItem item)
        {
            InitializeComponent();
            this.item = item;
        }

        // Fills the boxes with the values of the lost or found item
        private void LostItemForm_Load(object sender, EventArgs e)
        {
            if (item.Id == 0) Text = "Add lost or found item";
            else Text = "Edit lost or found item";

            cmbType.SelectedItem = item.IsLost ? "Lost" : "Found";
            txtTitle.Text = item.Title;
            txtLocation.Text = item.Location;
            dtpDate.Value = item.Date;
            txtContact.Text = item.Contact;
            txtDescription.Text = item.Description;
        }

        // Save: check the boxes, copy them into the lost or found item, close with OK
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text.Trim() == "")
            {
                MessageBox.Show("Item is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (txtLocation.Text.Trim() == "")
            {
                MessageBox.Show("Where is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLocation.Focus();
                return;
            }

            item.IsLost = cmbType.SelectedItem.ToString() == "Lost";
            item.Title = txtTitle.Text.Trim();
            item.Location = txtLocation.Text.Trim();
            item.Date = dtpDate.Value.Date;
            item.Contact = txtContact.Text.Trim();
            item.Description = txtDescription.Text.Trim();

            DialogResult = DialogResult.OK;
        }
    }
}
