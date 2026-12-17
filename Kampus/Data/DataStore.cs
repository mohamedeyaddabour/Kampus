namespace Kampus
{
    // Where the pages get their data from.
    // The database team: replace each InMemoryRepository with a repository that talks to the database.
    public static class DataStore
    {
        public static readonly IRepository<Post> Posts = new InMemoryRepository<Post>(KbuData.SamplePosts());
        public static readonly IRepository<Problem> Problems = new InMemoryRepository<Problem>(KbuData.Problems());
        public static readonly IRepository<CampusEvent> Events = new InMemoryRepository<CampusEvent>(null);
        public static readonly IRepository<Announcement> Announcements = new InMemoryRepository<Announcement>(KbuData.Announcements());
        public static readonly IRepository<LostItem> LostItems = new InMemoryRepository<LostItem>(null);
        public static readonly IRepository<CourseClass> Classes = new InMemoryRepository<CourseClass>(null);
        public static readonly IRepository<Building> Buildings = new InMemoryRepository<Building>(KbuData.Buildings());
        public static readonly IRepository<MealDay> Meals = new InMemoryRepository<MealDay>(KbuData.Meals());
        public static readonly IRepository<LibraryBooking> Bookings = new InMemoryRepository<LibraryBooking>(null);
        public static readonly IRepository<TransportRoute> Routes = new InMemoryRepository<TransportRoute>(KbuData.Routes());
    }
}
