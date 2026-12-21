using System;
using Microsoft.Data.Sqlite;

namespace Kampus
{
    // Puts the Karabük starting data from KbuData.cs into an empty database, exactly once.
    // A flag in the Meta table remembers that it was done, so restarting never creates duplicates
    // and a record that a student deletes does not come back. Rows are marked IsSample = 1.
    public static class Seeder
    {
        private const string SeedFlag = "seed_v1";

        public static void Run(SqliteConnection connection)
        {
            using (SqliteTransaction transaction = connection.BeginTransaction())
            {
                if (Sql.ScalarLong(connection, transaction, "SELECT COUNT(*) FROM Meta WHERE Name = '" + SeedFlag + "'") > 0)
                    return;

                PostRepository posts = new PostRepository();
                foreach (Post item in KbuData.SamplePosts()) posts.InsertSample(connection, transaction, item);

                ProblemRepository problems = new ProblemRepository();
                foreach (Problem item in KbuData.Problems()) problems.InsertSample(connection, transaction, item);

                AnnouncementRepository announcements = new AnnouncementRepository();
                foreach (Announcement item in KbuData.Announcements()) announcements.InsertSample(connection, transaction, item);

                BuildingRepository buildings = new BuildingRepository();
                foreach (Building item in KbuData.Buildings()) buildings.InsertSample(connection, transaction, item);

                MealRepository meals = new MealRepository();
                foreach (MealDay item in KbuData.Meals()) meals.InsertSample(connection, transaction, item);

                RouteRepository routes = new RouteRepository();
                foreach (TransportRoute item in KbuData.Routes()) routes.InsertSample(connection, transaction, item);

                using (SqliteCommand mark = Sql.Command(connection, transaction,
                    "INSERT INTO Meta (Name, Value) VALUES (@name, @value)"))
                {
                    Sql.Param(mark, "@name", SeedFlag);
                    Sql.Param(mark, "@value", Sql.ToDb(DateTime.Now));
                    mark.ExecuteNonQuery();
                }

                transaction.Commit();
            }
        }
    }
}
