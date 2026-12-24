using System;
using System.Windows.Forms;

namespace Kampus
{
    // The window for adding a new problem or editing an existing one (Week 7: dialog with ShowDialog)
    public partial class ProblemForm : Form
    {
        private Problem item;   // the problem we are adding or editing

        // The page gives us the problem: a new empty one (Add) or an existing one (Edit)
        public ProblemForm(Problem item)
        {
            InitializeComponent();
            this.item = item;
        }

        // Fills the boxes with the values of the problem
        private void ProblemForm_Load(object sender, EventArgs e)
        {
            if (item.Id == 0) Text = "Add problem";
            else Text = "Edit problem";

            cmbCategory.Items.AddRange(KbuData.ProblemCategories);
            txtTitle.Text = item.Title;
            cmbCategory.SelectedItem = item.Category;
            if (cmbCategory.SelectedIndex < 0) cmbCategory.SelectedIndex = 0;
            txtSolution.Text = item.Solution;
        }

        // Save: check the boxes, copy them into the problem, close with OK
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text.Trim() == "")
            {
                MessageBox.Show("Problem is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (txtSolution.Text.Trim() == "")
            {
                MessageBox.Show("Solution is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSolution.Focus();
                return;
            }

            item.Title = txtTitle.Text.Trim();
            item.Category = cmbCategory.SelectedItem.ToString();
            item.Solution = txtSolution.Text.Trim();

            DialogResult = DialogResult.OK;
        }
    }
}
