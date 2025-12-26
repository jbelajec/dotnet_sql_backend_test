using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;
using Shared;

namespace Server
{
    public class CharacterRepository
    {
        private const string ConnectionString = "Data Source=characters.db";

        public void Create(Character c)
        {
            using var con = new SqliteConnection(ConnectionString);
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText =
            """
            INSERT INTO characters (id, title, desc)
            VALUES ($id, $title, $desc);
            """;

            cmd.Parameters.AddWithValue("$id", c.Id);
            cmd.Parameters.AddWithValue("$title", c.Title);
            cmd.Parameters.AddWithValue("$desc", c.Desc);

            cmd.ExecuteNonQuery();
        }

        public List<Character> ReadAll()
        {
            var result = new List<Character>();
            using var con = new SqliteConnection(ConnectionString);
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT * FROM characters;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new Character
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Desc = reader.GetString(2)
                });
            }

            return result;
        }

        public Character? ReadById(int id)
        {
            using var con = new SqliteConnection(ConnectionString);
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText =
            """
            SELECT id, title, desc
            FROM characters
            WHERE id = $id;
            """;

            cmd.Parameters.AddWithValue("$id", id);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Character
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Desc = reader.GetString(2)
                };
            }

            return null; // ako ne postoji zapis
        }

        public void Update(Character c)
        {
            using var con = new SqliteConnection(ConnectionString);
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText =
            """
            UPDATE characters
            SET title=$title, desc=$desc
            WHERE id=$id;
            """;

            cmd.Parameters.AddWithValue("$id", c.Id);
            cmd.Parameters.AddWithValue("$title", c.Title);
            cmd.Parameters.AddWithValue("$desc", c.Desc);

            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var con = new SqliteConnection(ConnectionString);
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM characters WHERE id=$id;";
            cmd.Parameters.AddWithValue("$id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
