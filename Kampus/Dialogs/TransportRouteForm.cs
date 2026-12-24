using System;
using System.Windows.Forms;

namespace Kampus
{
    // The window for adding a new route or editing an existing one (Week 7: dialog with ShowDialog)
    public partial class TransportRouteForm : Form
    {
        private TransportRoute item;   // the route we are adding or editing

        // The page gives us the route: a new empty one (Add) or an existing one (Edit)
        public TransportRouteForm(TransportRoute item)
        {
            InitializeComponent();
            this.item = item;
        }

        // Fills the boxes with the values of the route
        private void TransportRouteForm_Load(object sender, EventArgs e)
        {
            if (item.Id == 0) Text = "Add route";
            else Text = "Edit route";

            txtName.Text = item.Name;
            txtOperator.Text = item.Operator;
            txtStops.Text = item.Stops;
            txtTimes.Text = item.Times;
            txtNotes.Text = item.Notes;
        }

        // Save: check the boxes, copy them into the route, close with OK
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Route name is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (txtStops.Text.Trim() == "")
            {
                MessageBox.Show("Stops is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStops.Focus();
                return;
            }

            item.Name = txtName.Text.Trim();
            item.Operator = txtOperator.Text.Trim();
            item.Stops = txtStops.Text.Trim();
            item.Times = txtTimes.Text.Trim();
            item.Notes = txtNotes.Text.Trim();

            DialogResult = DialogResult.OK;
        }
    }
}
