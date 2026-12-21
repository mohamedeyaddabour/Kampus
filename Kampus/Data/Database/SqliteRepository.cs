#nullable disable
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace Kampus
{
    // Who may see and change the rows of a table
    public enum OwnerMode
    {
        Shared,     // everyone reads and writes (cafeteria, announcements, buildings ...)
        Protected,  // everyone reads, only the creator changes or deletes (posts, lost & found)
        Private     // only the owner sees and changes the rows (class schedule, library bookings)
    }

    // The database version of IRepository<T>. A concrete repository only lists its table and columns
    // and converts a row to an object and back; SQL, transactions, ownership and errors are handled here.
    public abstract class SqliteRepository<T> : IRepository<T>, IWriteProtected where T : class, IEntity
    {
        protected abstract string Table { get; }

        // Every column except Id, the owner column and IsSample
        protected abstract string[] Columns { get; }

        // Add a parameter named @Column for each entry in Columns
        protected abstract void Bind(SqliteCommand command, T item);

        protected abstract T Map(SqliteDataReader reader);

        protected virtual void Validate(T item) { }

        protected virtual OwnerMode Ownership { get { return OwnerMode.Shared; } }
        protected virtual string OwnerColumn { get { return "StudentId"; } }
        protected virtual void SetOwner(T item, int studentId) { }
        protected virtual bool HasSampleFlag { get { return false; } }

        // True for shared campus data: everyone reads it, only administrators add, change or delete it
        protected virtual bool AdminOnlyWrites { get { return false; } }

        // True where an administrator may also delete other students' records (moderation)
        protected virtual bool AdminMayDeleteAny { get { return false; } }

        protected virtual string AdminOnlyMessage { get { return "Only administrators can add, change or delete this information."; } }

        public bool WritesNeedAdmin { get { return AdminOnlyWrites; } }

        protected virtual string NotOwnerMessage { get { return "This record does not belong to your account."; } }
        protected virtual string DuplicateMessage { get { return "A record with the same values already exists."; } }

        // Hooks for repositories that own child rows (posts and their replies)
        protected virtual void AfterLoad(SqliteConnection connection, IList<T> items) { }
        protected virtual void AfterAdd(SqliteConnection connection, SqliteTransaction transaction, T item) { }

        protected virtual void AfterUpdate(SqliteConnection connection, SqliteTransaction transaction, T item, int rowsChanged)
        {
            if (rowsChanged == 0 && Ownership != OwnerMode.Shared)
                throw new InvalidOperationException(NotOwnerMessage);
        }

        private bool Owned { get { return Ownership != OwnerMode.Shared; } }

        private string SelectList
        {
            get
            {
                string list = "Id, " + string.Join(", ", Columns);
                return Owned ? list + ", " + OwnerColumn : list;
            }
        }

        // ---------- IRepository<T> ----------

        public IList<T> GetAll()
        {
            if (Ownership == OwnerMode.Private && !Session.IsSignedIn) return new List<T>();

            return Guard(() =>
            {
                using (SqliteConnection connection = Database.Open())
                {
                    string sql = "SELECT " + SelectList + " FROM " + Table;
                    if (Ownership == OwnerMode.Private) sql += " WHERE " + OwnerColumn + " = @owner";
                    sql += " ORDER BY Id";

                    List<T> list = new List<T>();
                    using (SqliteCommand command = Sql.Command(connection, null, sql))
                    {
                        if (Ownership == OwnerMode.Private) Sql.Param(command, "@owner", Session.CurrentStudentId);
                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read()) list.Add(Map(reader));
                        }
                    }

                    AfterLoad(connection, list);
                    return (IList<T>)list;
                }
            });
        }

        public T GetById(int id)
        {
            if (Ownership == OwnerMode.Private && !Session.IsSignedIn) return null;

            return Guard(() =>
            {
                using (SqliteConnection connection = Database.Open())
                {
                    string sql = "SELECT " + SelectList + " FROM " + Table + " WHERE Id = @id";
                    if (Ownership == OwnerMode.Private) sql += " AND " + OwnerColumn + " = @owner";

                    List<T> list = new List<T>();
                    using (SqliteCommand command = Sql.Command(connection, null, sql))
                    {
                        Sql.Param(command, "@id", id);
                        if (Ownership == OwnerMode.Private) Sql.Param(command, "@owner", Session.CurrentStudentId);
                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read()) list.Add(Map(reader));
                        }
                    }

                    if (list.Count == 0) return null;
                    AfterLoad(connection, list);
                    return list[0];
                }
            });
        }

        public void Add(T item)
        {
            int owner = Owned ? Session.RequireStudentId() : 0;

            Guard(() =>
            {
                using (SqliteConnection connection = Database.Open())
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    RequireWritePermission(connection, transaction);
                    Validate(item);

                    int id = Insert(connection, transaction, item, owner, false);
                    item.Id = id;
                    try
                    {
                        if (Owned) SetOwner(item, owner);
                        AfterAdd(connection, transaction, item);
                        transaction.Commit();
                    }
                    catch
                    {
                        item.Id = 0;
                        throw;
                    }
                }
            });
        }

        public void Update(T item)
        {
            int owner = Owned ? Session.RequireStudentId() : 0;

            Guard(() =>
            {
                using (SqliteConnection connection = Database.Open())
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    RequireWritePermission(connection, transaction);
                    Validate(item);

                    StringBuilder sql = new StringBuilder("UPDATE " + Table + " SET ");
                    for (int i = 0; i < Columns.Length; i++)
                    {
                        if (i > 0) sql.Append(", ");
                        sql.Append(Columns[i] + " = @" + Columns[i]);
                    }
                    sql.Append(" WHERE Id = @id");
                    if (Owned) sql.Append(" AND " + OwnerColumn + " = @owner");

                    int rows;
                    using (SqliteCommand command = Sql.Command(connection, transaction, sql.ToString()))
                    {
                        Bind(command, item);
                        Sql.Param(command, "@id", item.Id);
                        if (Owned) Sql.Param(command, "@owner", owner);
                        rows = command.ExecuteNonQuery();
                    }

                    AfterUpdate(connection, transaction, item, rows);
                    transaction.Commit();
                }
            });
        }

        public void Delete(int id)
        {
            int owner = Owned ? Session.RequireStudentId() : 0;

            Guard(() =>
            {
                using (SqliteConnection connection = Database.Open())
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    RequireWritePermission(connection, transaction);

                    // An administrator may remove any student's post or report (moderation)
                    bool ownerOnly = Owned && !(AdminMayDeleteAny && Authorization.IsAdmin(connection, transaction));

                    string sql = "DELETE FROM " + Table + " WHERE Id = @id";
                    if (ownerOnly) sql += " AND " + OwnerColumn + " = @owner";

                    int rows;
                    using (SqliteCommand command = Sql.Command(connection, transaction, sql))
                    {
                        Sql.Param(command, "@id", id);
                        if (ownerOnly) Sql.Param(command, "@owner", owner);
                        rows = command.ExecuteNonQuery();
                    }

                    if (rows == 0 && Owned) throw new InvalidOperationException(NotOwnerMessage);
                    transaction.Commit();
                }
            });
        }

        // ---------- used by the seeder ----------

        // Inserts a starting-data row (IsSample = 1, no owner)
        internal void InsertSample(SqliteConnection connection, SqliteTransaction transaction, T item)
        {
            Validate(item);
            Insert(connection, transaction, item, 0, true);
        }

        // ---------- helpers ----------

        private int Insert(SqliteConnection connection, SqliteTransaction transaction, T item, int owner, bool sample)
        {
            List<string> names = new List<string>(Columns);
            if (Owned) names.Add(OwnerColumn);
            if (sample && HasSampleFlag) names.Add("IsSample");

            StringBuilder sql = new StringBuilder("INSERT INTO " + Table + " (" + string.Join(", ", names) + ") VALUES (");
            for (int i = 0; i < names.Count; i++)
            {
                if (i > 0) sql.Append(", ");
                sql.Append("@" + names[i]);
            }
            sql.Append(")");

            using (SqliteCommand command = Sql.Command(connection, transaction, sql.ToString()))
            {
                Bind(command, item);
                if (Owned) Sql.Param(command, "@" + OwnerColumn, Sql.OrNull(owner));
                if (sample && HasSampleFlag) Sql.Param(command, "@IsSample", 1);
                command.ExecuteNonQuery();
            }

            return (int)Sql.ScalarLong(connection, transaction, "SELECT last_insert_rowid();");
        }

        // Shared campus data: checked against the database inside the transaction, before anything is read or changed
        private void RequireWritePermission(SqliteConnection connection, SqliteTransaction transaction)
        {
            if (AdminOnlyWrites) Authorization.RequireAdmin(connection, transaction, AdminOnlyMessage);
        }

        protected void Guard(Action action)
        {
            try { action(); }
            catch (SqliteException ex) { throw Translate(ex); }
        }

        protected TResult Guard<TResult>(Func<TResult> action)
        {
            try { return action(); }
            catch (SqliteException ex) { throw Translate(ex); }
        }

        private Exception Translate(SqliteException ex)
        {
            if (ex.SqliteErrorCode == 19) // constraint violation
            {
                string message = ex.Message ?? "";
                if (message.Contains("UNIQUE")) return new DataAccessException(DuplicateMessage, ex);
                if (message.Contains("FOREIGN KEY")) return new DataAccessException("This record is linked to other data and cannot be changed.", ex);
                return new DataAccessException("Some of the values are not valid.", ex);
            }

            return new DataAccessException("The database could not be used: " + ex.Message, ex);
        }
    }
}
