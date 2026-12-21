using System;

namespace Kampus
{
    public class CampusEvent : IEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Today;
        public string Location { get; set; } = "";
        public string Category { get; set; } = "Social";
        public string Description { get; set; } = "";
    }

    public class Announcement : IEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Today;
        public string Source { get; set; } = "";
        public string Body { get; set; } = "";
    }

    public class LostItem : IEntity
    {
        public int Id { get; set; }
        // The student who reported the item. 0 = unknown. Set by the repository.
        public int StudentId { get; set; }
        public bool IsLost { get; set; } = true;
        public string Title { get; set; } = "";
        public string Location { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Today;
        public string Contact { get; set; } = "";
        public string Description { get; set; } = "";
    }
}
