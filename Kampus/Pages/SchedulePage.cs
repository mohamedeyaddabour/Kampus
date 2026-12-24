using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kampus
{
    public class SchedulePage : CrudPage<CourseClass>
    {
        public SchedulePage() : base(DataStore.Classes)
        {
        }

        // Add and edit use the designed CourseClassForm window
        protected override Form CreateDesignedDialog(CourseClass item)
        {
            return new CourseClassForm(item);
        }

        protected override string Heading { get { return "Class schedule"; } }
        protected override string Subheading { get { return "Your weekly timetable."; } }
        protected override string ItemName { get { return "class"; } }
        protected override string AddText { get { return "+ Add class"; } }

        protected override FieldSpec[] Fields
        {
            get
            {
                return new[]
                {
                    new FieldSpec("Code", "Course code", FieldKind.Text, true),
                    new FieldSpec("Name", "Course name", FieldKind.Text, true),
                    new FieldSpec("Day", "Day", FieldKind.Choice, true, FieldSpec.Weekdays),
                    new FieldSpec("Start", "Start time", FieldKind.Time, true, null, "09:00"),
                    new FieldSpec("End", "End time", FieldKind.Time, true, null, "10:00"),
                    new FieldSpec("Room", "Room", FieldKind.Text, false),
                    new FieldSpec("Instructor", "Instructor", FieldKind.Text, false)
                };
            }
        }

        protected override Dictionary<string, string> ToValues(CourseClass item)
        {
            return new Dictionary<string, string>
            {
                { "Code", item.Code },
                { "Name", item.Name },
                { "Day", item.Day.ToString() },
                { "Start", FieldSpec.FromTime(item.Start) },
                { "End", FieldSpec.FromTime(item.End) },
                { "Room", item.Room },
                { "Instructor", item.Instructor }
            };
        }

        protected override CourseClass FromValues(Dictionary<string, string> v, CourseClass existing)
        {
            CourseClass item = existing ?? new CourseClass();
            item.Code = v["Code"];
            item.Name = v["Name"];
            item.Day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), v["Day"]);
            item.Start = FieldSpec.ToTime(v["Start"]);
            item.End = FieldSpec.ToTime(v["End"]);
            item.Room = v["Room"];
            item.Instructor = v["Instructor"];
            return item;
        }

        protected override string CardTitle(CourseClass item) { return item.Code + " " + item.Name; }

        protected override string CardMeta(CourseClass item)
        {
            return item.Day + " " + FieldSpec.FromTime(item.Start) + " - " + FieldSpec.FromTime(item.End);
        }

        protected override string CardBody(CourseClass item)
        {
            return "Room: " + item.Room + "   Instructor: " + item.Instructor;
        }

        protected override IEnumerable<CourseClass> Sort(IEnumerable<CourseClass> items)
        {
            return items.OrderBy(c => ((int)c.Day + 6) % 7).ThenBy(c => c.Start);
        }
    }
}
