# Kampüs – database integration

The app stores its data in **SQLite** instead of memory. The pages, navigation and design are unchanged;
they still talk to `DataStore` and `IRepository<T>`. Accounts have a role (student or administrator), and
every signed-in account can change its own password.

## Run it

1. Open `Kampus.slnx` in Visual Studio (needs the .NET 10 SDK) and run the `Kampus` project. NuGet restores
   `Microsoft.Data.Sqlite` and `Guna.UI2.WinForms`.
2. The database file is created on the first launch at `%LocalAppData%\Kampus\kampus.db`
   (the path is also in `Database.FilePath`). Delete the file to start again from scratch.
3. **First launch: create the administrator.** While the database has no administrator, a "first-time setup"
   window appears before the login screen. Enter a name, an email and a password. Then log in with that email.
   (If you close that window, the application exits and asks again next time.)
4. Students use **Register** on the login screen. Open the file with "DB Browser for SQLite" to look inside.
5. Database tests: `dotnet run --project Kampus.Tests` (prints PASS/FAIL for each check, exit code 0 = all passed).

## Administrator role

**What each role can do**

| Data | Student | Administrator |
|---|---|---|
| Events, announcements, problems & solutions, cafeteria menus, campus buildings, transport routes | view only | add, edit, delete |
| Posts and replies | read, post, reply, edit/delete own posts | the same, plus delete any post (moderation) |
| Lost & found | read, report, edit/delete own reports | the same, plus delete any report (moderation) |
| Class schedule, library bookings | own only | own only (administrators cannot see students' private data) |
| Own profile, settings, password | yes | yes |

**How it is enforced.** `Students.IsAdmin` (0/1) holds the role. Shared-data repositories set `AdminOnlyWrites`,
and `SqliteRepository` then calls `Authorization.RequireAdmin()` at the start of every add, update and delete,
inside the same transaction. That check reads `IsAdmin` from the database for the signed-in account, so:
- hiding buttons in the UI is only a convenience (`CrudPage` asks the repository whether writes need an admin);
- a modified client that claims to be an admin is refused (`Session.IsAdmin` is never trusted);
- removing someone's admin role in the database takes effect immediately, even during their session;
- a student gets a clear message (`PermissionException`), and the permission is checked before the input is validated.

**Creating the first administrator.** `AuthService.CreateInitialAdmin(name, email, password)`:
- works only while **no administrator exists**, so it cannot be used to add admins later; the check and the insert
  are in one transaction;
- takes the email and password from the person setting the application up: no default account and no password in the code;
- stores the password as a PBKDF2 hash, applies the normal password rules, and gives the account a generated unique
  number (`ADMIN-001`), the department "Administration" and the year "Staff";
- is called only from the setup window (`Dialogs/AdminSetupDialog.cs`), which `Program.Main` shows when
  `AuthService.AdminExists()` is false. Registration can never create an admin, and the settings screen cannot change the role.

**Recovery and extra administrators (done outside the app, with DB Browser for SQLite).** The app has no screen for
managing admins, by design. If you need another administrator: `UPDATE Students SET IsAdmin = 1 WHERE Email = 'person@…';`.
If the administrator password is lost: log in as another admin, or delete the admin row
(`DELETE FROM Students WHERE IsAdmin = 1;`) and start the app again: the setup window returns. Whoever can edit
the database file can do this, so protect the file like any other secret (it lives in the Windows user's profile).

## Change password

Settings → Account → **Change password** opens a dialog with *current password*, *new password* and *confirm*.
`AuthService.ChangePassword` (always for the signed-in account only) checks, in order: signed in, current password
given, new password valid (8–128 characters, not only spaces), confirmation equal, new password different from the
current one, and then verifies the current password against the stored hash. The new password is stored as a fresh
PBKDF2 hash (new random salt) with `UPDATE … WHERE PasswordHash = <old hash>`, so two changes at once cannot overwrite
each other. The session stays signed in. Registration and administrator setup use the same password rules.

## Files

**New**
- `Data/Database/Database.cs` – file path, connection string, `Database.Open()` (foreign keys on), `Initialize()`
- `Data/Database/Schema.cs` – all `CREATE TABLE` statements and versioning (`PRAGMA user_version`)
- `Data/Database/Seeder.cs` – copies `KbuData.cs` into the database once
- `Data/Database/SqliteRepository.cs` – shared SQL, transactions, ownership and role rules, error translation
- `Data/Database/PostRepository.cs`, `StudentRepositories.cs` (classes, bookings), `CampusRepositories.cs` (the rest)
- `Data/Database/Sql.cs`, `DataAccessException.cs` – value conversion, input checks, friendly error type
- `Data/Database/Authorization.cs` – role check against the database, `PermissionException`, `IWriteProtected`
- `Auth/AuthService.cs`, `Auth/PasswordHasher.cs` – register, login, change password, first administrator, PBKDF2
- `Core/Session.cs` – the signed-in account and its role (for the interface only)
- `Dialogs/ChangePasswordDialog.cs`, `Dialogs/AdminSetupDialog.cs`
- `Models/Student.cs`
- `Kampus.Tests/` – test project; `DATABASE.md` – this file

**Modified**
- `Core/AppSettings.cs` – same properties; `Load()`/`Save()` use the database; read-only `IsAdmin`; `Reset()`, `LastError`
- `Data/DataStore.cs` – database repositories instead of `InMemoryRepository`
- `Auth/LoginPage.cs`, `Auth/RegisterPage.cs` – real login and registration
- `Program.cs` – initializes the database; shows the first-time administrator setup when needed
- `KampusInterface.cs` – ends the session on logout; loads the account's settings and refreshes the profile menu on login
- `Pages/CrudPage.cs` – database errors shown as messages; no Add/Edit/Delete for students on admin-only data; `CanModify`/`CanDelete` hooks
- `Pages/PostsPage.cs`, `Pages/LostFoundPage.cs` – author edits; author or administrator deletes
- `Pages/SettingsPage.cs` – working Change password; real save errors; "(administrator)" in the account card
- `Pages/ProfilePage.cs` – administrators are labelled
- `Pages/LibraryPage.cs` – banner text only
- `Models/Community.cs`, `CampusLife.cs`, `CampusServices.cs` – added `StudentId` (and `Reply.Id`)
- `Kampus.csproj` (SQLite package), `Kampus.slnx` (test project), `README.txt`

`InMemoryRepository.cs` is kept but no longer used.

## Tables and relationships

```
Students 1──1 StudentSettings        (settings deleted with the student)
Students 1──* Classes                (deleted with the student)
Students 1──* LibraryBookings        (deleted with the student)
Students 1──* Posts                  (student deleted -> StudentId becomes NULL, post stays)
Students 1──* Replies                (same)
Students 1──* LostItems              (same)
Posts    1──* Replies                (post deleted -> its replies are deleted)
Events, Announcements, Problems, Meals, Buildings, TransportRoutes   shared; written by administrators only
Meta                                 schema/seed bookkeeping
```

- **Schema versions:** version 1 = the original tables. **Version 2** adds `Students.IsAdmin INTEGER NOT NULL DEFAULT 0
  CHECK (IsAdmin IN (0,1))` and an index. A version 1 database upgrades in place on the next launch inside one
  transaction; every existing account stays a normal student, and the setup window then creates the administrator.
- **Keys/constraints:** integer primary keys; `Students.Email` and `StudentNumber` unique (case-insensitive);
  `Meals.DayOfWeek` unique (one menu per weekday); `CHECK` on day (0-6), end time after start time,
  `NewPosts` in (`off`,`all`,`department`), booleans 0/1. Indexes on every foreign key and on dates used for sorting.
- **Types:** dates `yyyy-MM-dd HH:mm:ss` text, times `HH:mm:ss` text, `DayOfWeek` integer, booleans 0/1.
  `Start`/`End`/`Date` are stored as `StartTime`/`EndTime`/`EventDate`… because they are SQL keywords or ambiguous.
- **Starting data:** rows from `KbuData.cs` have `IsSample = 1` and no owner. A flag in `Meta` makes seeding run once.
  Seeding writes directly through the seeder, so it does not need a signed-in administrator.

## Security notes

- Passwords: PBKDF2-HMAC-SHA256, 600,000 iterations, random 16-byte salt per password, constant-time comparison.
  Login failures give one generic message and take the same time for unknown emails.
- All SQL is parameterized; table and column names come from code, never from input.
- Roles are checked in the database layer on every write, not only in the interface.
- Not included: lock-out after repeated wrong passwords (also for the "current password" box), password reset by email,
  an in-app screen to manage administrators, audit logging. The database file itself is not encrypted, and anyone who can
  edit the file directly (for example with DB Browser) can change roles, so the file's protection is the real boundary.

## Testing report

`Kampus.Tests` runs 143 checks against temporary databases. All 143 passed in my environment.

- **Database and accounts (83 checks):** creation and tables; registration; login; hashes; settings per student;
  posts and replies; private classes and bookings (persisting across a simulated restart, isolated between students);
  all other modules; seeding without duplicates; foreign keys and cascades; rollback of failed saves; SQL-injection text.
- **Administrator (17 account-role checks, including that saving settings never changes the role, + 21 permission checks):** a new database has no admin; setup refuses weak
  passwords, bad emails, existing emails and missing names; the first admin is created with a hashed password and a
  generated number; a second admin cannot be created through setup; admin login and role in the session and in `AppSettings`;
  registered students and saving settings never grant the role; an admin can add, edit and delete every shared record type;
  a student can read everything but add, edit and delete nothing in events, announcements, problems, cafeteria, buildings
  and transport (nothing changes); permission is checked before validation; a client claiming the admin role is refused;
  nobody signed in is refused; removing the role in the database takes effect mid-session; admins can delete students'
  posts and lost & found reports but cannot rewrite posts or see students' classes and bookings.
- **Change password (17 checks):** refused when signed out, with a wrong or empty current password, a mismatching
  confirmation, a too short, too long or blank password, or the same password; refused attempts leave the hash untouched;
  success keeps the session, stores a new salted PBKDF2 hash (not plain text), the old password stops working and the
  new one works; other accounts are unaffected; quotes and SQL characters in passwords work; the admin can change theirs and keeps the role.
- **Upgrade (5 checks):** a version 1 database upgrades to version 2, existing accounts survive as students, no admin
  exists until one is created, and reopening changes nothing.

As a spot check that the permission tests catch mistakes, I switched off enforcement for one table and the tests failed as expected.

**Limits of what I could verify:** my environment could not restore NuGet packages or compile Windows Forms, so
(1) the tests ran against the system SQLite 3.45 through a small stand-in for the `Microsoft.Data.Sqlite` calls,
not the real package, and (2) the Windows Forms project, including the two new dialogs, was not compiled or clicked through.
I checked all UI files for syntax errors. Please build the solution, run `dotnet run --project Kampus.Tests`, and click through:
first-time administrator setup → log in as admin → add an event → Settings → Change password (wrong password, mismatch, success)
→ sign out → register a student → confirm the Events page has no Add/Edit/Delete buttons → check a post by another student
shows no Edit button.
