using System;

namespace Kampus
{
    public class CourseClass : IEntity
    {
        public int Id { get; set; }
        // Owner of this class. Set by the repository from the signed-in student.
        public int StudentId { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public DayOfWeek Day { get; set; } = DayOfWeek.Monday;
        public TimeSpan Start { get; set; } = new TimeSpan(9, 0, 0);
        public TimeSpan End { get; set; } = new TimeSpan(10, 0, 0);
        public string Room { get; set; } = "";
        public string Instructor { get; set; } = "";
    }

    public class Building : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "Academic";
        public string Description { get; set; } = "";
        public string MapQuery { get; set; } = "";
    }

    public class MealDay : IEntity
    {
        public int Id { get; set; }
        public DayOfWeek Day { get; set; } = DayOfWeek.Monday;
        public string Soup { get; set; } = "";
        public string MainDish { get; set; } = "";
        public string SideDish { get; set; } = "";
        public string Dessert { get; set; } = "";
    }

    public class LibraryBooking : IEntity
    {
        public int Id { get; set; }
        // Owner of this booking. Set by the repository from the signed-in student.
        public int StudentId { get; set; }
        public string Room { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Today;
        public TimeSpan Start { get; set; } = new TimeSpan(10, 0, 0);
        public TimeSpan End { get; set; } = new TimeSpan(12, 0, 0);
        public string BookedBy { get; set; } = "";
        public string Purpose { get; set; } = "";
    }

    public class TransportRoute : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Operator { get; set; } = "";
        public string Stops { get; set; } = "";
        public string Times { get; set; } = "";
        public string Notes { get; set; } = "";
    }
}
