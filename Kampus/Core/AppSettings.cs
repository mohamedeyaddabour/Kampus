#nullable disable
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace Kampus
{
    // The signed-in student's profile and preferences, kept in memory for the pages to read.
    // Load() fills them from the Students and StudentSettings tables for the current Session;
    // Save() writes them back. The settings belong to the student's account (StudentId).
    public static class AppSettings
    {
        public static string[] Departments
        {
            get { return KbuData.Faculties; }
        }

        public static readonly string[] Years =
        {
            "1st year", "2nd year", "3rd year", "4th year", "Graduate"
        };

        public static readonly string[] InterestOptions =
        {
            "Programming", "Mathematics", "Electronics", "Sports",
            "Arts and culture", "Internships and careers", "Student events"
        };

        public const string NewPostsOff = "off";
        public const string NewPostsAll = "all";
        public const string NewPostsDepartment = "department";

        public static string DisplayName { get; set; } = "Student Name";
        public static string Email { get; set; } = "student@campus.edu";
        public static string StudentNumber { get; set; } = "";
        public static string Department { get; set; } = "";
        public static string Year { get; set; } = "";
        // Read from the database on Load(). Save() never writes it, so the app cannot promote anyone.
        public static bool IsAdmin { get; private set; } = false;
        public static string Interests { get; set; } = "";
        public static string NewPosts { get; set; } = NewPostsAll;
        public static bool NotifyReplies { get; set; } = true;
        public static bool NotifyClasses { get; set; } = true;
        public static bool NotifyEvents { get; set; } = true;
        public static bool NotifyCafeteria { get; set; } = false;
        public static bool ShowProfile { get; set; } = true;

        // Why the last Save() failed, in words a student can read
        public static string LastError { get; private set; } = "";

        public static List<string> InterestList()
        {
            List<string> list = new List<string>();
            foreach (string part in Interests.Split(','))
            {
                string trimmed = part.Trim();
                if (trimmed.Length > 0) list.Add(trimmed);
            }
            return list;
        }

        // Back to the defaults (used when nobody is signed in)
        public static void Reset()
        {
            DisplayName = "Student Name";
            Email = "student@campus.edu";
            StudentNumber = "";
            Department = "";
            Year = "";
            IsAdmin = false;
            Interests = "";
            NewPosts = NewPostsAll;
            NotifyReplies = true;
            NotifyClasses = true;
            NotifyEvents = true;
            NotifyCafeteria = false;
            ShowProfile = true;
            LastError = "";
        }

        // Reads the signed-in student's profile and settings from the database
        public static bool Load()
        {
            Reset();
            if (!Session.IsSignedIn) return false;

            try
            {
                using (SqliteConnection connection = Database.Open())
                using (SqliteCommand command = Sql.Command(connection, null,
                    "SELECT s.FullName, s.StudentNumber, s.Email, s.Department, s.Year, s.IsAdmin, " +
                    "       t.Interests, t.NewPosts, t.NotifyReplies, t.NotifyClasses, t.NotifyEvents, " +
                    "       t.NotifyCafeteria, t.ShowProfile " +
                    "FROM Students s LEFT JOIN StudentSettings t ON t.StudentId = s.Id WHERE s.Id = @id"))
                {
                    Sql.Param(command, "@id", Session.CurrentStudentId);
                    using (SqliteDataReader r = command.ExecuteReader())
                    {
                        if (!r.Read()) return false;

                        DisplayName = Sql.Str(r, "FullName");
                        StudentNumber = Sql.Str(r, "StudentNumber");
                        Email = Sql.Str(r, "Email");
                        Department = Sql.Str(r, "Department");
                        Year = Sql.Str(r, "Year");
                        IsAdmin = Sql.Bool(r, "IsAdmin");

                        // A student without a settings row keeps the defaults
                        if (!Sql.IsNull(r, "NewPosts"))
                        {
                            Interests = Sql.Str(r, "Interests");
                            NewPosts = Sql.Str(r, "NewPosts");
                            NotifyReplies = Sql.Bool(r, "NotifyReplies");
                            NotifyClasses = Sql.Bool(r, "NotifyClasses");
                            NotifyEvents = Sql.Bool(r, "NotifyEvents");
                            NotifyCafeteria = Sql.Bool(r, "NotifyCafeteria");
                            ShowProfile = Sql.Bool(r, "ShowProfile");
                        }
                    }
                }
                return true;
            }
            catch (SqliteException ex)
            {
                LastError = "Your settings could not be loaded: " + ex.Message;
                return false;
            }
        }

        // Writes the profile and settings of the signed-in student in one transaction
        public static bool Save()
        {
            LastError = "";

            if (!Session.IsSignedIn)
            {
                LastError = "You are not signed in.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(DisplayName)) { LastError = "Please enter your full name."; return false; }
            if (string.IsNullOrWhiteSpace(StudentNumber)) { LastError = "Please enter your student number."; return false; }
            if (!AuthService.IsValidEmail(Email)) { LastError = "Please enter a valid email address."; return false; }
            if (NewPosts != NewPostsOff && NewPosts != NewPostsAll && NewPosts != NewPostsDepartment) NewPosts = NewPostsAll;

            try
            {
                using (SqliteConnection connection = Database.Open())
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    using (SqliteCommand profile = Sql.Command(connection, transaction,
                        "UPDATE Students SET FullName = @name, StudentNumber = @number, Email = @email, " +
                        "Department = @department, Year = @year WHERE Id = @id"))
                    {
                        Sql.Param(profile, "@name", DisplayName.Trim());
                        Sql.Param(profile, "@number", StudentNumber.Trim());
                        Sql.Param(profile, "@email", Email.Trim());
                        Sql.Param(profile, "@department", Department ?? "");
                        Sql.Param(profile, "@year", Year ?? "");
                        Sql.Param(profile, "@id", Session.CurrentStudentId);
                        profile.ExecuteNonQuery();
                    }

                    using (SqliteCommand settings = Sql.Command(connection, transaction,
                        "INSERT INTO StudentSettings (StudentId, Interests, NewPosts, NotifyReplies, NotifyClasses, " +
                        "NotifyEvents, NotifyCafeteria, ShowProfile) " +
                        "VALUES (@id, @interests, @newPosts, @replies, @classes, @events, @cafeteria, @show) " +
                        "ON CONFLICT(StudentId) DO UPDATE SET Interests = @interests, NewPosts = @newPosts, " +
                        "NotifyReplies = @replies, NotifyClasses = @classes, NotifyEvents = @events, " +
                        "NotifyCafeteria = @cafeteria, ShowProfile = @show"))
                    {
                        Sql.Param(settings, "@id", Session.CurrentStudentId);
                        Sql.Param(settings, "@interests", Interests ?? "");
                        Sql.Param(settings, "@newPosts", NewPosts);
                        Sql.Param(settings, "@replies", Sql.Flag(NotifyReplies));
                        Sql.Param(settings, "@classes", Sql.Flag(NotifyClasses));
                        Sql.Param(settings, "@events", Sql.Flag(NotifyEvents));
                        Sql.Param(settings, "@cafeteria", Sql.Flag(NotifyCafeteria));
                        Sql.Param(settings, "@show", Sql.Flag(ShowProfile));
                        settings.ExecuteNonQuery();
                    }

                    // Posts and replies keep the author's name as text, so a new name must follow
                    foreach (string table in new[] { "Posts", "Replies" })
                    {
                        using (SqliteCommand rename = Sql.Command(connection, transaction,
                            "UPDATE " + table + " SET Author = @name WHERE StudentId = @id"))
                        {
                            Sql.Param(rename, "@name", DisplayName.Trim());
                            Sql.Param(rename, "@id", Session.CurrentStudentId);
                            rename.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                return true;
            }
            catch (SqliteException ex)
            {
                string message = ex.Message ?? "";
                if (ex.SqliteErrorCode == 19 && message.Contains("Students.Email"))
                    LastError = "Another account already uses this email address.";
                else if (ex.SqliteErrorCode == 19 && message.Contains("Students.StudentNumber"))
                    LastError = "Another account already uses this student number.";
                else
                    LastError = "Your settings could not be saved: " + message;

                string reason = LastError;
                Load();                       // show what is really stored again
                LastError = reason;
                return false;
            }
        }
    }
}
