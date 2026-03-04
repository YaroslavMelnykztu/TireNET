using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TireNet.data
{
    public static class UserRepository
    {
        private static readonly string FolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DataBase");
        private static readonly string DataBaseFileUser = Path.Combine(FolderPath, "users.db");
        private static readonly string ConnectionString = $"Data Source={DataBaseFileUser};Version=3;";

        public static void Initialize()
        {
            if (!Directory.Exists(FolderPath))
                Directory.CreateDirectory(FolderPath);

            if (!File.Exists(DataBaseFileUser))
                SQLiteConnection.CreateFile(DataBaseFileUser);

            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string query = @"CREATE TABLE IF NOT EXISTS Users (
                                    Name TEXT NOT NULL, 
                                    Email TEXT NOT NULL, 
                                    Password TEXT NOT NULL, 
                                    Role INTEGER NOT NULL)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void AddUser(Person person)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string query = "INSERT INTO Users(Name, Email, Password, Role) VALUES (@Name, @Email, @Password, @Role)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", person.Name);
                    command.Parameters.AddWithValue("@Email", person.Email);
                    command.Parameters.AddWithValue("@Password", person.Password);
                    command.Parameters.AddWithValue("@Role", (int)person.Role);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static List<Person> LoadUsers()
        {
            List<Person> users = new List<Person>();
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Users";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string name = reader["Name"].ToString();
                        string email = reader["Email"].ToString();
                        string password = reader["Password"].ToString();
                        UserType role = (UserType)Convert.ToInt32(reader["Role"]);
                        users.Add(new Person(name, email, password, role));
                    }
                }
            }
            return users;
        }
    }
}
