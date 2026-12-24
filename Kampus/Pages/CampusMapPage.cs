using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kampus
{
    public class CampusMapPage : CrudPage<Building>
    {
        public CampusMapPage() : base(DataStore.Buildings)
        {
        }

        // Add and edit use the designed BuildingForm window
        protected override Form CreateDesignedDialog(Building item)
        {
            return new BuildingForm(item);
        }

        protected override string Heading { get { return "Campus map"; } }
        protected override string Subheading { get { return "Buildings and places on the Karabük University campus."; } }
        protected override string ItemName { get { return "place"; } }
        protected override string AddText { get { return "+ Add place"; } }

        protected override FieldSpec[] Fields
        {
            get
            {
                return new[]
                {
                    new FieldSpec("Name", "Name", FieldKind.Text, true),
                    new FieldSpec("Category", "Category", FieldKind.Choice, true, KbuData.BuildingCategories),
                    new FieldSpec("Description", "Description", FieldKind.Multiline, false),
                    new FieldSpec("MapQuery", "Map search text", FieldKind.Text, true)
                };
            }
        }

        protected override Dictionary<string, string> ToValues(Building item)
        {
            return new Dictionary<string, string>
            {
                { "Name", item.Name },
                { "Category", item.Category },
                { "Description", item.Description },
                { "MapQuery", item.MapQuery }
            };
        }

        protected override Building FromValues(Dictionary<string, string> v, Building existing)
        {
            Building item = existing ?? new Building();
            item.Name = v["Name"];
            item.Category = v["Category"];
            item.Description = v["Description"];
            item.MapQuery = v["MapQuery"];
            return item;
        }

        protected override string CardTitle(Building item) { return item.Name; }
        protected override string CardMeta(Building item) { return item.Category; }
        protected override string CardBody(Building item) { return item.Description; }

        protected override IEnumerable<Building> Sort(IEnumerable<Building> items)
        {
            return items.OrderBy(b => b.Category).ThenBy(b => b.Name);
        }

        protected override IEnumerable<CardAction> ExtraActions(Building item)
        {
            yield return new CardAction("Open in Maps", () => Ui.OpenUrl(Ui.MapsUrl(item.MapQuery)));
        }
    }
}
