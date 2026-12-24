using System;
using System.Windows.Forms;

namespace Kampus
{
    // The window for adding a new announcement or editing an existing one (Week 7: dialog with ShowDialog)
    public partial class AnnouncementForm : Form
    {
        private Announcement item;   // the announcement we are adding or editing

        // The page gives us the announcement: a new empty one (Add) or an existing one (Edit)
        public AnnouncementForm(Announcement item)
        {
            InitializeComponent();
            this.item = item;
        }

        // Fills the boxes with the values of the announcement
        private void AnnouncementForm_Load(object sender, EventArgs e)
        {
            if (item.Id == 0) Text = "Add announcement";
            else Text = "Edit announcement";

            txtTitle.Text = item.Title;
            dtpDate.Value = item.Date;
            txtSource.Text = item.Source;
            txtBody.Text = item.Body;
        }

        // Save: check the boxes, copy them into the announcement, close with OK
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text.Trim() == "")
            {
                MessageBox.Show("Title is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (txtBody.Text.Trim() == "")
            {
                MessageBox.Show("Message is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBody.Focus();
                return;
            }

            item.Title = txtTitle.Text.Trim();
            item.Date = dtpDate.Value.Date;
            item.Source = txtSource.Text.Trim();
            item.Body = txtBody.Text.Trim();

            DialogResult = DialogResult.OK;
        }
    }
}
