#nullable disable
using System;
using Microsoft.Data.Sqlite;

namespace Kampus
{
    // The signed-in student's own class schedule. Other students' classes are never returned or changed.
    public class ClassRepository : SqliteRepository<CourseClass>
    {
        protected override string Table { get { return "Classes"; } }
        protected override string[] Columns { get { return new[] { "Code", "Name", "Day", "StartTime", "EndTime", "Room", "Instructor" }; } }
        protected override OwnerMode Ownership { get { return OwnerMode.Private; } }
        protected override void SetOwner(CourseClass item, int studentId) { item.StudentId = studentId; }

        protected override void Validate(CourseClass item)
        {
            Check.Required(item.Code, "The course code");
            Check.Required(item.Name, "The course name");
            Check.TimeOrder(item.Start, item.End);
            if (!Enum.IsDefined(typeof(DayOfWeek), item.Day)) throw new DataAccessException("The day is not valid.");
        }

        protected override void Bind(SqliteCommand c, CourseClass x)
        {
            Sql.Param(c, "@Code", x.Code.Trim());
            Sql.Param(c, "@Name", x.Name.Trim());
            Sql.Param(c, "@Day", (int)x.Day);
            Sql.Param(c, "@StartTime", Sql.ToDb(x.Start));
            Sql.Param(c, "@EndTime", Sql.ToDb(x.End));
            Sql.Param(c, "@Room", x.Room ?? "");
            Sql.Param(c, "@Instructor", x.Instructor ?? "");
        }

        protected override CourseClass Map(SqliteDataReader r)
        {
            return new CourseClass
            {
                Id = Sql.Int(r, "Id"),
                StudentId = Sql.Int(r, "StudentId"),
                Code = Sql.Str(r, "Code"),
                Name = Sql.Str(r, "Name"),
                Day = Sql.Enum<DayOfWeek>(r, "Day"),
                Start = Sql.Time(r, "StartTime"),
                End = Sql.Time(r, "EndTime"),
                Room = Sql.Str(r, "Room"),
                Instructor = Sql.Str(r, "Instructor")
            };
        }
    }

    // The signed-in student's own library bookings
    public class BookingRepository : SqliteRepository<LibraryBooking>
    {
        protected override string Table { get { return "LibraryBookings"; } }
        protected override string[] Columns { get { return new[] { "Room", "BookingDate", "StartTime", "EndTime", "BookedBy", "Purpose" }; } }
        protected override OwnerMode Ownership { get { return OwnerMode.Private; } }
        protected override void SetOwner(LibraryBooking item, int studentId) { item.StudentId = studentId; }

        protected override void Validate(LibraryBooking item)
        {
            Check.Required(item.Room, "The room");
            Check.Required(item.BookedBy, "\"Booked by\"");
            Check.TimeOrder(item.Start, item.End);
        }

        protected override void Bind(SqliteCommand c, LibraryBooking x)
        {
            Sql.Param(c, "@Room", x.Room.Trim());
            Sql.Param(c, "@BookingDate", Sql.ToDb(x.Date.Date));
            Sql.Param(c, "@StartTime", Sql.ToDb(x.Start));
            Sql.Param(c, "@EndTime", Sql.ToDb(x.End));
            Sql.Param(c, "@BookedBy", x.BookedBy.Trim());
            Sql.Param(c, "@Purpose", x.Purpose ?? "");
        }

        protected override LibraryBooking Map(SqliteDataReader r)
        {
            return new LibraryBooking
            {
                Id = Sql.Int(r, "Id"),
                StudentId = Sql.Int(r, "StudentId"),
                Room = Sql.Str(r, "Room"),
                Date = Sql.Date(r, "BookingDate"),
                Start = Sql.Time(r, "StartTime"),
                End = Sql.Time(r, "EndTime"),
                BookedBy = Sql.Str(r, "BookedBy"),
                Purpose = Sql.Str(r, "Purpose")
            };
        }
    }
}
