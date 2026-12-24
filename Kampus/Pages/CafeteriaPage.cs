using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kampus
{
    public class CafeteriaPage : CrudPage<MealDay>
    {
        public CafeteriaPage() : base(DataStore.Meals)
        {
        }

        // Add and edit use the designed MealDayForm window
        protected override Form CreateDesignedDialog(MealDay item)
        {
            return new MealDayForm(item);
        }

        protected override string Heading { get { return "Cafeteria menu"; } }
        protected override string Subheading { get { return "Weekly lunch menu from the central cafeteria."; } }
        protected override string ItemName { get { return "menu day"; } }
        protected override string AddText { get { return "+ Add menu"; } }

        protected override Panel InfoPanel()
        {
            return Ui.Banner("A 2025 public price list gives 30 TL for a university meal at Karabük. " +
                "Check the current price and the menu at the cafeteria.");
        }

        protected override FieldSpec[] Fields
        {
            get
            {
                return new[]
                {
                    new FieldSpec("Day", "Day", FieldKind.Choice, true, FieldSpec.Weekdays),
                    new FieldSpec("Soup", "Soup", FieldKind.Text, false),
                    new FieldSpec("MainDish", "Main dish", FieldKind.Text, false),
                    new FieldSpec("SideDish", "Side dish", FieldKind.Text, false),
                    new FieldSpec("Dessert", "Dessert", FieldKind.Text, false)
                };
            }
        }

        protected override Dictionary<string, string> ToValues(MealDay item)
        {
            return new Dictionary<string, string>
            {
                { "Day", item.Day.ToString() },
                { "Soup", item.Soup },
                { "MainDish", item.MainDish },
                { "SideDish", item.SideDish },
                { "Dessert", item.Dessert }
            };
        }

        protected override MealDay FromValues(Dictionary<string, string> v, MealDay existing)
        {
            MealDay item = existing ?? new MealDay();
            item.Day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), v["Day"]);
            item.Soup = v["Soup"];
            item.MainDish = v["MainDish"];
            item.SideDish = v["SideDish"];
            item.Dessert = v["Dessert"];
            return item;
        }

        protected override string CardTitle(MealDay item) { return item.Day.ToString(); }
        protected override string CardMeta(MealDay item) { return "Lunch"; }

        protected override string CardBody(MealDay item)
        {
            string text = string.Join("  |  ", new[] { item.Soup, item.MainDish, item.SideDish, item.Dessert }
                .Where(part => !string.IsNullOrWhiteSpace(part)));
            return text.Length > 0 ? text : "Not entered yet.";
        }

        protected override IEnumerable<MealDay> Sort(IEnumerable<MealDay> items)
        {
            return items.OrderBy(m => ((int)m.Day + 6) % 7);
        }
    }
}
