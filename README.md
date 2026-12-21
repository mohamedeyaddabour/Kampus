# Kampüs

**The student app for Karabük University (KBÜ).** Check your class schedule, the cafeteria menu, the campus map, transport, events and announcements, and get help from other students, all in one place.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-desktop-0078D4)
![C#](https://img.shields.io/badge/C%23-language-239120)
![SQLite](https://img.shields.io/badge/SQLite-database-003B57?logo=sqlite&logoColor=white)

---

## Features

### For students

| Area | What you can do |
|------|-----------------|
| **Dashboard** | See classes today, open questions, events this week and today's lunch, plus recent activity. |
| **Home** | Tiles that open every part of the app. |
| **Community posts** | Ask for help, share news and reply to other students. |
| **Problems & solutions** | Search common problems with ready-made answers. |
| **Notifications** | See new posts that match your setting: none, all, or only posts from your department. |
| **Class schedule** | Keep your weekly timetable. |
| **Cafeteria menu** | Read the weekly lunch menu and the meal price. |
| **Library & study rooms** | Book a study room and see library information. |
| **Transport** | Find buses and minibuses that serve the campus. |
| **Events** | Browse campus events, workshops and talks. |
| **Announcements** | Read official notices. |
| **Lost & found** | Report lost things and things you have found. |
| **Campus map** | See the main buildings and open them in Maps. |
| **Help & contacts** | Phone numbers, websites and the virtual campus tour. |
| **Profile & settings** | Your student details, interests, notification options and privacy. |

### For administrators

- Manage shared campus data: events, announcements, cafeteria menu, buildings, transport and help content.
- Students can view this data but cannot change it. The rules are enforced in the data layer, not only in the buttons.
- The first administrator account is created the first time the app runs.

---

## Getting started

### Requirements

- Windows 10 or 11
- Visual Studio 2026 with the **.NET desktop development** workload
- .NET 10 SDK
- NuGet package: `Guna.UI2.WinForms`

### Run the app

1. Open `Kampus.slnx` in Visual Studio.
2. Choose **Build → Rebuild Solution**.
3. Press **F5** to run.
4. On the first launch, create the administrator account. The login screen appears after that.

The database is created automatically at:

```
%LocalAppData%\Kampus\kampus.db
```

### Run the tests

```bash
dotnet run --project Kampus.Tests
```

---

## Project structure

```
Kampus/
├── KampusInterface.cs        Main window: navbar, menus, page switching, login flow
├── Program.cs                Start-up (creates the database on first launch)
├── Core/                     Theme (colors), Ui (shared controls), AppSettings, Session
├── Controls/                 CardPanel, ResponsiveGrid (layout), MenuRenderer, ProfileHeader
├── Auth/                     Login, register, administrator setup, change password
├── Pages/                    One page per feature. CrudPage.cs is the shared list page
│                             (search, add, edit, delete)
├── Dialogs/                  RecordEditor (create/edit window), PostDetailDialog, FieldSpec
├── Models/                   Data classes: Post, CampusEvent, CourseClass, Building, ...
├── Data/
│   ├── DataStore.cs          Where the pages get their data
│   ├── IRepository.cs        The repository interface
│   ├── KbuData.cs            Karabük University starting data
│   └── Database/             SQLite connection, tables, seeding and repositories
└── Assets/                   logo.png (navbar and login logo), app.ico (taskbar icon)
```

---

## Database

- **Engine:** SQLite, one file, no server to install.
- **Tables:** described in `DATABASE.md`.
- **Starting data:** copied once from `KbuData.cs` and marked `IsSample = 1`, so it is easy to tell sample records from real ones.
- **Passwords:** stored as PBKDF2 hashes, never as plain text.
- **Changing the data layer:** the pages only talk to the repositories in `Data/`. Replacing a repository does not require changes to the pages.

---

## Data sources

The starting information comes from public Karabük University pages, including `karabuk.edu.tr`, the library website `kutuphane.karabuk.edu.tr`, the student services website `sks.karabuk.edu.tr`, the student information system (OBS) pages, and the virtual campus tour.

> **Check every fact against the official websites before you publish the app.**

---

## Known limitations

- Library working hours, shuttle timetables and weekly cafeteria menus are not published as data the app can read. Users enter them, and the pages link to the official websites.
- Notifications are a filtered list inside the app. They are not push alerts.
- The faculty and department lists are taken from public sources. Compare them with the official list before you publish.

---

## Contributing

1. Create a branch for your change.
2. Keep pages, data and database code separate, as described in the project structure.
3. Run `dotnet run --project Kampus.Tests` before you open a pull request.
4. Describe what changed and how you tested it.

---

## License

Add the license for this project here.

---

<p align="center">Made for the students of Karabük University</p>
