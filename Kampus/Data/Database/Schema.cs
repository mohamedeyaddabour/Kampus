using Microsoft.Data.Sqlite;

namespace Kampus
{
    // Creates and upgrades the tables. The version is kept in SQLite's PRAGMA user_version,
    // so a future change is added as a new "if (version < 2)" step and old databases upgrade in place.
    public static class Schema
    {
        public const int CurrentVersion = 2;

        public static void Apply(SqliteConnection connection)
        {
            Apply(connection, CurrentVersion);
        }

        // Brings the database up to targetVersion (only tests use a target below CurrentVersion,
        // to build an old database and check that it upgrades correctly)
        public static void Apply(SqliteConnection connection, int targetVersion)
        {
            int version = (int)Sql.ScalarLong(connection, null, "PRAGMA user_version;");

            using (SqliteTransaction transaction = connection.BeginTransaction())
            {
                if (version < 1 && targetVersion >= 1)
                {
                    Run(connection, transaction, Version1);
                }

                if (version < 2 && targetVersion >= 2)
                {
                    Run(connection, transaction, Version2);
                }

                // Future versions: if (version < 3 && targetVersion >= 3) { Run(connection, transaction, Version3); }

                if (version < targetVersion)
                {
                    Run(connection, transaction, "PRAGMA user_version = " + targetVersion + ";");
                }

                transaction.Commit();
            }
        }

        private static void Run(SqliteConnection connection, SqliteTransaction transaction, string script)
        {
            using (SqliteCommand command = Sql.Command(connection, transaction, script))
            {
                command.ExecuteNonQuery();
            }
        }

        // Version 2: the Admin role. Every existing account stays a normal student (IsAdmin = 0).
        private const string Version2 = @"
ALTER TABLE Students ADD COLUMN IsAdmin INTEGER NOT NULL DEFAULT 0 CHECK (IsAdmin IN (0, 1));
CREATE INDEX IX_Students_IsAdmin ON Students(IsAdmin);
";

        // Column names avoid SQL keywords (Start/End -> StartTime/EndTime, Date -> EventDate ...).
        // IsSample = 1 marks the starting data from KbuData.cs, so it can be told apart from student data.
        private const string Version1 = @"
CREATE TABLE Meta (
    Name  TEXT PRIMARY KEY,
    Value TEXT NOT NULL
);

CREATE TABLE Students (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName      TEXT NOT NULL CHECK (length(trim(FullName)) > 0),
    StudentNumber TEXT NOT NULL UNIQUE COLLATE NOCASE CHECK (length(trim(StudentNumber)) > 0),
    Email         TEXT NOT NULL UNIQUE COLLATE NOCASE CHECK (length(trim(Email)) > 0),
    Department    TEXT NOT NULL,
    Year          TEXT NOT NULL,
    PasswordHash  TEXT NOT NULL,
    CreatedAt     TEXT NOT NULL
);

CREATE TABLE StudentSettings (
    StudentId       INTEGER PRIMARY KEY REFERENCES Students(Id) ON DELETE CASCADE,
    Interests       TEXT    NOT NULL DEFAULT '',
    NewPosts        TEXT    NOT NULL DEFAULT 'all' CHECK (NewPosts IN ('off', 'all', 'department')),
    NotifyReplies   INTEGER NOT NULL DEFAULT 1 CHECK (NotifyReplies   IN (0, 1)),
    NotifyClasses   INTEGER NOT NULL DEFAULT 1 CHECK (NotifyClasses   IN (0, 1)),
    NotifyEvents    INTEGER NOT NULL DEFAULT 1 CHECK (NotifyEvents    IN (0, 1)),
    NotifyCafeteria INTEGER NOT NULL DEFAULT 0 CHECK (NotifyCafeteria IN (0, 1)),
    ShowProfile     INTEGER NOT NULL DEFAULT 1 CHECK (ShowProfile     IN (0, 1))
);

CREATE TABLE Posts (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    Title      TEXT NOT NULL,
    Body       TEXT NOT NULL,
    Category   TEXT NOT NULL,
    Department TEXT NOT NULL,
    Author     TEXT NOT NULL,
    StudentId  INTEGER REFERENCES Students(Id) ON DELETE SET NULL,
    CreatedAt  TEXT NOT NULL,
    IsSample   INTEGER NOT NULL DEFAULT 0
);
CREATE INDEX IX_Posts_StudentId ON Posts(StudentId);
CREATE INDEX IX_Posts_CreatedAt ON Posts(CreatedAt);

CREATE TABLE Replies (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    PostId    INTEGER NOT NULL REFERENCES Posts(Id) ON DELETE CASCADE,
    StudentId INTEGER REFERENCES Students(Id) ON DELETE SET NULL,
    Author    TEXT NOT NULL,
    Body      TEXT NOT NULL,
    CreatedAt TEXT NOT NULL
);
CREATE INDEX IX_Replies_PostId    ON Replies(PostId);
CREATE INDEX IX_Replies_StudentId ON Replies(StudentId);

CREATE TABLE Classes (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    StudentId  INTEGER NOT NULL REFERENCES Students(Id) ON DELETE CASCADE,
    Code       TEXT NOT NULL,
    Name       TEXT NOT NULL,
    Day        INTEGER NOT NULL CHECK (Day BETWEEN 0 AND 6),
    StartTime  TEXT NOT NULL,
    EndTime    TEXT NOT NULL,
    Room       TEXT NOT NULL DEFAULT '',
    Instructor TEXT NOT NULL DEFAULT '',
    CHECK (EndTime > StartTime)
);
CREATE INDEX IX_Classes_Student ON Classes(StudentId, Day);

CREATE TABLE LibraryBookings (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    StudentId   INTEGER NOT NULL REFERENCES Students(Id) ON DELETE CASCADE,
    Room        TEXT NOT NULL,
    BookingDate TEXT NOT NULL,
    StartTime   TEXT NOT NULL,
    EndTime     TEXT NOT NULL,
    BookedBy    TEXT NOT NULL,
    Purpose     TEXT NOT NULL DEFAULT '',
    CHECK (EndTime > StartTime)
);
CREATE INDEX IX_Bookings_Student ON LibraryBookings(StudentId, BookingDate);

CREATE TABLE Events (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Title       TEXT NOT NULL,
    EventDate   TEXT NOT NULL,
    Location    TEXT NOT NULL DEFAULT '',
    Category    TEXT NOT NULL,
    Description TEXT NOT NULL DEFAULT ''
);
CREATE INDEX IX_Events_Date ON Events(EventDate);

CREATE TABLE Announcements (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Title         TEXT NOT NULL,
    PublishedDate TEXT NOT NULL,
    Source        TEXT NOT NULL DEFAULT '',
    Body          TEXT NOT NULL DEFAULT '',
    IsSample      INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE LostItems (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    StudentId   INTEGER REFERENCES Students(Id) ON DELETE SET NULL,
    IsLost      INTEGER NOT NULL CHECK (IsLost IN (0, 1)),
    Title       TEXT NOT NULL,
    Location    TEXT NOT NULL DEFAULT '',
    ItemDate    TEXT NOT NULL,
    Contact     TEXT NOT NULL DEFAULT '',
    Description TEXT NOT NULL DEFAULT ''
);
CREATE INDEX IX_LostItems_StudentId ON LostItems(StudentId);

CREATE TABLE Problems (
    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
    Title    TEXT NOT NULL,
    Solution TEXT NOT NULL,
    Category TEXT NOT NULL,
    IsSample INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE Meals (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    DayOfWeek INTEGER NOT NULL UNIQUE CHECK (DayOfWeek BETWEEN 0 AND 6),
    Soup      TEXT NOT NULL DEFAULT '',
    MainDish  TEXT NOT NULL DEFAULT '',
    SideDish  TEXT NOT NULL DEFAULT '',
    Dessert   TEXT NOT NULL DEFAULT '',
    IsSample  INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE Buildings (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT NOT NULL,
    Category    TEXT NOT NULL,
    Description TEXT NOT NULL DEFAULT '',
    MapQuery    TEXT NOT NULL DEFAULT '',
    IsSample    INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE TransportRoutes (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Name         TEXT NOT NULL,
    OperatorName TEXT NOT NULL DEFAULT '',
    Stops        TEXT NOT NULL DEFAULT '',
    Times        TEXT NOT NULL DEFAULT '',
    Notes        TEXT NOT NULL DEFAULT '',
    IsSample     INTEGER NOT NULL DEFAULT 0
);
";
    }
}
