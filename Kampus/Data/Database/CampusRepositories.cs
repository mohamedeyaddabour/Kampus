#nullable disable
using System;
using Microsoft.Data.Sqlite;

namespace Kampus
{
    // Shared campus information: every signed-in student reads it, only administrators add, change or
    // delete it (AdminOnlyWrites). Lost & found is the exception: students manage their own reports.

    public class EventRepository : SqliteRepository<CampusEvent>
    {
        protected override string Table { get { return "Events"; } }
        protected override bool AdminOnlyWrites { get { return true; } }
        protected override string AdminOnlyMessage { get { return "Only administrators can add, change or delete events."; } }
        protected override string[] Columns { get { return new[] { "Title", "EventDate", "Location", "Category", "Description" }; } }

        protected override void Validate(CampusEvent item)
        {
            Check.Required(item.Title, "The title");
            Check.Required(item.Category, "The category");
        }

        protected override void Bind(SqliteCommand c, CampusEvent x)
        {
            Sql.Param(c, "@Title", x.Title.Trim());
            Sql.Param(c, "@EventDate", Sql.ToDb(x.Date.Date));
            Sql.Param(c, "@Location", x.Location ?? "");
            Sql.Param(c, "@Category", x.Category);
            Sql.Param(c, "@Description", x.Description ?? "");
        }

        protected override CampusEvent Map(SqliteDataReader r)
        {
            return new CampusEvent
            {
                Id = Sql.Int(r, "Id"),
                Title = Sql.Str(r, "Title"),
                Date = Sql.Date(r, "EventDate"),
                Location = Sql.Str(r, "Location"),
                Category = Sql.Str(r, "Category"),
                Description = Sql.Str(r, "Description")
            };
        }
    }

    public class AnnouncementRepository : SqliteRepository<Announcement>
    {
        protected override string Table { get { return "Announcements"; } }
        protected override bool AdminOnlyWrites { get { return true; } }
        protected override string AdminOnlyMessage { get { return "Only administrators can add, change or delete announcements."; } }
        protected override string[] Columns { get { return new[] { "Title", "PublishedDate", "Source", "Body" }; } }
        protected override bool HasSampleFlag { get { return true; } }

        protected override void Validate(Announcement item)
        {
            Check.Required(item.Title, "The title");
        }

        protected override void Bind(SqliteCommand c, Announcement x)
        {
            Sql.Param(c, "@Title", x.Title.Trim());
            Sql.Param(c, "@PublishedDate", Sql.ToDb(x.Date.Date));
            Sql.Param(c, "@Source", x.Source ?? "");
            Sql.Param(c, "@Body", x.Body ?? "");
        }

        protected override Announcement Map(SqliteDataReader r)
        {
            return new Announcement
            {
                Id = Sql.Int(r, "Id"),
                Title = Sql.Str(r, "Title"),
                Date = Sql.Date(r, "PublishedDate"),
                Source = Sql.Str(r, "Source"),
                Body = Sql.Str(r, "Body")
            };
        }
    }

    // Everyone reads lost & found reports; only the student who made a report can change or delete it
    public class LostItemRepository : SqliteRepository<LostItem>
    {
        protected override string Table { get { return "LostItems"; } }
        protected override string[] Columns { get { return new[] { "IsLost", "Title", "Location", "ItemDate", "Contact", "Description" }; } }
        protected override OwnerMode Ownership { get { return OwnerMode.Protected; } }
        protected override bool AdminMayDeleteAny { get { return true; } }
        protected override string NotOwnerMessage { get { return "You can only edit or delete your own reports."; } }
        protected override void SetOwner(LostItem item, int studentId) { item.StudentId = studentId; }

        protected override void Validate(LostItem item)
        {
            Check.Required(item.Title, "The item");
        }

        protected override void Bind(SqliteCommand c, LostItem x)
        {
            Sql.Param(c, "@IsLost", Sql.Flag(x.IsLost));
            Sql.Param(c, "@Title", x.Title.Trim());
            Sql.Param(c, "@Location", x.Location ?? "");
            Sql.Param(c, "@ItemDate", Sql.ToDb(x.Date.Date));
            Sql.Param(c, "@Contact", x.Contact ?? "");
            Sql.Param(c, "@Description", x.Description ?? "");
        }

        protected override LostItem Map(SqliteDataReader r)
        {
            return new LostItem
            {
                Id = Sql.Int(r, "Id"),
                StudentId = Sql.Int(r, "StudentId"),
                IsLost = Sql.Bool(r, "IsLost"),
                Title = Sql.Str(r, "Title"),
                Location = Sql.Str(r, "Location"),
                Date = Sql.Date(r, "ItemDate"),
                Contact = Sql.Str(r, "Contact"),
                Description = Sql.Str(r, "Description")
            };
        }
    }

    public class ProblemRepository : SqliteRepository<Problem>
    {
        protected override string Table { get { return "Problems"; } }
        protected override bool AdminOnlyWrites { get { return true; } }
        protected override string AdminOnlyMessage { get { return "Only administrators can add, change or delete problems and solutions."; } }
        protected override string[] Columns { get { return new[] { "Title", "Solution", "Category" }; } }
        protected override bool HasSampleFlag { get { return true; } }

        protected override void Validate(Problem item)
        {
            Check.Required(item.Title, "The problem");
            Check.Required(item.Solution, "The solution");
        }

        protected override void Bind(SqliteCommand c, Problem x)
        {
            Sql.Param(c, "@Title", x.Title.Trim());
            Sql.Param(c, "@Solution", x.Solution);
            Sql.Param(c, "@Category", x.Category ?? "General");
        }

        protected override Problem Map(SqliteDataReader r)
        {
            return new Problem
            {
                Id = Sql.Int(r, "Id"),
                Title = Sql.Str(r, "Title"),
                Solution = Sql.Str(r, "Solution"),
                Category = Sql.Str(r, "Category")
            };
        }
    }

    // One menu per weekday
    public class MealRepository : SqliteRepository<MealDay>
    {
        protected override string Table { get { return "Meals"; } }
        protected override bool AdminOnlyWrites { get { return true; } }
        protected override string AdminOnlyMessage { get { return "Only administrators can add, change or delete cafeteria menus."; } }
        protected override string[] Columns { get { return new[] { "DayOfWeek", "Soup", "MainDish", "SideDish", "Dessert" }; } }
        protected override bool HasSampleFlag { get { return true; } }
        protected override string DuplicateMessage { get { return "There is already a menu for this day. Edit that menu instead."; } }

        protected override void Validate(MealDay item)
        {
            if (!Enum.IsDefined(typeof(DayOfWeek), item.Day)) throw new DataAccessException("The day is not valid.");
        }

        protected override void Bind(SqliteCommand c, MealDay x)
        {
            Sql.Param(c, "@DayOfWeek", (int)x.Day);
            Sql.Param(c, "@Soup", x.Soup ?? "");
            Sql.Param(c, "@MainDish", x.MainDish ?? "");
            Sql.Param(c, "@SideDish", x.SideDish ?? "");
            Sql.Param(c, "@Dessert", x.Dessert ?? "");
        }

        protected override MealDay Map(SqliteDataReader r)
        {
            return new MealDay
            {
                Id = Sql.Int(r, "Id"),
                Day = Sql.Enum<DayOfWeek>(r, "DayOfWeek"),
                Soup = Sql.Str(r, "Soup"),
                MainDish = Sql.Str(r, "MainDish"),
                SideDish = Sql.Str(r, "SideDish"),
                Dessert = Sql.Str(r, "Dessert")
            };
        }
    }

    public class BuildingRepository : SqliteRepository<Building>
    {
        protected override string Table { get { return "Buildings"; } }
        protected override bool AdminOnlyWrites { get { return true; } }
        protected override string AdminOnlyMessage { get { return "Only administrators can add, change or delete campus buildings."; } }
        protected override string[] Columns { get { return new[] { "Name", "Category", "Description", "MapQuery" }; } }
        protected override bool HasSampleFlag { get { return true; } }

        protected override void Validate(Building item)
        {
            Check.Required(item.Name, "The name");
        }

        protected override void Bind(SqliteCommand c, Building x)
        {
            Sql.Param(c, "@Name", x.Name.Trim());
            Sql.Param(c, "@Category", x.Category ?? "Academic");
            Sql.Param(c, "@Description", x.Description ?? "");
            Sql.Param(c, "@MapQuery", x.MapQuery ?? "");
        }

        protected override Building Map(SqliteDataReader r)
        {
            return new Building
            {
                Id = Sql.Int(r, "Id"),
                Name = Sql.Str(r, "Name"),
                Category = Sql.Str(r, "Category"),
                Description = Sql.Str(r, "Description"),
                MapQuery = Sql.Str(r, "MapQuery")
            };
        }
    }

    public class RouteRepository : SqliteRepository<TransportRoute>
    {
        protected override string Table { get { return "TransportRoutes"; } }
        protected override bool AdminOnlyWrites { get { return true; } }
        protected override string AdminOnlyMessage { get { return "Only administrators can add, change or delete transport routes."; } }
        protected override string[] Columns { get { return new[] { "Name", "OperatorName", "Stops", "Times", "Notes" }; } }
        protected override bool HasSampleFlag { get { return true; } }

        protected override void Validate(TransportRoute item)
        {
            Check.Required(item.Name, "The route name");
        }

        protected override void Bind(SqliteCommand c, TransportRoute x)
        {
            Sql.Param(c, "@Name", x.Name.Trim());
            Sql.Param(c, "@OperatorName", x.Operator ?? "");
            Sql.Param(c, "@Stops", x.Stops ?? "");
            Sql.Param(c, "@Times", x.Times ?? "");
            Sql.Param(c, "@Notes", x.Notes ?? "");
        }

        protected override TransportRoute Map(SqliteDataReader r)
        {
            return new TransportRoute
            {
                Id = Sql.Int(r, "Id"),
                Name = Sql.Str(r, "Name"),
                Operator = Sql.Str(r, "OperatorName"),
                Stops = Sql.Str(r, "Stops"),
                Times = Sql.Str(r, "Times"),
                Notes = Sql.Str(r, "Notes")
            };
        }
    }
}
