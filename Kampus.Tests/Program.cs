using Kampus;
using Microsoft.Data.Sqlite;

namespace KampusTests
{
    // Runs the database tests against a temporary database file and prints PASS / FAIL for each check.
    // Exit code 0 = everything passed.
    internal static class Program
    {
        private static int passed;
        private static int failed;
        private static string dbPath;

        private static void Check(bool condition, string name)
        {
            if (condition) { passed++; Console.WriteLine("  PASS  " + name); }
            else { failed++; Console.WriteLine("  FAIL  " + name); }
        }

        private static bool Throws<TEx>(Action action) where TEx : Exception
        {
            try { action(); return false; }
            catch (TEx) { return true; }
        }

        private static long Scalar(string sql, params object[] args)
        {
            using (SqliteConnection c = Database.Open())
            using (SqliteCommand cmd = Sql.Command(c, null, sql))
            {
                for (int i = 0; i < args.Length; i++) Sql.Param(cmd, "@p" + i, args[i]);
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        private static string Text(string sql, params object[] args)
        {
            using (SqliteConnection c = Database.Open())
            using (SqliteCommand cmd = Sql.Command(c, null, sql))
            {
                for (int i = 0; i < args.Length; i++) Sql.Param(cmd, "@p" + i, args[i]);
                return Convert.ToString(cmd.ExecuteScalar());
            }
        }

        private static void Exec(string sql, params object[] args)
        {
            using (SqliteConnection c = Database.Open())
            using (SqliteCommand cmd = Sql.Command(c, null, sql))
            {
                for (int i = 0; i < args.Length; i++) Sql.Param(cmd, "@p" + i, args[i]);
                cmd.ExecuteNonQuery();
            }
        }

        // Simulates closing and reopening the application: forget the session, open the same file again
        private static void Restart()
        {
            Session.End();
            AppSettings.Reset();
            Database.Initialize(dbPath);
        }

        // True when a signed-in student is refused every change to a shared table and nothing changed
        private static bool WritesDenied<TT>(IRepository<TT> repo, TT newItem, TT existing) where TT : class, IEntity
        {
            int before = repo.GetAll().Count;
            bool add = Throws<PermissionException>(() => repo.Add(newItem));
            bool update = Throws<PermissionException>(() => repo.Update(existing));
            bool delete = Throws<PermissionException>(() => repo.Delete(existing.Id));
            return add && update && delete && repo.GetAll().Count == before && repo.GetById(existing.Id) != null;
        }

        private static string Hash(int studentId)
        {
            return Text("SELECT PasswordHash FROM Students WHERE Id=@p0", studentId);
        }

        private static int Register(string name, string no, string email, string pw = "password123")
        {
            AuthResult r = AuthService.Register(name, no, email, "Bilgisayar ve Bilişim Bilimleri Fakültesi", "2nd year", pw);
            return r.Success ? r.Student.Id : 0;
        }

        private static int Main()
        {
            dbPath = Path.Combine(Path.GetTempPath(), "kampus-test-" + Guid.NewGuid().ToString("N") + ".db");

            // 1-2. Created automatically, all tables there
            Console.WriteLine("Database creation");
            Check(!File.Exists(dbPath), "file does not exist before the first launch");
            Database.Initialize(dbPath);
            Check(File.Exists(dbPath), "database file is created automatically");
            string[] tables = { "Meta", "Students", "StudentSettings", "Posts", "Replies", "Classes", "LibraryBookings",
                "Events", "Announcements", "LostItems", "Problems", "Meals", "Buildings", "TransportRoutes" };
            foreach (string t in tables)
                Check(Scalar("SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name=@p0", t) == 1, "table " + t + " exists");
            Check(Scalar("PRAGMA user_version;") == Schema.CurrentVersion, "schema version is recorded");
            Check(Scalar("PRAGMA foreign_keys;") == 1, "foreign keys are enforced on connections");

            // 3-4. Registration
            Console.WriteLine("Registration");
            int ayse = Register("Ayşe Yılmaz", "2021001", "ayse@karabuk.edu.tr");
            Check(ayse > 0, "a student can register");
            Check(Scalar("SELECT COUNT(*) FROM StudentSettings WHERE StudentId=@p0", ayse) == 1, "default settings row is created with the account");
            Check(!AuthService.Register("X", "2021001", "other@karabuk.edu.tr", "Other", "1st year", "password123").Success, "duplicate student number is rejected");
            Check(!AuthService.Register("X", "9999", "AYSE@karabuk.edu.tr", "Other", "1st year", "password123").Success, "duplicate email is rejected (any letter case)");
            Check(!AuthService.Register("X", "8888", "not-an-email", "Other", "1st year", "password123").Success, "invalid email is rejected");
            Check(!AuthService.Register("X", "8888", "x@karabuk.edu.tr", "Other", "1st year", "short").Success, "short password is rejected");
            Check(!AuthService.Register("", "8888", "x@karabuk.edu.tr", "Other", "1st year", "password123").Success, "missing field is rejected");
            Check(Scalar("SELECT COUNT(*) FROM Students") == 1, "rejected registrations leave no rows behind");
            int mehmet = Register("Mehmet Demir", "2021002", "mehmet@karabuk.edu.tr");
            Check(mehmet > 0 && mehmet != ayse, "a second student can register");

            // 5-7. Login and password storage
            Console.WriteLine("Login and passwords");
            Check(!Session.IsSignedIn, "nobody is signed in before login");
            Check(!AuthService.Login("ayse@karabuk.edu.tr", "wrong-password").Success, "wrong password is rejected");
            Check(!AuthService.Login("nobody@karabuk.edu.tr", "password123").Success, "unknown email is rejected");
            Check(!Session.IsSignedIn, "failed logins do not sign anyone in");
            AuthResult login = AuthService.Login("Ayse@Karabuk.edu.tr", "password123");
            Check(login.Success && login.Student.Id == ayse && Session.CurrentStudentId == ayse, "registered student can log in (email not case sensitive)");
            Check(login.Student.FullName == "Ayşe Yılmaz" && login.Student.StudentNumber == "2021001", "login loads the student's information");
            string hash = Text("SELECT PasswordHash FROM Students WHERE Id=@p0", ayse);
            Check(!hash.Contains("password123") && hash.StartsWith("PBKDF2-SHA256$"), "password is stored as a PBKDF2 hash, not plain text");
            Check(hash != Text("SELECT PasswordHash FROM Students WHERE Id=@p0", mehmet), "same password gives different hashes (random salt)");

            // Administrator account
            Console.WriteLine("Administrator account");
            Check(!AuthService.AdminExists(), "a new database has no administrator");
            Check(!AuthService.CreateInitialAdmin("Site Admin", "admin@karabuk.edu.tr", "short").Success, "administrator setup refuses a weak password");
            Check(!AuthService.CreateInitialAdmin("Site Admin", "bad-email", "adminpass123").Success, "administrator setup refuses an invalid email");
            Check(!AuthService.CreateInitialAdmin("Site Admin", "ayse@karabuk.edu.tr", "adminpass123").Success, "administrator setup refuses an email that already has an account");
            Check(!AuthService.CreateInitialAdmin("", "admin@karabuk.edu.tr", "adminpass123").Success, "administrator setup refuses a missing name");
            AuthResult setup = AuthService.CreateInitialAdmin("Site Admin", "admin@karabuk.edu.tr", "adminpass123");
            int admin = setup.Success ? setup.Student.Id : 0;
            Check(admin > 0 && setup.Student.IsAdmin && AuthService.AdminExists(), "the first administrator can be created");
            Check(Scalar("SELECT IsAdmin FROM Students WHERE Id=@p0", admin) == 1 && Scalar("SELECT COUNT(*) FROM Students WHERE IsAdmin=1") == 1, "the role is stored in the database and only on that account");
            Check(Scalar("SELECT COUNT(*) FROM StudentSettings WHERE StudentId=@p0", admin) == 1, "the administrator also gets a settings row");
            Check(Text("SELECT StudentNumber FROM Students WHERE Id=@p0", admin) == "ADMIN-001", "the administrator gets a generated, unique number");
            Check(Hash(admin).StartsWith("PBKDF2-SHA256$") && !Hash(admin).Contains("adminpass123"), "the administrator password is stored as a PBKDF2 hash");
            Check(!AuthService.CreateInitialAdmin("Second Admin", "second@karabuk.edu.tr", "adminpass123").Success && Scalar("SELECT COUNT(*) FROM Students WHERE IsAdmin=1") == 1, "setup cannot create a second administrator");
            Check(!AuthService.Login("admin@karabuk.edu.tr", "wrong-password").Success, "the administrator cannot log in with a wrong password");
            AuthResult adminLogin = AuthService.Login("admin@karabuk.edu.tr", "adminpass123");
            Check(adminLogin.Success && adminLogin.Student.IsAdmin && Session.IsAdmin && Session.CurrentStudentId == admin, "the administrator logs in and the session knows the role");
            AppSettings.Load();
            Check(AppSettings.IsAdmin && AppSettings.Department == AuthService.AdminDepartment, "AppSettings identifies the administrator");
            int zeynep = Register("Zeynep Arslan", "2021003", "zeynep@karabuk.edu.tr");
            Check(zeynep > 0 && Scalar("SELECT IsAdmin FROM Students WHERE Id=@p0", zeynep) == 0, "a registered student is never an administrator");
            AuthService.Login("ayse@karabuk.edu.tr", "password123");
            AppSettings.Load();
            Check(!Session.IsAdmin && !AppSettings.IsAdmin, "a student session has no administrator role");

            // 8. Settings
            Console.WriteLine("Student settings");
            Check(AppSettings.Load() && AppSettings.DisplayName == "Ayşe Yılmaz" && AppSettings.NewPosts == AppSettings.NewPostsAll, "settings load for the signed-in student");
            AppSettings.Interests = "Programming, Sports";
            AppSettings.NewPosts = AppSettings.NewPostsDepartment;
            AppSettings.NotifyCafeteria = true;
            AppSettings.NotifyReplies = false;
            AppSettings.ShowProfile = false;
            Check(AppSettings.Save(), "settings can be saved");
            Check(Scalar("SELECT IsAdmin FROM Students WHERE Id=@p0", ayse) == 0, "saving settings never changes the role");
            AppSettings.Reset();
            AppSettings.Load();
            Check(AppSettings.Interests == "Programming, Sports" && AppSettings.NewPosts == "department" && AppSettings.NotifyCafeteria
                && !AppSettings.NotifyReplies && !AppSettings.ShowProfile && AppSettings.NotifyClasses && AppSettings.NotifyEvents, "all settings come back as saved");
            Session.Start(mehmet);
            AppSettings.Load();
            Check(AppSettings.Interests == "" && AppSettings.NewPosts == "all" && AppSettings.ShowProfile, "another student has their own, unchanged settings");
            AppSettings.Email = "ayse@karabuk.edu.tr";
            Check(!AppSettings.Save() && AppSettings.LastError.Contains("email"), "saving a profile with another student's email is refused");
            Check(AppSettings.Email == "mehmet@karabuk.edu.tr", "a refused save reloads the stored values");
            Session.Start(ayse);
            AppSettings.Load();

            // 9-10. Posts and replies
            Console.WriteLine("Posts and replies");
            IRepository<Post> posts = DataStore.Posts;
            int sampleCount = posts.GetAll().Count;
            Check(sampleCount == 2 && posts.GetAll().All(p => p.StudentId == 0), "the 2 sample posts are loaded and have no owner");
            Post post = new Post { Title = "Exam question", Body = "Anyone has notes?", Category = "Question", Department = "All departments", Author = AppSettings.DisplayName };
            posts.Add(post);
            Check(post.Id > 0 && post.StudentId == ayse, "a post is created and linked to its author");
            post.Title = "Exam question (updated)";
            posts.Update(post);
            Check(posts.GetById(post.Id).Title == "Exam question (updated)", "a post can be updated and read back");
            Session.Start(mehmet);
            Post seen = posts.GetById(post.Id);
            seen.Replies.Add(new Reply { Author = "Mehmet Demir", Body = "I have them", CreatedAt = DateTime.Now });
            posts.Update(seen);
            Post again = posts.GetById(post.Id);
            Check(again.Replies.Count == 1 && again.Replies[0].StudentId == mehmet && again.Replies[0].Author == "Mehmet Demir", "another student can reply; the reply keeps its author");
            seen.Title = "Hacked title";
            posts.Update(seen);
            Check(posts.GetById(post.Id).Title == "Exam question (updated)", "another student cannot change the post's text");
            Check(Throws<InvalidOperationException>(() => posts.Delete(post.Id)), "another student cannot delete the post");
            Check(Throws<InvalidOperationException>(() => posts.Delete(posts.GetAll().First(p => p.StudentId == 0).Id)), "sample posts cannot be deleted by a student");
            Session.Start(ayse);
            Check(posts.GetById(post.Id).Replies.Count == 1, "the author sees the reply");
            AppSettings.DisplayName = "Ayşe Kaya";
            AppSettings.Save();
            Check(posts.GetById(post.Id).Author == "Ayşe Kaya", "a renamed student's posts show the new name");
            Post bad = new Post { Title = "t", Body = "b", Category = "Question", Department = "All departments", Author = "A" };
            bad.Replies.Add(new Reply { Author = "A", Body = "" });
            Check(Throws<DataAccessException>(() => posts.Add(bad)) && Scalar("SELECT COUNT(*) FROM Posts WHERE Title='t'") == 0, "a failed multi-table save is rolled back");
            Post injection = new Post { Title = "x'); DROP TABLE Posts;--", Body = "b", Category = "Question", Department = "All departments", Author = "A" };
            posts.Add(injection);
            Check(posts.GetById(injection.Id).Title == "x'); DROP TABLE Posts;--" && Scalar("SELECT COUNT(*) FROM sqlite_master WHERE name='Posts'") == 1, "SQL injection text is stored as plain text");
            posts.Delete(injection.Id);
            long repliesBefore = Scalar("SELECT COUNT(*) FROM Replies");
            posts.Delete(post.Id);
            Check(posts.GetById(post.Id) == null && Scalar("SELECT COUNT(*) FROM Replies") == repliesBefore - 1, "deleting a post deletes its replies (foreign key cascade)");

            // 11-12, 14. Private data
            Console.WriteLine("Student-private data");
            IRepository<CourseClass> classes = DataStore.Classes;
            IRepository<LibraryBooking> bookings = DataStore.Bookings;
            CourseClass math = new CourseClass { Code = "MAT201", Name = "Numerical Analysis", Day = DayOfWeek.Tuesday, Start = new TimeSpan(9, 0, 0), End = new TimeSpan(11, 0, 0), Room = "B12", Instructor = "Dr. X" };
            classes.Add(math);
            LibraryBooking room = new LibraryBooking { Room = "Study room 3", Date = DateTime.Today.AddDays(1), Start = new TimeSpan(14, 0, 0), End = new TimeSpan(16, 0, 0), BookedBy = "Ayşe Kaya", Purpose = "Exam prep" };
            bookings.Add(room);
            Check(math.Id > 0 && math.StudentId == ayse && room.Id > 0 && room.StudentId == ayse, "classes and bookings are linked to the signed-in student");
            Restart();
            AuthService.Login("ayse@karabuk.edu.tr", "password123");
            CourseClass loaded = classes.GetAll().Single();
            Check(loaded.Code == "MAT201" && loaded.Day == DayOfWeek.Tuesday && loaded.Start == new TimeSpan(9, 0, 0) && loaded.End == new TimeSpan(11, 0, 0), "class schedule persists after restarting the application");
            LibraryBooking lb = bookings.GetAll().Single();
            Check(lb.Room == "Study room 3" && lb.Date == DateTime.Today.AddDays(1) && lb.Purpose == "Exam prep", "library bookings persist after restarting the application");
            loaded.Room = "C3";
            classes.Update(loaded);
            Check(classes.GetById(math.Id).Room == "C3", "a class can be updated");
            AuthService.Login("mehmet@karabuk.edu.tr", "password123");
            Check(classes.GetAll().Count == 0 && bookings.GetAll().Count == 0, "another student sees none of those classes or bookings");
            Check(classes.GetById(math.Id) == null && bookings.GetById(room.Id) == null, "another student cannot read them by id");
            Check(Throws<InvalidOperationException>(() => classes.Update(loaded)) && Throws<InvalidOperationException>(() => classes.Delete(math.Id)), "another student cannot change or delete a class");
            Check(Throws<InvalidOperationException>(() => bookings.Delete(room.Id)), "another student cannot delete a booking");
            classes.Add(new CourseClass { Code = "CS101", Name = "Intro", Day = DayOfWeek.Monday });
            Check(classes.GetAll().Count == 1, "each student has an independent schedule");
            Check(Throws<DataAccessException>(() => classes.Add(new CourseClass { Code = "BAD", Name = "Bad", Start = new TimeSpan(10, 0, 0), End = new TimeSpan(9, 0, 0) })), "a class that ends before it starts is refused");
            Session.End();
            Check(classes.GetAll().Count == 0 && Throws<InvalidOperationException>(() => classes.Add(new CourseClass { Code = "A", Name = "B" })), "nothing is readable or writable when nobody is signed in");
            AuthService.Login("ayse@karabuk.edu.tr", "password123");
            classes.Delete(math.Id);
            Check(classes.GetAll().Count == 0, "the owner can delete a class");

            // 13. Other modules (shared campus data is managed by the administrator)
            Console.WriteLine("Other modules");
            AuthService.Login("admin@karabuk.edu.tr", "adminpass123");
            CampusEvent ev = new CampusEvent { Title = "Spring fest", Date = DateTime.Today.AddDays(3), Location = "Square", Category = "Social", Description = "d" };
            DataStore.Events.Add(ev);
            ev.Location = "Stadium";
            DataStore.Events.Update(ev);
            Check(DataStore.Events.GetById(ev.Id).Location == "Stadium" && DataStore.Events.GetAll().Count == 1, "events: add, update, read");
            DataStore.Events.Delete(ev.Id);
            Check(DataStore.Events.GetAll().Count == 0, "events: delete");

            Announcement ann = new Announcement { Title = "Hello", Source = "me", Body = "b" };
            DataStore.Announcements.Add(ann);
            Check(DataStore.Announcements.GetAll().Count == 3, "announcements: add");
            DataStore.Announcements.Delete(ann.Id);

            Problem pr = new Problem { Title = "P", Solution = "S", Category = "General" };
            DataStore.Problems.Add(pr);
            pr.Solution = "S2";
            DataStore.Problems.Update(pr);
            Check(DataStore.Problems.GetById(pr.Id).Solution == "S2", "problems: add, update");
            DataStore.Problems.Delete(pr.Id);

            AuthService.Login("ayse@karabuk.edu.tr", "password123");
            LostItem lost = new LostItem { IsLost = false, Title = "Keys", Location = "Library", Date = DateTime.Today, Contact = "555" };
            DataStore.LostItems.Add(lost);
            Check(DataStore.LostItems.GetById(lost.Id).IsLost == false && lost.StudentId == ayse, "lost & found: add, linked to the reporter");
            AuthService.Login("mehmet@karabuk.edu.tr", "password123");
            Check(DataStore.LostItems.GetAll().Count == 1 && Throws<InvalidOperationException>(() => DataStore.LostItems.Delete(lost.Id)), "lost & found: everyone reads, only the reporter deletes");
            AuthService.Login("ayse@karabuk.edu.tr", "password123");
            DataStore.LostItems.Delete(lost.Id);

            AuthService.Login("admin@karabuk.edu.tr", "adminpass123");
            Check(DataStore.Meals.GetAll().Count == 5, "cafeteria: 5 starting days");
            Check(Throws<DataAccessException>(() => DataStore.Meals.Add(new MealDay { Day = DayOfWeek.Monday })), "cafeteria: a second menu for the same day is refused");
            MealDay sat = new MealDay { Day = DayOfWeek.Saturday, Soup = "Mercimek" };
            DataStore.Meals.Add(sat);
            Check(DataStore.Meals.GetById(sat.Id).Soup == "Mercimek", "cafeteria: add");
            DataStore.Meals.Delete(sat.Id);

            Building b = new Building { Name = "Dorm", Category = "Services", Description = "d", MapQuery = "q" };
            DataStore.Buildings.Add(b);
            Check(DataStore.Buildings.GetAll().Count == 11, "buildings: add");
            DataStore.Buildings.Delete(b.Id);

            TransportRoute rt = new TransportRoute { Name = "Line 9", Operator = "Op", Stops = "A - B", Times = "8:00", Notes = "n" };
            DataStore.Routes.Add(rt);
            Check(DataStore.Routes.GetById(rt.Id).Operator == "Op" && DataStore.Routes.GetAll().Count == 3, "transport: add, read");
            DataStore.Routes.Delete(rt.Id);

            // 15. Seed data
            Console.WriteLine("Starting data");
            long samples = Scalar("SELECT (SELECT COUNT(*) FROM Posts WHERE IsSample=1) + (SELECT COUNT(*) FROM Problems WHERE IsSample=1) + (SELECT COUNT(*) FROM Announcements WHERE IsSample=1) + (SELECT COUNT(*) FROM Buildings WHERE IsSample=1) + (SELECT COUNT(*) FROM Meals WHERE IsSample=1) + (SELECT COUNT(*) FROM TransportRoutes WHERE IsSample=1)");
            Check(samples == 2 + 7 + 2 + 10 + 5 + 2, "starting data from KbuData.cs is loaded and marked IsSample");
            DataStore.Problems.Delete(DataStore.Problems.GetAll().First().Id);
            long totalBefore = Scalar("SELECT (SELECT COUNT(*) FROM Posts) + (SELECT COUNT(*) FROM Problems) + (SELECT COUNT(*) FROM Announcements) + (SELECT COUNT(*) FROM Buildings) + (SELECT COUNT(*) FROM Meals) + (SELECT COUNT(*) FROM TransportRoutes) + (SELECT COUNT(*) FROM Students)");
            Restart(); Restart();
            long totalAfter = Scalar("SELECT (SELECT COUNT(*) FROM Posts) + (SELECT COUNT(*) FROM Problems) + (SELECT COUNT(*) FROM Announcements) + (SELECT COUNT(*) FROM Buildings) + (SELECT COUNT(*) FROM Meals) + (SELECT COUNT(*) FROM TransportRoutes) + (SELECT COUNT(*) FROM Students)");
            Check(totalBefore == totalAfter, "restarting twice does not duplicate data or bring back deleted samples");
            Check(Scalar("SELECT COUNT(*) FROM Students") == 4, "student accounts are not touched by seeding");

            // 16. Foreign keys
            Console.WriteLine("Foreign keys");
            Check(Throws<SqliteException>(() => Exec("INSERT INTO Replies (PostId, Author, Body, CreatedAt) VALUES (99999, 'a', 'b', '2026-01-01 00:00:00')")), "a reply for a post that does not exist is refused");
            Check(Throws<SqliteException>(() => Exec("INSERT INTO Classes (StudentId, Code, Name, Day, StartTime, EndTime) VALUES (99999, 'a', 'b', 1, '09:00:00', '10:00:00')")), "a class for a student that does not exist is refused");
            AuthService.Login("mehmet@karabuk.edu.tr", "password123");
            classes.Add(new CourseClass { Code = "X1", Name = "X", Day = DayOfWeek.Friday });
            Post mp = new Post { Title = "Mehmet post", Body = "b", Category = "Question", Department = "All departments", Author = "Mehmet Demir" };
            posts.Add(mp);
            Exec("DELETE FROM Students WHERE Id=@p0", mehmet);
            Check(Scalar("SELECT COUNT(*) FROM Classes WHERE StudentId=@p0", mehmet) == 0 && Scalar("SELECT COUNT(*) FROM StudentSettings WHERE StudentId=@p0", mehmet) == 0, "deleting a student deletes their classes and settings");
            Check(Scalar("SELECT COUNT(*) FROM Posts WHERE Id=@p0 AND StudentId IS NULL", mp.Id) == 1, "deleting a student keeps their posts (author link cleared)");

            // Permissions
            Console.WriteLine("Administrator permissions");
            AuthService.Login("admin@karabuk.edu.tr", "adminpass123");
            CampusEvent aEvent = new CampusEvent { Title = "Open day", Date = DateTime.Today.AddDays(2), Location = "Hall", Category = "Social", Description = "d" };
            Announcement aNews = new Announcement { Title = "Exam schedule", Source = "Registrar", Body = "b" };
            Problem aProblem = new Problem { Title = "Wi-Fi", Solution = "Restart", Category = "General" };
            MealDay aMeal = new MealDay { Day = DayOfWeek.Saturday, Soup = "Ezogelin" };
            Building aBuilding = new Building { Name = "Lab 2", Category = "Academic", Description = "d", MapQuery = "q" };
            TransportRoute aRoute = new TransportRoute { Name = "Line 5", Operator = "Op", Stops = "A - B", Times = "8", Notes = "n" };
            DataStore.Events.Add(aEvent); DataStore.Announcements.Add(aNews); DataStore.Problems.Add(aProblem);
            DataStore.Meals.Add(aMeal); DataStore.Buildings.Add(aBuilding); DataStore.Routes.Add(aRoute);
            Check(aEvent.Id > 0 && aNews.Id > 0 && aProblem.Id > 0 && aMeal.Id > 0 && aBuilding.Id > 0 && aRoute.Id > 0, "the administrator can add events, announcements, problems, menus, buildings and routes");
            aEvent.Title = "Open day 2";
            DataStore.Events.Update(aEvent);
            Check(DataStore.Events.GetById(aEvent.Id).Title == "Open day 2", "the administrator can edit shared records");

            AuthService.Login("ayse@karabuk.edu.tr", "password123");
            Check(DataStore.Events.GetAll().Any(x => x.Id == aEvent.Id) && DataStore.Announcements.GetAll().Any(x => x.Id == aNews.Id) && DataStore.Meals.GetAll().Any(x => x.Id == aMeal.Id)
                && DataStore.Buildings.GetAll().Any(x => x.Id == aBuilding.Id) && DataStore.Routes.GetAll().Any(x => x.Id == aRoute.Id) && DataStore.Problems.GetAll().Any(x => x.Id == aProblem.Id), "a student can read all shared campus data");
            Check(WritesDenied(DataStore.Events, new CampusEvent { Title = "Student event", Category = "Social" }, DataStore.Events.GetById(aEvent.Id)), "events: a student cannot add, edit or delete");
            Check(WritesDenied(DataStore.Announcements, new Announcement { Title = "Fake news" }, DataStore.Announcements.GetById(aNews.Id)), "announcements: a student cannot add, edit or delete");
            Check(WritesDenied(DataStore.Problems, new Problem { Title = "P", Solution = "S", Category = "General" }, DataStore.Problems.GetById(aProblem.Id)), "problems: a student cannot add, edit or delete");
            Check(WritesDenied(DataStore.Meals, new MealDay { Day = DayOfWeek.Sunday }, DataStore.Meals.GetById(aMeal.Id)), "cafeteria: a student cannot add, edit or delete");
            Check(WritesDenied(DataStore.Buildings, new Building { Name = "Fake" }, DataStore.Buildings.GetById(aBuilding.Id)), "buildings: a student cannot add, edit or delete");
            Check(WritesDenied(DataStore.Routes, new TransportRoute { Name = "Fake" }, DataStore.Routes.GetById(aRoute.Id)), "transport: a student cannot add, edit or delete");
            CampusEvent tampered = DataStore.Events.GetById(aEvent.Id);
            tampered.Title = "Changed by a student";
            Throws<PermissionException>(() => DataStore.Events.Update(tampered));
            Check(DataStore.Events.GetById(aEvent.Id).Title == "Open day 2", "a refused student edit leaves the record unchanged");
            Check(Throws<PermissionException>(() => DataStore.Events.Add(new CampusEvent { Title = "", Category = "" })), "the permission is checked before the input");

            Session.Start(ayse, true);   // a modified client that only claims to be an administrator
            Check(Session.IsAdmin && Throws<PermissionException>(() => DataStore.Events.Add(new CampusEvent { Title = "Forged", Category = "Social" })), "claiming the role in the client does not grant it (the database decides)");
            Session.End();
            Check(Throws<InvalidOperationException>(() => DataStore.Events.Add(new CampusEvent { Title = "Anonymous", Category = "Social" })), "nobody signed in cannot change shared data");

            AuthService.Login("admin@karabuk.edu.tr", "adminpass123");
            Exec("UPDATE Students SET IsAdmin = 0 WHERE Id=@p0", admin);
            Check(Session.IsAdmin && Throws<PermissionException>(() => DataStore.Events.Add(new CampusEvent { Title = "Late", Category = "Social" })), "removing the role in the database takes effect immediately");
            Exec("UPDATE Students SET IsAdmin = 1 WHERE Id=@p0", admin);
            DataStore.Events.Add(new CampusEvent { Title = "Back again", Category = "Social" });
            Check(DataStore.Events.GetAll().Any(x => x.Title == "Back again"), "the administrator can write again once the role is restored");

            // Moderation: an administrator can remove students' posts and reports, but not rewrite them
            AuthService.Login("ayse@karabuk.edu.tr", "password123");
            Post sPost = new Post { Title = "Student post", Body = "text", Category = "Question", Department = "All departments", Author = "Ayşe Kaya" };
            posts.Add(sPost);
            LostItem sLost = new LostItem { IsLost = true, Title = "Umbrella", Date = DateTime.Today };
            DataStore.LostItems.Add(sLost);
            classes.Add(new CourseClass { Code = "PRV1", Name = "Private class", Day = DayOfWeek.Monday });
            bookings.Add(new LibraryBooking { Room = "Room 9", Date = DateTime.Today, Start = new TimeSpan(10, 0, 0), End = new TimeSpan(11, 0, 0), BookedBy = "Ayşe" });
            AuthService.Login("admin@karabuk.edu.tr", "adminpass123");
            Post adminCopy = posts.GetById(sPost.Id);
            adminCopy.Title = "Edited by admin";
            posts.Update(adminCopy);
            Check(posts.GetById(sPost.Id).Title == "Student post", "an administrator cannot rewrite a student's post");
            Check(classes.GetAll().Count == 0 && bookings.GetAll().Count == 0 && classes.GetAll().All(c => c.StudentId != ayse), "an administrator cannot see students' classes or library bookings");
            posts.Delete(sPost.Id);
            DataStore.LostItems.Delete(sLost.Id);
            Check(posts.GetById(sPost.Id) == null && DataStore.LostItems.GetById(sLost.Id) == null, "an administrator can delete a student's post and lost & found report");
            int sampleId = Scalar("SELECT Id FROM Posts WHERE IsSample = 1 ORDER BY Id LIMIT 1") > 0 ? (int)Scalar("SELECT Id FROM Posts WHERE IsSample = 1 ORDER BY Id LIMIT 1") : 0;
            posts.Delete(sampleId);
            Check(sampleId > 0 && posts.GetById(sampleId) == null && Scalar("SELECT COUNT(*) FROM Posts WHERE IsSample = 1") == 1, "an administrator can delete a starting-data post");
            DataStore.Events.Delete(aEvent.Id); DataStore.Announcements.Delete(aNews.Id); DataStore.Problems.Delete(aProblem.Id);
            DataStore.Meals.Delete(aMeal.Id); DataStore.Buildings.Delete(aBuilding.Id); DataStore.Routes.Delete(aRoute.Id);
            Check(DataStore.Events.GetById(aEvent.Id) == null && DataStore.Routes.GetById(aRoute.Id) == null, "the administrator can delete shared records");
            AuthService.Login("ayse@karabuk.edu.tr", "password123");
            Check(classes.GetAll().Any(c => c.Code == "PRV1") && bookings.GetAll().Any(b => b.Room == "Room 9"), "the student's own private data is still there");

            // Change password
            Console.WriteLine("Change password");
            Session.End();
            Check(!AuthService.ChangePassword("password123", "NewPass!2026", "NewPass!2026").Success, "nobody signed in cannot change a password");
            AuthService.Login("ayse@karabuk.edu.tr", "password123");
            string hashBefore = Hash(ayse), zeynepBefore = Hash(zeynep);
            Check(!AuthService.ChangePassword("wrong-password", "NewPass!2026", "NewPass!2026").Success, "a wrong current password is refused");
            Check(!AuthService.ChangePassword("", "NewPass!2026", "NewPass!2026").Success, "an empty current password is refused");
            Check(!AuthService.ChangePassword("password123", "NewPass!2026", "Different!2026").Success, "a confirmation that does not match is refused");
            Check(!AuthService.ChangePassword("password123", "short", "short").Success, "a too short new password is refused");
            Check(!AuthService.ChangePassword("password123", new string('a', 129), new string('a', 129)).Success, "a too long new password is refused");
            Check(!AuthService.ChangePassword("password123", "          ", "          ").Success, "a password made only of spaces is refused");
            Check(!AuthService.ChangePassword("password123", "password123", "password123").Success, "the new password must differ from the current one");
            Check(Hash(ayse) == hashBefore, "refused attempts leave the stored hash untouched");
            AuthResult changed = AuthService.ChangePassword("password123", "NewPass!2026", "NewPass!2026");
            Check(changed.Success && Session.IsSignedIn && Session.CurrentStudentId == ayse, "the password is changed and the student stays signed in");
            string hashAfter = Hash(ayse);
            Check(hashAfter != hashBefore && hashAfter.StartsWith("PBKDF2-SHA256$") && !hashAfter.Contains("NewPass!2026"), "the new password is stored as a new PBKDF2 hash, not plain text");
            Check(!AuthService.Login("ayse@karabuk.edu.tr", "password123").Success, "the old password stops working");
            Check(AuthService.Login("ayse@karabuk.edu.tr", "NewPass!2026").Success, "the new password works");
            Check(Hash(zeynep) == zeynepBefore && AuthService.Login("zeynep@karabuk.edu.tr", "password123").Success, "other accounts are not affected");
            AuthService.Login("ayse@karabuk.edu.tr", "NewPass!2026");
            Check(AuthService.ChangePassword("NewPass!2026", "x' OR '1'='1 -- ok", "x' OR '1'='1 -- ok").Success && AuthService.Login("ayse@karabuk.edu.tr", "x' OR '1'='1 -- ok").Success, "passwords with quotes and SQL characters work (parameterized)");
            AuthService.Login("admin@karabuk.edu.tr", "adminpass123");
            Check(AuthService.ChangePassword("adminpass123", "AdminNew#2026", "AdminNew#2026").Success, "the administrator can change their password");
            Check(!AuthService.Login("admin@karabuk.edu.tr", "adminpass123").Success && AuthService.Login("admin@karabuk.edu.tr", "AdminNew#2026").Success && Session.IsAdmin, "the administrator logs in with the new password and keeps the role");

            // Database upgrade
            Console.WriteLine("Database upgrade (version 1 to 2)");
            string oldPath = Path.Combine(Path.GetTempPath(), "kampus-v1-" + Guid.NewGuid().ToString("N") + ".db");
            using (SqliteConnection raw = new SqliteConnection("Data Source=" + oldPath + ";Foreign Keys=True"))
            {
                raw.Open();
                Schema.Apply(raw, 1);
                using (SqliteCommand insert = Sql.Command(raw, null, "INSERT INTO Students (FullName, StudentNumber, Email, Department, Year, PasswordHash, CreatedAt) VALUES ('Old Student', 'OLD1', 'old@karabuk.edu.tr', 'D', '1st year', @h, '2025-01-01 00:00:00')"))
                {
                    Sql.Param(insert, "@h", PasswordHasher.Hash("oldpassword1"));
                    insert.ExecuteNonQuery();
                }
                Check(Sql.ScalarLong(raw, null, "PRAGMA user_version;") == 1 && Sql.ScalarLong(raw, null, "SELECT COUNT(*) FROM pragma_table_info('Students') WHERE name='IsAdmin'") == 0, "a version 1 database has no role column");
            }
            Session.End();
            Database.Initialize(oldPath);
            Check(Scalar("PRAGMA user_version;") == 2 && Scalar("SELECT COUNT(*) FROM pragma_table_info('Students') WHERE name='IsAdmin'") == 1, "opening it upgrades it to version 2");
            Check(Scalar("SELECT IsAdmin FROM Students WHERE Email='old@karabuk.edu.tr'") == 0 && AuthService.Login("old@karabuk.edu.tr", "oldpassword1").Success && !Session.IsAdmin, "existing accounts survive the upgrade as normal students");
            Check(!AuthService.AdminExists() && AuthService.CreateInitialAdmin("New Admin", "new.admin@karabuk.edu.tr", "adminpass123").Success && AuthService.AdminExists(), "an upgraded database has no administrator until one is created");
            Database.Initialize(oldPath);
            Check(Scalar("SELECT COUNT(*) FROM Students") == 2 && Scalar("PRAGMA user_version;") == 2, "opening an upgraded database again changes nothing");
            Session.End();
            Database.Initialize(dbPath);
            try { File.Delete(oldPath); } catch (IOException) { }

            Console.WriteLine();
            Console.WriteLine("Passed: " + passed + "   Failed: " + failed);
            try { File.Delete(dbPath); } catch (IOException) { }
            return failed == 0 ? 0 : 1;
        }
    }
}
