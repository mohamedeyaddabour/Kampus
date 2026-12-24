using System;
using System.Windows.Forms;

namespace Kampus
{
    // The window for adding a new booking or editing an existing one (Week 7: dialog with ShowDialog)
    public partial class LibraryBookingForm : Form
    {
        private LibraryBooking item;   // the booking we are adding or editing

        // The page gives us the booking: a new empty one (Add) or an existing one (Edit)
        public LibraryBookingForm(LibraryBooking item)
        {
            InitializeComponent();
            this.item = item;
        }

        // Fills the boxes with the values of the booking
        private void LibraryBookingForm_Load(object sender, EventArgs e)
        {
            if (item.Id == 0) Text = "Add booking";
            else Text = "Edit booking";

            txtRoom.Text = item.Room;
            dtpDate.Value = item.Date;
            dtpStart.Value = DateTime.Today + item.Start;
            dtpEnd.Value = DateTime.Today + item.End;
            if (item.BookedBy == "") txtBookedBy.Text = AppSettings.DisplayName;
            else txtBookedBy.Text = item.BookedBy;
            txtPurpose.Text = item.Purpose;
        }

        // Save: check the boxes, copy them into the booking, close with OK
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtRoom.Text.Trim() == "")
            {
                MessageBox.Show("Room is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRoom.Focus();
                return;
            }

            if (txtBookedBy.Text.Trim() == "")
            {
                MessageBox.Show("Booked by is required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBookedBy.Focus();
                return;
            }

            item.Room = txtRoom.Text.Trim();
            item.Date = dtpDate.Value.Date;
            item.Start = new TimeSpan(dtpStart.Value.Hour, dtpStart.Value.Minute, 0);
            item.End = new TimeSpan(dtpEnd.Value.Hour, dtpEnd.Value.Minute, 0);
            item.BookedBy = txtBookedBy.Text.Trim();
            item.Purpose = txtPurpose.Text.Trim();

            DialogResult = DialogResult.OK;
        }
    }
}
