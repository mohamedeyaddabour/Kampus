using System;
using System.Windows.Forms;

namespace Kampus
{
    // The window for adding a new menu day or editing an existing one (Week 7: dialog with ShowDialog)
    public partial class MealDayForm : Form
    {
        private MealDay item;   // the menu day we are adding or editing

        // The page gives us the menu day: a new empty one (Add) or an existing one (Edit)
        public MealDayForm(MealDay item)
        {
            InitializeComponent();
            this.item = item;
        }

        // Fills the boxes with the values of the menu day
        private void MealDayForm_Load(object sender, EventArgs e)
        {
            if (item.Id == 0) Text = "Add menu day";
            else Text = "Edit menu day";

            cmbDay.SelectedItem = item.Day.ToString();
            txtSoup.Text = item.Soup;
            txtMainDish.Text = item.MainDish;
            txtSideDish.Text = item.SideDish;
            txtDessert.Text = item.Dessert;
        }

        // Save: check the boxes, copy them into the menu day, close with OK
        private void btnSave_Click(object sender, EventArgs e)
        {
            item.Day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), cmbDay.SelectedItem.ToString());
            item.Soup = txtSoup.Text.Trim();
            item.MainDish = txtMainDish.Text.Trim();
            item.SideDish = txtSideDish.Text.Trim();
            item.Dessert = txtDessert.Text.Trim();

            DialogResult = DialogResult.OK;
        }
    }
}
