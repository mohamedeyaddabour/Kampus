using System;
using System.Windows.Forms;

namespace Kampus
{
    // The window for adding a new class or editing an existing one (Week 7: dialog with ShowDialog)
    public partial class CourseClassForm : Form
    {
        private CourseClass item;   // the class we are adding or editing

        // The page gives us the class: a new empty one (Add) or an existing one (Edit)
        public CourseClassForm(CourseClass item)
        {
            InitializeComponent();
            this.item = item;
        }

        // Fills the boxes with the values of the class
        private void CourseClassForm_Load(object sender, EventArgs e)
        {
            if (item.Id == 0) Text = "Add class";
            else Text = "Edit class";

            txtCode.Text = item.Code;
            txtName.Text = item.Name;
            cmbDay.SelectedItem = item.Day.ToString();
            dtpStart.Value = DateTime.Today + item.Start;
            dtpEnd.Value = DateTime.Today + item.End;
            txtRoom.Text = item.Room;
            txtInstructor.Text = item.Instructor;
        }

        // Save: check the boxes, copy them into the class, close with OK
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim() == "")
            {
                MessageBox.Show("Course code is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Focus();
                return;
            }

            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Course name is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            item.Code = txtCode.Text.Trim();
            item.Name = txtName.Text.Trim();
            item.Day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), cmbDay.SelectedItem.ToString());
            item.Start = new TimeSpan(dtpStart.Value.Hour, dtpStart.Value.Minute, 0);
            item.End = new TimeSpan(dtpEnd.Value.Hour, dtpEnd.Value.Minute, 0);
            item.Room = txtRoom.Text.Trim();
            item.Instructor = txtInstructor.Text.Trim();

            DialogResult = DialogResult.OK;
        }
    }
}
