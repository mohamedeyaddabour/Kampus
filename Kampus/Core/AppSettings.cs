using System;
using System.Collections.Generic;
using System.IO;

namespace Kampus
{
    // The student's own settings. Saved to %AppData%\Kampus\settings.ini.
    // The database team can replace Load and Save with database calls.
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

        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Kampus");
        private static readonly string FilePath = Path.Combine(FolderPath, "settings.ini");

        public static string DisplayName { get; set; } = "Student Name";
        public static string Email { get; set; } = "student@campus.edu";
        public static string StudentNumber { get; set; } = "";
        public static string Department { get; set; } = "";
        public static string Year { get; set; } = "";
        public static string Interests { get; set; } = "";
        public static string NewPosts { get; set; } = NewPostsAll;
        public static bool NotifyReplies { get; set; } = true;
        public static bool NotifyClasses { get; set; } = true;
        public static bool NotifyEvents { get; set; } = true;
        public static bool NotifyCafeteria { get; set; } = false;
        public static bool ShowProfile { get; set; } = true;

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

        public static void Load()
        {
            if (!File.Exists(FilePath)) return;

            try
            {
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    int equals = line.IndexOf('=');
                    if (equals <= 0) continue;

                    string key = line.Substring(0, equals).Trim();
                    string value = line.Substring(equals + 1).Trim();

                    switch (key)
                    {
                        case "DisplayName": if (value.Length > 0) DisplayName = value; break;
                        case "Email": if (value.Length > 0) Email = value; break;
                        case "StudentNumber": StudentNumber = value; break;
                        case "Department": Department = value; break;
                        case "Year": Year = value; break;
                        case "Interests": Interests = value; break;
                        case "NewPosts":
                            if (value == NewPostsOff || value == NewPostsAll || value == NewPostsDepartment)
                                NewPosts = value;
                            break;
                        case "NotifyReplies": NotifyReplies = value == "1"; break;
                        case "NotifyClasses": NotifyClasses = value == "1"; break;
                        case "NotifyEvents": NotifyEvents = value == "1"; break;
                        case "NotifyCafeteria": NotifyCafeteria = value == "1"; break;
                        case "ShowProfile": ShowProfile = value == "1"; break;
                    }
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        public static bool Save()
        {
            try
            {
                Directory.CreateDirectory(FolderPath);
                File.WriteAllLines(FilePath, new[]
                {
                    "DisplayName=" + DisplayName,
                    "Email=" + Email,
                    "StudentNumber=" + StudentNumber,
                    "Department=" + Department,
                    "Year=" + Year,
                    "Interests=" + Interests,
                    "NewPosts=" + NewPosts,
                    "NotifyReplies=" + Flag(NotifyReplies),
                    "NotifyClasses=" + Flag(NotifyClasses),
                    "NotifyEvents=" + Flag(NotifyEvents),
                    "NotifyCafeteria=" + Flag(NotifyCafeteria),
                    "ShowProfile=" + Flag(ShowProfile)
                });
                return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        private static string Flag(bool value)
        {
            return value ? "1" : "0";
        }
    }
}
