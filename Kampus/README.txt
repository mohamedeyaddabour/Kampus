KAMPÜS - Karabük University student app (Windows Forms, C#)

WHERE THINGS ARE
  KampusInterface.cs        Main window: navbar, menus, page switching, login flow
  Core/                     Theme (colors), Ui (shared controls), AppSettings (student settings)
  Controls/                 CardPanel, ResponsiveGrid (layout), MenuRenderer, ProfileHeader
  Auth/                     LoginForm, RegisterForm, AdminSetupForm, ChangePasswordForm (Designer forms) and BrandPanel
  Pages/                    One page per feature. CrudPage.cs is the shared list page
                            (search, add, edit, delete). Each feature page only describes its fields.
  Dialogs/                  RecordEditor (the create/edit window), PostDetailDialog (post and replies),
                            FieldSpec (describes a field)
  Models/                   The data classes (Post, CampusEvent, CourseClass, Building, ...)
  Data/                     DataStore.cs (where the pages get data), IRepository.cs,
                            InMemoryRepository.cs, KbuData.cs (Karabük University starting data)
  Assets/                   logo.png (navbar and login logo), app.ico (taskbar icon)

DATABASE (SQLite)
  The app stores everything in a SQLite file: %LocalAppData%\Kampus\kampus.db
  It is created on the first launch (Program.cs calls Database.Initialize()).
  Data/Database/   Database.cs (connection), Schema.cs (tables), Seeder.cs (starting data),
                   SqliteRepository.cs (shared SQL code) and one repository per record type.
  Data/DataStore.cs  The pages still get their data from here, now from the database.
  Auth/AuthService.cs, Auth/PasswordHasher.cs  Register, login, change password, first administrator
                   (PBKDF2 password hashes).
  Core/Session.cs  The signed-in account. Core/AppSettings.cs  That account's profile and settings.
  ADMIN ROLE: the first time the app starts without an administrator (new database, or one that was
  upgraded from version 1) it asks you to create the administrator account before the login screen.
  Administrators manage shared campus data (events, announcements, cafeteria, buildings, transport, help);
  regular students can only view it. The rules are enforced in the repositories, not only in the buttons.
  Settings > Change password lets every signed-in account change its own password.
  KbuData.cs holds the starting data. It is copied into the database once, marked IsSample = 1.
  Full description of the tables, rules and tests: see DATABASE.md in the solution folder.
  Run the database tests with:  dotnet run --project Kampus.Tests

NOTES
  - Library hours, transport times and the cafeteria menu are not published as data
    the app can read. They are left for the users to enter, and the pages link to the
    official websites.
