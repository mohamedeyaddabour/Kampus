using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kampus
{
    public class EventsPage : CrudPage<CampusEvent>
    {
        public EventsPage() : base(DataStore.Events)
        {
        }

        // Add and edit use the designed EventForm window
        protected override Form CreateDesignedDialog(CampusEvent item)
        {
            return new EventForm(item);
        }

        protected override string Heading { get { return "Events"; } }
        protected override string Subheading { get { return "Campus events, workshops, talks and matches."; } }
        protected override string ItemName { get { return "event"; } }
        protected override string AddText { get { return "+ Add event"; } }

        protected override FieldSpec[] Fields
        {
            get
            {
                return new[]
                {
                    new FieldSpec("Title", "Title", FieldKind.Text, true),
                    new FieldSpec("Date", "Date", FieldKind.Date, true),
                    new FieldSpec("Location", "Location", FieldKind.Text, true),
                    new FieldSpec("Category", "Category", FieldKind.Choice, true, KbuData.EventCategories),
                    new FieldSpec("Description", "Description", FieldKind.Multiline, false)
                };
            }
        }

        protected override Dictionary<string, string> ToValues(CampusEvent item)
        {
            return new Dictionary<string, string>
            {
                { "Title", item.Title },
                { "Date", FieldSpec.FromDate(item.Date) },
                { "Location", item.Location },
                { "Category", item.Category },
                { "Description", item.Description }
            };
        }

        protected override CampusEvent FromValues(Dictionary<string, string> v, CampusEvent existing)
        {
            CampusEvent item = existing ?? new CampusEvent();
            item.Title = v["Title"];
            item.Date = FieldSpec.ToDate(v["Date"]);
            item.Location = v["Location"];
            item.Category = v["Category"];
            item.Description = v["Description"];
            return item;
        }

        protected override string CardTitle(CampusEvent item) { return item.Title; }

        protected override string CardMeta(CampusEvent item)
        {
            return item.Date.ToString("dd MMM yyyy") + " | " + item.Location + " | " + item.Category;
        }

        protected override string CardBody(CampusEvent item) { return item.Description; }

        protected override IEnumerable<CampusEvent> Sort(IEnumerable<CampusEvent> items)
        {
            return items.OrderBy(e => e.Date);
        }
    }
}
