using System;
using System.Windows.Forms;

namespace Kampus
{
    // The window for adding a new post or editing an existing one (Week 7: dialog with ShowDialog)
    public partial class PostForm : Form
    {
        private Post item;   // the post we are adding or editing

        // The page gives us the post: a new empty one (Add) or an existing one (Edit)
        public PostForm(Post item)
        {
            InitializeComponent();
            this.item = item;
        }

        // Fills the boxes with the values of the post
        private void PostForm_Load(object sender, EventArgs e)
        {
            if (item.Id == 0) Text = "Add post";
            else Text = "Edit post";

            cmbDepartment.Items.AddRange(KbuData.PostDepartments);
            cmbCategory.Items.AddRange(KbuData.PostCategories);
            txtTitle.Text = item.Title;
            cmbCategory.SelectedItem = item.Category;
            if (cmbCategory.SelectedIndex < 0) cmbCategory.SelectedIndex = 0;
            cmbDepartment.SelectedItem = item.Department;
            if (cmbDepartment.SelectedIndex < 0) cmbDepartment.SelectedIndex = 0;
            txtBody.Text = item.Body;
        }

        // Save: check the boxes, copy them into the post, close with OK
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
            item.Category = cmbCategory.SelectedItem.ToString();
            item.Department = cmbDepartment.SelectedItem.ToString();
            item.Body = txtBody.Text.Trim();

            DialogResult = DialogResult.OK;
        }
    }
}
