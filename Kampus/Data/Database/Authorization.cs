#nullable disable
using System;
using Microsoft.Data.Sqlite;

namespace Kampus
{
    // Raised when the signed-in student is not allowed to do something (for example change shared data).
    public class PermissionException : DataAccessException
    {
        public PermissionException(string message) : base(message) { }
    }

    // Role checks against the database. The role is read from the Students table every time, inside the
    // same transaction as the change, so a changed or forged client-side flag can never grant access.
    public static class Authorization
    {
        public static bool IsAdmin(SqliteConnection connection, SqliteTransaction transaction)
        {
            if (!Session.IsSignedIn) return false;

            using (SqliteCommand command = Sql.Command(connection, transaction,
                "SELECT COUNT(*) FROM Students WHERE Id = @id AND IsAdmin = 1"))
            {
                Sql.Param(command, "@id", Session.CurrentStudentId);
                return Convert.ToInt64(command.ExecuteScalar()) > 0;
            }
        }

        public static void RequireAdmin(SqliteConnection connection, SqliteTransaction transaction, string message)
        {
            Session.RequireStudentId();   // "Please sign in first."
            if (!IsAdmin(connection, transaction)) throw new PermissionException(message);
        }
    }

    // Implemented by repositories whose data only administrators may change.
    // The interface uses it to hide the Add/Edit/Delete buttons from regular students.
    public interface IWriteProtected
    {
        bool WritesNeedAdmin { get; }
    }
}
