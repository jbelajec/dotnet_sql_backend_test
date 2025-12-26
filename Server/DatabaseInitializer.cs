using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace Server
{
    public static class DatabaseInitializer
    {
        private const string ConnectionString = "Data Source=characters.db";

        public static void Init()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText =
            """
            CREATE TABLE IF NOT EXISTS characters (
                id INTEGER PRIMARY KEY,
                title TEXT NOT NULL,
                desc TEXT NOT NULL
            );
            """;

            cmd.ExecuteNonQuery();
        }
    }
}
