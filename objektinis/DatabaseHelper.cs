using Microsoft.Data.Sqlite;
using System.Collections.Generic;
namespace objektinis
{
    public class DatabaseHelper
    {
        private const string ConnectionString = "Data Source=library.db";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        public static void InitializeDatabase()
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    Role TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Books (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Author TEXT NOT NULL,
                    Year INTEGER NOT NULL,
                    IsAvailable INTEGER NOT NULL DEFAULT 1
                );
                CREATE TABLE IF NOT EXISTS Loans (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    BookId INTEGER NOT NULL,
                    LoanDate TEXT NOT NULL,
                    ReturnDate TEXT,
                    FOREIGN KEY (UserId) REFERENCES Users(Id),
                    FOREIGN KEY (BookId) REFERENCES Books(Id)
                );
                INSERT OR IGNORE INTO Users (Username, Password, Role)
                VALUES ('admin', 'admin123', 'Admin'),
                ('manager', 'manager123', 'Manager'),
                ('user', 'user123', 'Member');";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
        public static User? Login(string username, string password)
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = "SELECT Id, Username, Password, Role FROM Users WHERE Username = @u AND Password = @p";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            int id = reader.GetInt32(0);
            string user = reader.GetString(1);
            string pass = reader.GetString(2);
            string role = reader.GetString(3);

            return role switch
            {
                "Admin" => new Admin(id, user, pass),
                "Manager" => new Manager(id, user, pass),
                _ => new Member(id, user, pass)
            };
        }

        public static void AddBook(string title, string author, int year)
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = "INSERT INTO Books (Title, Author, Year, IsAvailable) VALUES (@t, @a, @y, 1)";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@t", title);
            cmd.Parameters.AddWithValue("@a", author);
            cmd.Parameters.AddWithValue("@y", year);
            cmd.ExecuteNonQuery();
        }

        public static List<Book> GetAllBooks()
        {
            var books = new List<Book>();

            using var conn = GetConnection();
            conn.Open();

            string sql = "SELECT Id, Title, Author, Year, IsAvailable FROM Books";
            using var cmd = new SqliteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                books.Add(new Book(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetInt32(3),
                    reader.GetInt32(4) == 1));
            }

            return books;
        }
    }
}