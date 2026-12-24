using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kampus
{
    public class TransportPage : CrudPage<TransportRoute>
    {
        public TransportPage() : base(DataStore.Routes)
        {
        }

        // Add and edit use the designed TransportRouteForm window
        protected override Form CreateDesignedDialog(TransportRoute item)
        {
            return new TransportRouteForm(item);
        }

        protected override string Heading { get { return "Transport"; } }
        protected override string Subheading { get { return "Buses and minibuses that serve the campus."; } }
        protected override string ItemName { get { return "route"; } }
        protected override string AddText { get { return "+ Add route"; } }

        protected override Panel InfoPanel()
        {
            return Ui.Banner("Timetables change. Confirm the times with the operator before you travel.");
        }

        protected override FieldSpec[] Fields
        {
            get
            {
                return new[]
                {
                    new FieldSpec("Name", "Route name", FieldKind.Text, true),
                    new FieldSpec("Operator", "Operator", FieldKind.Text, false),
                    new FieldSpec("Stops", "Stops", FieldKind.Multiline, true),
                    new FieldSpec("Times", "Departure times", FieldKind.Multiline, false),
                    new FieldSpec("Notes", "Notes", FieldKind.Multiline, false)
                };
            }
        }

        protected override Dictionary<string, string> ToValues(TransportRoute item)
        {
            return new Dictionary<string, string>
            {
                { "Name", item.Name },
                { "Operator", item.Operator },
                { "Stops", item.Stops },
                { "Times", item.Times },
                { "Notes", item.Notes }
            };
        }

        protected override TransportRoute FromValues(Dictionary<string, string> v, TransportRoute existing)
        {
            TransportRoute item = existing ?? new TransportRoute();
            item.Name = v["Name"];
            item.Operator = v["Operator"];
            item.Stops = v["Stops"];
            item.Times = v["Times"];
            item.Notes = v["Notes"];
            return item;
        }

        protected override string CardTitle(TransportRoute item) { return item.Name; }
        protected override string CardMeta(TransportRoute item) { return item.Operator; }
        protected override string CardBody(TransportRoute item) { return "Stops: " + item.Stops; }

        protected override IEnumerable<TransportRoute> Sort(IEnumerable<TransportRoute> items)
        {
            return items.OrderBy(r => r.Name);
        }
    }
}
