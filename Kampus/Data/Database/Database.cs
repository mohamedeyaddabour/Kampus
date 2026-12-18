#nullable disable
using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Kampus
{
    // The single place that knows where the database file is and how to connect to it.
    // Everything else calls Database.Open() and never builds a connection string itself.
    public static class Database
    {
        private static readonly object Sync = new object();
        private static string connectionString;
        private static bool initialized;

        public static string FilePath { get; private set; }

        // %LocalAppData%\Kampus\kampus.db
        public static string DefaultPath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Kampus", "kampus.db");
        }

        // Creates the file, the tables and the starting data when they are missing.
        // Safe to call many times. Pass a path only for tests.
        public static void Initialize(string filePath = null)
        {
            lock (Sync)
            {
                initialized = false;
                FilePath = filePath ?? DefaultPath();

                string folder = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);

                connectionString = "Data Source=" + FilePath + ";Pooling=False;Foreign Keys=True";

                using (SqliteConnection connection = OpenRaw())
                {
                    Schema.Apply(connection);
                    Seeder.Run(connection);
                }

                initialized = true;
            }
        }

        // A new open connection with foreign keys switched on. The caller disposes it.
        public static SqliteConnection Open()
        {
            if (!initialized) Initialize(FilePath);
            return OpenRaw();
        }

        private static SqliteConnection OpenRaw()
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            // SQLite ignores foreign keys unless this is set on every connection
            using (SqliteCommand pragma = connection.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }

            return connection;
        }
    }
}
