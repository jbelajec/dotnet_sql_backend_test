using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Shared;

namespace Server
{
    public class SqlLogger
    {
        private readonly string _file = "sql.log";
        private readonly object _lock = new();

        public void Insert(Character c)
        {
            Write($"INSERT INTO characters VALUES ({c.Id}, '{c.Title}', '{c.Desc}');");
        }

        public void Update(Character c)
        {
            Write($"UPDATE characters SET title='{c.Title}', desc='{c.Desc}' WHERE id={c.Id};");
        }

        public void Delete(int id)
        {
            Write($"DELETE FROM characters WHERE id={id};");
        }

        public void ReadId(int id)
        {
            Write($"SELECT * FROM characters WHHERE id={id};");
        }

        public void ReadAll()
        {
            Write($"SELECT * FROM characters;");
        }

        private void Write(string line)
        {
            lock (_lock)
            {
                File.AppendAllText(_file, line + "\n");
            }
        }
    }
}
