using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kampus
{
    public class LibraryPage : CrudPage<LibraryBooking>
    {
        public LibraryPage() : base(DataStore.Bookings)
        {
        }

        // Add and edit use the designed LibraryBookingForm window
        protected override Form CreateDesignedDialog(LibraryBooking item)
        {
            return new LibraryBookingForm(item);
        }

        protected override string Heading { get { return "Library & study rooms"; } }
        protected override string Subheading { get { return "Book a study room and keep track of your bookings."; } }
        protected override string ItemName { get { return "booking"; } }
        protected override string AddText { get { return "+ Book a room"; } }

        protected override Panel InfoPanel()
        {
            return Ui.Banner("Library working hours are published on kutuphane.karabuk.edu.tr. " +
                "Your bookings are saved in your account and only you can see them.");
        }

        protected override FieldSpec[] Fields
        {
            get
            {
                return new[]
                {
                    new FieldSpec("Room", "Room", FieldKind.Text, true),
                    new FieldSpec("Date", "Date", FieldKind.Date, true),
                    new FieldSpec("Start", "Start time", FieldKind.Time, true, null, "10:00"),
                    new FieldSpec("End", "End time", FieldKind.Time, true, null, "12:00"),
                    new FieldSpec("BookedBy", "Booked by", FieldKind.Text, true, null, AppSettings.DisplayName),
                    new FieldSpec("Purpose", "Purpose", FieldKind.Text, false)
                };
            }
        }

        protected override Dictionary<string, string> ToValues(LibraryBooking item)
        {
            return new Dictionary<string, string>
            {
                { "Room", item.Room },
                { "Date", FieldSpec.FromDate(item.Date) },
                { "Start", FieldSpec.FromTime(item.Start) },
                { "End", FieldSpec.FromTime(item.End) },
                { "BookedBy", item.BookedBy },
                { "Purpose", item.Purpose }
            };
        }

        protected override LibraryBooking FromValues(Dictionary<string, string> v, LibraryBooking existing)
        {
            LibraryBooking item = existing ?? new LibraryBooking();
            item.Room = v["Room"];
            item.Date = FieldSpec.ToDate(v["Date"]);
            item.Start = FieldSpec.ToTime(v["Start"]);
            item.End = FieldSpec.ToTime(v["End"]);
            item.BookedBy = v["BookedBy"];
            item.Purpose = v["Purpose"];
            return item;
        }

        protected override string CardTitle(LibraryBooking item) { return item.Room; }

        protected override string CardMeta(LibraryBooking item)
        {
            return item.Date.ToString("dd MMM yyyy") + " | " + FieldSpec.FromTime(item.Start) + " - " + FieldSpec.FromTime(item.End);
        }

        protected override string CardBody(LibraryBooking item)
        {
            return "Booked by " + item.BookedBy + (item.Purpose.Length > 0 ? " - " + item.Purpose : "");
        }

        protected override IEnumerable<LibraryBooking> Sort(IEnumerable<LibraryBooking> items)
        {
            return items.OrderBy(b => b.Date).ThenBy(b => b.Start);
        }
    }
}
