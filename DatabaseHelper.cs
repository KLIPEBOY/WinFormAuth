using System;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace WinFormAuth
{
    public class DatabaseHelper
    {
        private string connectionString = "Data Source=auth.db;Version=3;";

        public void InitializeDatabase()
        {
            if (!File.Exists("auth.db"))
            {
                SQLiteConnection.CreateFile("auth.db");

                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string createTable = @"
                        CREATE TABLE Users (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Username TEXT NOT NULL UNIQUE,
                            Password TEXT NOT NULL,
                            Email TEXT,
                            CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                        )";

                    using (var command = new SQLiteCommand(createTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Добавляем тестового пользователя
                    AddTestUser();
                }
            }
        }

        private void AddTestUser()
        {
            // Хешируем пароль (рекомендуется)
            string hashedPassword = HashPassword("admin123");

            // ВАЖНО: Используйте параметризованный запрос, а не конкатенацию строк!
            string insertUser = "INSERT INTO Users (Username, Password, Email) VALUES (@username, @password, @email)";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand(insertUser, connection))
                {
                    command.Parameters.AddWithValue("@username", "admin");
                    command.Parameters.AddWithValue("@password", hashedPassword);
                    command.Parameters.AddWithValue("@email", "admin@example.com");
                    command.ExecuteNonQuery();
                }
            }
        }

        public string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        // Дополнительный метод для проверки пользователя
        public bool AuthenticateUser(string username, string password)
        {
            string hashedPassword = HashPassword(password);
            string query = "SELECT COUNT(*) FROM Users WHERE Username = @username AND Password = @password";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", hashedPassword);

                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        // Метод для регистрации пользователя
        public bool RegisterUser(string username, string password, string email)
        {
            string hashedPassword = HashPassword(password);
            string query = "INSERT INTO Users (Username, Password, Email) VALUES (@username, @password, @email)";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", hashedPassword);
                    command.Parameters.AddWithValue("@email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);

                    try
                    {
                        command.ExecuteNonQuery();
                        return true;
                    }
                    catch (SQLiteException ex)
                    {
                        if (ex.Message.Contains("UNIQUE"))
                        {
                            throw new Exception("Пользователь с таким логином уже существует!");
                        }
                        throw;
                    }
                }
            }
        }
    }
}