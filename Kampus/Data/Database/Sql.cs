#nullable disable
using System;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace Kampus
{
    // Small helpers shared by all repositories: building commands and converting values.
    // Dates are stored as "yyyy-MM-dd HH:mm:ss", times as "HH:mm:ss", days as 0-6, booleans as 0/1.
    public static class Sql
    {
        private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        public static SqliteCommand Command(SqliteConnection connection, SqliteTransaction transaction, string text)
        {
            SqliteCommand command = connection.CreateCommand();
            command.CommandText = text;
            command.Transaction = transaction;
            return command;
        }

        public static void Param(SqliteCommand command, string name, object value)
        {
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        // ---- writing ----

        public static string ToDb(DateTime value)
        {
            return value.ToString(DateFormat, CultureInfo.InvariantCulture);
        }

        public static string ToDb(TimeSpan value)
        {
            return value.ToString("hh\\:mm\\:ss", CultureInfo.InvariantCulture);
        }

        public static object OrNull(int id)
        {
            return id > 0 ? (object)id : DBNull.Value;
        }

        public static int Flag(bool value)
        {
            return value ? 1 : 0;
        }

        // ---- reading (by column name) ----

        public static bool IsNull(SqliteDataReader r, string column)
        {
            return r.IsDBNull(r.GetOrdinal(column));
        }

        public static string Str(SqliteDataReader r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? "" : r.GetString(i);
        }

        public static int Int(SqliteDataReader r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? 0 : (int)r.GetInt64(i);
        }

        public static bool Bool(SqliteDataReader r, string column)
        {
            return Int(r, column) != 0;
        }

        public static DateTime Date(SqliteDataReader r, string column)
        {
            string text = Str(r, column);
            return DateTime.ParseExact(text, DateFormat, CultureInfo.InvariantCulture);
        }

        public static TimeSpan Time(SqliteDataReader r, string column)
        {
            return TimeSpan.Parse(Str(r, column), CultureInfo.InvariantCulture);
        }

        public static T Enum<T>(SqliteDataReader r, string column) where T : struct
        {
            return (T)System.Enum.ToObject(typeof(T), Int(r, column));
        }

        public static long ScalarLong(SqliteConnection connection, SqliteTransaction transaction, string text)
        {
            using (SqliteCommand command = Command(connection, transaction, text))
            {
                object value = command.ExecuteScalar();
                return value == null || value is DBNull ? 0 : Convert.ToInt64(value, CultureInfo.InvariantCulture);
            }
        }
    }

    // Input checks used before anything is written
    public static class Check
    {
        public static void Required(string value, string field)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DataAccessException(field + " is required.");
        }

        public static void TimeOrder(TimeSpan start, TimeSpan end)
        {
            if (end <= start)
                throw new DataAccessException("The end time must be after the start time.");
        }

        public static void MaxLength(string value, int max, string field)
        {
            if (value != null && value.Length > max)
                throw new DataAccessException(field + " is too long (maximum " + max + " characters).");
        }
    }
}
