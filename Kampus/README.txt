KAMPÜS - Karabük University student app (Windows Forms, C#)

WHERE THINGS ARE
  KampusInterface.cs        Main window: navbar, menus, page switching, login flow
  Core/                     Theme (colors), Ui (shared controls), AppSettings (student settings)
  Controls/                 CardPanel, ResponsiveGrid (layout), MenuRenderer, ProfileHeader
  Auth/                     Login and register pages
  Pages/                    One page per feature. CrudPage.cs is the shared list page
                            (search, add, edit, delete). Each feature page only describes its fields.
  Dialogs/                  RecordEditor (the create/edit window), PostDetailDialog (post and replies),
                            FieldSpec (describes a field)
  Models/                   The data classes (Post, CampusEvent, CourseClass, Building, ...)
  Data/                     DataStore.cs (where the pages get data), IRepository.cs,
                            InMemoryRepository.cs, KbuData.cs (Karabük University starting data)
  Assets/                   logo.png (navbar and login logo), app.ico (taskbar icon)

FOR THE DATABASE TEAM
  1. Each record type has a repository (IRepository<T>) in Data/DataStore.cs.
     Replace each InMemoryRepository with a class that reads and writes the database.
     The pages never talk to the database directly, so nothing else needs to change.
  2. Student settings and the sign-in are in Core/AppSettings.cs (Load / Save) and
     Auth/LoginPage.cs and Auth/RegisterPage.cs (the place marked "database").
  3. Models have an Id (IEntity). Use it as the primary key.
  4. KbuData.cs holds the starting data. The lists of faculties, categories and
     contacts are there too. Check them against karabuk.edu.tr before you publish.

NOTES
  - Library hours, transport times and the cafeteria menu are not published as data
    the app can read. They are left for the users to enter, and the pages link to the
    official websites.
