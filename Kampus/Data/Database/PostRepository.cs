#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;

namespace Kampus
{
    // Posts and their replies. Everyone can read posts and add replies;
    // only the author can edit or delete a post. Deleting a post deletes its replies (foreign key).
    public class PostRepository : SqliteRepository<Post>
    {
        protected override string Table { get { return "Posts"; } }
        protected override string[] Columns { get { return new[] { "Title", "Body", "Category", "Department", "Author", "CreatedAt" }; } }
        protected override OwnerMode Ownership { get { return OwnerMode.Protected; } }
        protected override bool HasSampleFlag { get { return true; } }
        protected override bool AdminMayDeleteAny { get { return true; } }
        protected override string NotOwnerMessage { get { return "You can only edit or delete your own posts."; } }
        protected override void SetOwner(Post item, int studentId) { item.StudentId = studentId; }

        protected override void Validate(Post item)
        {
            Check.Required(item.Title, "The title");
            Check.Required(item.Body, "The message");
            Check.Required(item.Category, "The category");
            Check.Required(item.Department, "The department");
            Check.Required(item.Author, "The author");
            Check.MaxLength(item.Title, 200, "The title");
        }

        protected override void Bind(SqliteCommand c, Post p)
        {
            Sql.Param(c, "@Title", p.Title.Trim());
            Sql.Param(c, "@Body", p.Body);
            Sql.Param(c, "@Category", p.Category);
            Sql.Param(c, "@Department", p.Department);
            Sql.Param(c, "@Author", p.Author);
            Sql.Param(c, "@CreatedAt", Sql.ToDb(p.CreatedAt));
        }

        protected override Post Map(SqliteDataReader r)
        {
            return new Post
            {
                Id = Sql.Int(r, "Id"),
                Title = Sql.Str(r, "Title"),
                Body = Sql.Str(r, "Body"),
                Category = Sql.Str(r, "Category"),
                Department = Sql.Str(r, "Department"),
                Author = Sql.Str(r, "Author"),
                StudentId = Sql.Int(r, "StudentId"),
                CreatedAt = Sql.Date(r, "CreatedAt")
            };
        }

        // One query loads the replies of all the posts that were read
        protected override void AfterLoad(SqliteConnection connection, IList<Post> posts)
        {
            if (posts.Count == 0) return;

            Dictionary<int, Post> byId = posts.ToDictionary(p => p.Id);
            List<string> names = new List<string>();
            for (int i = 0; i < posts.Count; i++) names.Add("@p" + i);

            using (SqliteCommand command = Sql.Command(connection, null,
                "SELECT Id, PostId, StudentId, Author, Body, CreatedAt FROM Replies " +
                "WHERE PostId IN (" + string.Join(", ", names) + ") ORDER BY CreatedAt, Id"))
            {
                for (int i = 0; i < posts.Count; i++) Sql.Param(command, names[i], posts[i].Id);

                using (SqliteDataReader r = command.ExecuteReader())
                {
                    while (r.Read())
                    {
                        byId[Sql.Int(r, "PostId")].Replies.Add(new Reply
                        {
                            Id = Sql.Int(r, "Id"),
                            StudentId = Sql.Int(r, "StudentId"),
                            Author = Sql.Str(r, "Author"),
                            Body = Sql.Str(r, "Body"),
                            CreatedAt = Sql.Date(r, "CreatedAt")
                        });
                    }
                }
            }
        }

        protected override void AfterAdd(SqliteConnection connection, SqliteTransaction transaction, Post post)
        {
            SaveNewReplies(connection, transaction, post);
        }

        // Any student may add replies to any post. The post's own fields change only for its author
        // (the UPDATE in the base class is limited to the author's rows, so rowsChanged is 0 for others).
        protected override void AfterUpdate(SqliteConnection connection, SqliteTransaction transaction, Post post, int rowsChanged)
        {
            if (rowsChanged == 0 && !Exists(connection, transaction, post.Id))
                throw new InvalidOperationException("This post no longer exists.");

            SaveNewReplies(connection, transaction, post);
        }

        private static bool Exists(SqliteConnection connection, SqliteTransaction transaction, int postId)
        {
            using (SqliteCommand command = Sql.Command(connection, transaction, "SELECT COUNT(*) FROM Posts WHERE Id = @id"))
            {
                Sql.Param(command, "@id", postId);
                return Convert.ToInt64(command.ExecuteScalar()) > 0;
            }
        }

        private static void SaveNewReplies(SqliteConnection connection, SqliteTransaction transaction, Post post)
        {
            foreach (Reply reply in post.Replies.Where(x => x.Id == 0).ToList())
            {
                Check.Required(reply.Body, "The reply");
                Check.Required(reply.Author, "The author");

                int studentId = Session.RequireStudentId();
                using (SqliteCommand command = Sql.Command(connection, transaction,
                    "INSERT INTO Replies (PostId, StudentId, Author, Body, CreatedAt) VALUES (@post, @student, @author, @body, @created)"))
                {
                    Sql.Param(command, "@post", post.Id);
                    Sql.Param(command, "@student", studentId);
                    Sql.Param(command, "@author", reply.Author);
                    Sql.Param(command, "@body", reply.Body);
                    Sql.Param(command, "@created", Sql.ToDb(reply.CreatedAt));
                    command.ExecuteNonQuery();
                }

                reply.Id = (int)Sql.ScalarLong(connection, transaction, "SELECT last_insert_rowid();");
                reply.StudentId = studentId;
            }
        }
    }
}
