#nullable disable
using System;
using System.IO;
using System.Net.Mail;
using Microsoft.Data.Sqlite;

namespace Kampus
{
    public sealed class AuthResult
    {
        public bool Success { get; private set; }
        public string Error { get; private set; }
        public Student Student { get; private set; }

        public static AuthResult Ok(Student student = null)
        {
            return new AuthResult { Success = true, Student = student, Error = "" };
        }

        public static AuthResult Fail(string error)
        {
            return new AuthResult { Success = false, Error = error };
        }
    }

    // Registration and login against the Students table. These methods do not throw for normal
    // problems (bad input, wrong password, duplicates, database errors): they return a message instead.
    public static class AuthService
    {
        public const int MinPasswordLength = 8;
        public const int MaxPasswordLength = 128;

        // Department and year shown for administrator accounts
        public const string AdminDepartment = "Administration";
        public const string AdminYear = "Staff";

        private const string InvalidLogin = "The email or password is not correct.";

        // A real hash used to spend the same time when the email does not exist
        private static readonly string DummyHash = PasswordHasher.Hash("not-a-real-password");

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            string trimmed = email.Trim();
            if (trimmed.Length > 254) return false;

            try
            {
                MailAddress address = new MailAddress(trimmed);
                return address.Address == trimmed && address.Host.Contains(".");
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static AuthResult Register(string fullName, string studentNumber, string email,
            string department, string year, string password)
        {
            fullName = (fullName ?? "").Trim();
            studentNumber = (studentNumber ?? "").Trim();
            email = (email ?? "").Trim();
            department = (department ?? "").Trim();
            year = (year ?? "").Trim();

            if (fullName.Length == 0 || studentNumber.Length == 0 || email.Length == 0 ||
                department.Length == 0 || year.Length == 0 || string.IsNullOrEmpty(password))
                return AuthResult.Fail("Please complete all registration fields.");
            if (fullName.Length > 100) return AuthResult.Fail("The full name is too long.");
            if (studentNumber.Length > 30) return AuthResult.Fail("The student number is too long.");
            if (!IsValidEmail(email)) return AuthResult.Fail("Please enter a valid student email address.");
            string passwordProblem = ValidatePassword(password);
            if (passwordProblem != null) return AuthResult.Fail(passwordProblem);

            try
            {
                using (SqliteConnection connection = Database.Open())
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    if (Exists(connection, transaction, "Email", email))
                        return AuthResult.Fail("An account with this email address already exists.");
                    if (Exists(connection, transaction, "StudentNumber", studentNumber))
                        return AuthResult.Fail("An account with this student number already exists.");

                    DateTime now = DateTime.Now;
                    int id;
                    using (SqliteCommand insert = Sql.Command(connection, transaction,
                        "INSERT INTO Students (FullName, StudentNumber, Email, Department, Year, PasswordHash, CreatedAt) " +
                        "VALUES (@name, @number, @email, @department, @year, @hash, @created)"))
                    {
                        Sql.Param(insert, "@name", fullName);
                        Sql.Param(insert, "@number", studentNumber);
                        Sql.Param(insert, "@email", email);
                        Sql.Param(insert, "@department", department);
                        Sql.Param(insert, "@year", year);
                        Sql.Param(insert, "@hash", PasswordHasher.Hash(password));
                        Sql.Param(insert, "@created", Sql.ToDb(now));
                        insert.ExecuteNonQuery();
                    }
                    id = (int)Sql.ScalarLong(connection, transaction, "SELECT last_insert_rowid();");

                    // The student's settings start with the database defaults
                    using (SqliteCommand settings = Sql.Command(connection, transaction,
                        "INSERT INTO StudentSettings (StudentId) VALUES (@id)"))
                    {
                        Sql.Param(settings, "@id", id);
                        settings.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    return AuthResult.Ok(new Student
                    {
                        Id = id, FullName = fullName, StudentNumber = studentNumber, Email = email,
                        Department = department, Year = year, CreatedAt = now
                    });
                }
            }
            catch (SqliteException ex)
            {
                if (ex.SqliteErrorCode == 19 && (ex.Message ?? "").Contains("UNIQUE"))
                    return AuthResult.Fail("An account with this email address or student number already exists.");
                return AuthResult.Fail("The account could not be created: " + ex.Message);
            }
            catch (IOException ex)
            {
                return AuthResult.Fail("The database file could not be used: " + ex.Message);
            }
        }

        // Checks the password and, if it is right, signs the student in (starts the Session)
        public static AuthResult Login(string email, string password)
        {
            email = (email ?? "").Trim();
            if (email.Length == 0 || string.IsNullOrEmpty(password))
                return AuthResult.Fail("Please enter both your student email and password.");

            try
            {
                Student student = null;
                string hash = null;

                using (SqliteConnection connection = Database.Open())
                using (SqliteCommand command = Sql.Command(connection, null,
                    "SELECT Id, FullName, StudentNumber, Email, Department, Year, IsAdmin, PasswordHash, CreatedAt " +
                    "FROM Students WHERE Email = @email"))
                {
                    Sql.Param(command, "@email", email);
                    using (SqliteDataReader r = command.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            hash = Sql.Str(r, "PasswordHash");
                            student = new Student
                            {
                                Id = Sql.Int(r, "Id"),
                                FullName = Sql.Str(r, "FullName"),
                                StudentNumber = Sql.Str(r, "StudentNumber"),
                                Email = Sql.Str(r, "Email"),
                                Department = Sql.Str(r, "Department"),
                                Year = Sql.Str(r, "Year"),
                                IsAdmin = Sql.Bool(r, "IsAdmin"),
                                CreatedAt = Sql.Date(r, "CreatedAt")
                            };
                        }
                    }
                }

                if (student == null)
                {
                    PasswordHasher.Verify(password, DummyHash);   // same work as a real check
                    return AuthResult.Fail(InvalidLogin);
                }

                if (!PasswordHasher.Verify(password, hash)) return AuthResult.Fail(InvalidLogin);

                Session.Start(student.Id, student.IsAdmin);
                return AuthResult.Ok(student);
            }
            catch (SqliteException ex)
            {
                return AuthResult.Fail("The database could not be used: " + ex.Message);
            }
            catch (IOException ex)
            {
                return AuthResult.Fail("The database file could not be used: " + ex.Message);
            }
        }

        // The rules for any new password (registration, change password, administrator setup).
        // Returns null when the password is acceptable, otherwise the message to show.
        public static string ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength)
                return "Your password must contain at least " + MinPasswordLength + " characters.";
            if (password.Length > MaxPasswordLength)
                return "Your password must not be longer than " + MaxPasswordLength + " characters.";
            if (string.IsNullOrWhiteSpace(password))
                return "Your password cannot consist only of spaces.";
            return null;
        }

        // Changes the password of the signed-in account (and only that account). The current password is
        // checked first; the new one is stored as a fresh PBKDF2 hash. The session stays signed in.
        public static AuthResult ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            if (!Session.IsSignedIn) return AuthResult.Fail("Please sign in first.");
            if (string.IsNullOrEmpty(currentPassword)) return AuthResult.Fail("Please enter your current password.");

            string problem = ValidatePassword(newPassword);
            if (problem != null) return AuthResult.Fail(problem);
            if (newPassword != confirmPassword) return AuthResult.Fail("The new password and the confirmation do not match.");
            if (newPassword == currentPassword) return AuthResult.Fail("The new password must be different from your current password.");

            try
            {
                using (SqliteConnection connection = Database.Open())
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    string oldHash = null;
                    using (SqliteCommand read = Sql.Command(connection, transaction, "SELECT PasswordHash FROM Students WHERE Id = @id"))
                    {
                        Sql.Param(read, "@id", Session.CurrentStudentId);
                        object value = read.ExecuteScalar();
                        if (value != null && !(value is DBNull)) oldHash = Convert.ToString(value);
                    }

                    if (oldHash == null) return AuthResult.Fail("Your account could not be found.");
                    if (!PasswordHasher.Verify(currentPassword, oldHash)) return AuthResult.Fail("Your current password is not correct.");

                    int rows;
                    using (SqliteCommand update = Sql.Command(connection, transaction,
                        "UPDATE Students SET PasswordHash = @new WHERE Id = @id AND PasswordHash = @old"))
                    {
                        Sql.Param(update, "@new", PasswordHasher.Hash(newPassword));
                        Sql.Param(update, "@id", Session.CurrentStudentId);
                        Sql.Param(update, "@old", oldHash);
                        rows = update.ExecuteNonQuery();
                    }

                    if (rows == 0) return AuthResult.Fail("Your password was changed somewhere else a moment ago. Please try again.");

                    transaction.Commit();
                    return AuthResult.Ok();
                }
            }
            catch (SqliteException ex)
            {
                return AuthResult.Fail("The password could not be changed: " + ex.Message);
            }
            catch (IOException ex)
            {
                return AuthResult.Fail("The database file could not be used: " + ex.Message);
            }
        }

        // ---- Administrator account ----

        public static bool AdminExists()
        {
            using (SqliteConnection connection = Database.Open())
            {
                return Sql.ScalarLong(connection, null, "SELECT COUNT(*) FROM Students WHERE IsAdmin = 1") > 0;
            }
        }

        // Creates the very first administrator. It works only while no administrator exists, so it cannot be
        // used to add admins later, and there is no screen or setting that turns a student into an admin.
        // The password is chosen by whoever sets the application up (nothing is hard-coded) and is stored hashed.
        public static AuthResult CreateInitialAdmin(string fullName, string email, string password)
        {
            fullName = (fullName ?? "").Trim();
            email = (email ?? "").Trim();

            if (fullName.Length == 0 || email.Length == 0 || string.IsNullOrEmpty(password))
                return AuthResult.Fail("Please complete all fields.");
            if (fullName.Length > 100) return AuthResult.Fail("The full name is too long.");
            if (!IsValidEmail(email)) return AuthResult.Fail("Please enter a valid email address.");
            string passwordProblem = ValidatePassword(password);
            if (passwordProblem != null) return AuthResult.Fail(passwordProblem);

            try
            {
                using (SqliteConnection connection = Database.Open())
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    if (Sql.ScalarLong(connection, transaction, "SELECT COUNT(*) FROM Students WHERE IsAdmin = 1") > 0)
                        return AuthResult.Fail("An administrator account already exists.");
                    if (Exists(connection, transaction, "Email", email))
                        return AuthResult.Fail("An account with this email address already exists.");

                    // Students need a unique number; take the first free ADMIN-001, ADMIN-002 ...
                    string number = null;
                    for (int i = 1; i < 1000 && number == null; i++)
                    {
                        string candidate = "ADMIN-" + i.ToString("000");
                        if (!Exists(connection, transaction, "StudentNumber", candidate)) number = candidate;
                    }
                    if (number == null) return AuthResult.Fail("No free administrator number was found.");

                    DateTime now = DateTime.Now;
                    int id;
                    using (SqliteCommand insert = Sql.Command(connection, transaction,
                        "INSERT INTO Students (FullName, StudentNumber, Email, Department, Year, IsAdmin, PasswordHash, CreatedAt) " +
                        "VALUES (@name, @number, @email, @department, @year, 1, @hash, @created)"))
                    {
                        Sql.Param(insert, "@name", fullName);
                        Sql.Param(insert, "@number", number);
                        Sql.Param(insert, "@email", email);
                        Sql.Param(insert, "@department", AdminDepartment);
                        Sql.Param(insert, "@year", AdminYear);
                        Sql.Param(insert, "@hash", PasswordHasher.Hash(password));
                        Sql.Param(insert, "@created", Sql.ToDb(now));
                        insert.ExecuteNonQuery();
                    }
                    id = (int)Sql.ScalarLong(connection, transaction, "SELECT last_insert_rowid();");

                    using (SqliteCommand settings = Sql.Command(connection, transaction,
                        "INSERT INTO StudentSettings (StudentId) VALUES (@id)"))
                    {
                        Sql.Param(settings, "@id", id);
                        settings.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    return AuthResult.Ok(new Student
                    {
                        Id = id, FullName = fullName, StudentNumber = number, Email = email,
                        Department = AdminDepartment, Year = AdminYear, IsAdmin = true, CreatedAt = now
                    });
                }
            }
            catch (SqliteException ex)
            {
                if (ex.SqliteErrorCode == 19 && (ex.Message ?? "").Contains("UNIQUE"))
                    return AuthResult.Fail("An account with this email address already exists.");
                return AuthResult.Fail("The administrator account could not be created: " + ex.Message);
            }
            catch (IOException ex)
            {
                return AuthResult.Fail("The database file could not be used: " + ex.Message);
            }
        }

        private static bool Exists(SqliteConnection connection, SqliteTransaction transaction, string column, string value)
        {
            using (SqliteCommand command = Sql.Command(connection, transaction,
                "SELECT COUNT(*) FROM Students WHERE " + column + " = @value"))
            {
                Sql.Param(command, "@value", value);
                return Convert.ToInt64(command.ExecuteScalar()) > 0;
            }
        }
    }
}
