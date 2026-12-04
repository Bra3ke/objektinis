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

        public static void BorrowBook(int userId, int bookId)
        {
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            string check = "SELECT IsAvailable FROM Books WHERE Id = @b";
            using (var cmd = new SqliteCommand(check, conn, tx))
            {
                cmd.Parameters.AddWithValue("@b", bookId);
                object? result = cmd.ExecuteScalar();
                if (result == null || Convert.ToInt32(result) == 0)
                    throw new InvalidOperationException("Knyga jau paskolinta.");
            }

            string insert = "INSERT INTO Loans (UserId, BookId, LoanDate) VALUES (@u, @b, @d)";
            using (var cmd = new SqliteCommand(insert, conn, tx))
            {
                cmd.Parameters.AddWithValue("@u", userId);
                cmd.Parameters.AddWithValue("@b", bookId);
                cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("yyyy-MM-dd"));
                cmd.ExecuteNonQuery();
            }

            string update = "UPDATE Books SET IsAvailable = 0 WHERE Id = @b";
            using (var cmd = new SqliteCommand(update, conn, tx))
            {
                cmd.Parameters.AddWithValue("@b", bookId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }

        public static List<User> GetAllUsers()
        {
            var users = new List<User>();

            using var conn = GetConnection();
            conn.Open();

            string sql = "SELECT Id, Username, Password, Role FROM Users";
            using var cmd = new SqliteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string name = reader.GetString(1);
                string pass = reader.GetString(2);
                string role = reader.GetString(3);

                users.Add(role switch
                {
                    "Admin" => new Admin(id, name, pass),
                    "Manager" => new Manager(id, name, pass),
                    _ => new Member(id, name, pass)
                });
            }

            return users;
        }

        public static void AddUser(string username, string password, string role)
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = "INSERT INTO Users (Username, Password, Role) VALUES (@u, @p, @r)";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@r", role);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteUser(int userId)
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = "DELETE FROM Users WHERE Id = @id";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        public static List<LoanInfo> GetActiveLoans(int? userId = null)
        {
            var loans = new List<LoanInfo>();

            using var conn = GetConnection();
            conn.Open();

            string sql = @"SELECT l.Id, l.BookId, b.Title, b.Author, u.Username, l.LoanDate
                           FROM Loans l
                           JOIN Books b ON b.Id = l.BookId
                           JOIN Users u ON u.Id = l.UserId
                           WHERE l.ReturnDate IS NULL";
            if (userId != null)
                sql += " AND l.UserId = @u";

            using var cmd = new SqliteCommand(sql, conn);
            if (userId != null)
                cmd.Parameters.AddWithValue("@u", userId.Value);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                loans.Add(new LoanInfo
                {
                    LoanId = reader.GetInt32(0),
                    BookId = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    Author = reader.GetString(3),
                    Username = reader.GetString(4),
                    LoanDate = reader.GetString(5)
                });
            }

            return loans;
        }

        public static void ReturnBook(int loanId, int bookId)
        {
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            string updateLoan = "UPDATE Loans SET ReturnDate = @d WHERE Id = @l";
            using (var cmd = new SqliteCommand(updateLoan, conn, tx))
            {
                cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@l", loanId);
                cmd.ExecuteNonQuery();
            }

            string updateBook = "UPDATE Books SET IsAvailable = 1 WHERE Id = @b";
            using (var cmd = new SqliteCommand(updateBook, conn, tx))
            {
                cmd.Parameters.AddWithValue("@b", bookId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }
    }
}