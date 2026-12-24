using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kampus
{
    public class AnnouncementsPage : CrudPage<Announcement>
    {
        public AnnouncementsPage() : base(DataStore.Announcements)
        {
        }

        // Add and edit use the designed AnnouncementForm window
        protected override Form CreateDesignedDialog(Announcement item)
        {
            return new AnnouncementForm(item);
        }

        protected override string Heading { get { return "Announcements"; } }
        protected override string Subheading { get { return "Official news and notices for students."; } }
        protected override string ItemName { get { return "announcement"; } }
        protected override string AddText { get { return "+ Add announcement"; } }

        protected override FieldSpec[] Fields
        {
            get
            {
                return new[]
                {
                    new FieldSpec("Title", "Title", FieldKind.Text, true),
                    new FieldSpec("Date", "Date", FieldKind.Date, true),
                    new FieldSpec("Source", "Source (website or office)", FieldKind.Text, false),
                    new FieldSpec("Body", "Message", FieldKind.Multiline, true)
                };
            }
        }

        protected override Dictionary<string, string> ToValues(Announcement item)
        {
            return new Dictionary<string, string>
            {
                { "Title", item.Title },
                { "Date", FieldSpec.FromDate(item.Date) },
                { "Source", item.Source },
                { "Body", item.Body }
            };
        }

        protected override Announcement FromValues(Dictionary<string, string> v, Announcement existing)
        {
            Announcement item = existing ?? new Announcement();
            item.Title = v["Title"];
            item.Date = FieldSpec.ToDate(v["Date"]);
            item.Source = v["Source"];
            item.Body = v["Body"];
            return item;
        }

        protected override string CardTitle(Announcement item) { return item.Title; }

        protected override string CardMeta(Announcement item)
        {
            return item.Date.ToString("dd MMM yyyy") + (item.Source.Length > 0 ? " | " + item.Source : "");
        }

        protected override string CardBody(Announcement item) { return item.Body; }

        protected override IEnumerable<Announcement> Sort(IEnumerable<Announcement> items)
        {
            return items.OrderByDescending(a => a.Date);
        }
    }
}
