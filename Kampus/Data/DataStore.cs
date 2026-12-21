namespace Kampus
{
    // Where the pages get their data from. Each repository reads and writes the SQLite database
    // (see Data/Database). The database file is created on first use by Database.Initialize().
    public static class DataStore
    {
        public static readonly IRepository<Post> Posts = new PostRepository();
        public static readonly IRepository<Problem> Problems = new ProblemRepository();
        public static readonly IRepository<CampusEvent> Events = new EventRepository();
        public static readonly IRepository<Announcement> Announcements = new AnnouncementRepository();
        public static readonly IRepository<LostItem> LostItems = new LostItemRepository();
        public static readonly IRepository<CourseClass> Classes = new ClassRepository();
        public static readonly IRepository<Building> Buildings = new BuildingRepository();
        public static readonly IRepository<MealDay> Meals = new MealRepository();
        public static readonly IRepository<LibraryBooking> Bookings = new BookingRepository();
        public static readonly IRepository<TransportRoute> Routes = new RouteRepository();
    }
}
