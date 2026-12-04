using Microsoft.Data.Sqlite;
using System.Globalization;

namespace objektinis
{
    public static class LoanService
    {
        private const string DateFormat = "yyyy-MM-dd";

        private static DateTime ResolveDueDate(string loanDate, object? dueDate, string category)
        {
            if (dueDate != null && dueDate != DBNull.Value &&
                DateTime.TryParseExact(dueDate.ToString(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime due))
            {
                return due;
            }

            DateTime loaned = DateTime.ParseExact(loanDate, DateFormat, CultureInfo.InvariantCulture);
            return LoanRules.CalculateDueDate(loaned, category);
        }

        public static void Borrow(int userId, int bookId)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            // 1. Ar skaitytojas neužblokuotas
            using (var cmd = new SqliteCommand("SELECT IsBlocked FROM Users WHERE Id = @u", conn, tx))
            {
                cmd.Parameters.AddWithValue("@u", userId);
                object? result = cmd.ExecuteScalar();
                if (result == null)
                    throw new InvalidOperationException("Vartotojas nerastas.");
                if (Convert.ToInt32(result) == 1)
                    throw new InvalidOperationException("Jūsų paskyra užblokuota. Kreipkitės į bibliotekininką.");
            }

            // 2. Aktyvių paskolų limitas
            using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM Loans WHERE UserId = @u AND ReturnDate IS NULL", conn, tx))
            {
                cmd.Parameters.AddWithValue("@u", userId);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count >= LoanRules.MaxActiveLoans)
                    throw new InvalidOperationException($"Pasiekėte limitą: galima turėti ne daugiau {LoanRules.MaxActiveLoans} knygų.");
            }

            // 3. Ar nėra vėluojančių knygų
            string overdueSql = @"SELECT l.LoanDate, l.DueDate, b.Category
                                  FROM Loans l JOIN Books b ON b.Id = l.BookId
                                  WHERE l.UserId = @u AND l.ReturnDate IS NULL";
            using (var cmd = new SqliteCommand(overdueSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@u", userId);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DateTime due = ResolveDueDate(reader.GetString(0), reader.GetValue(1), reader.GetString(2));
                    if (due.Date < DateTime.Today)
                        throw new InvalidOperationException("Turite vėluojančių knygų. Pirmiausia jas grąžinkite.");
                }
            }

            // 4. Ar knyga laisva, ir jos kategorija
            string category;
            using (var cmd = new SqliteCommand("SELECT IsAvailable, Category FROM Books WHERE Id = @b", conn, tx))
            {
                cmd.Parameters.AddWithValue("@b", bookId);
                using var reader = cmd.ExecuteReader();
                if (!reader.Read() || reader.GetInt32(0) == 0)
                    throw new InvalidOperationException("Knyga jau paskolinta.");
                category = reader.GetString(1);
            }

            DateTime today = DateTime.Today;
            DateTime dueDate = LoanRules.CalculateDueDate(today, category);

            using (var cmd = new SqliteCommand("INSERT INTO Loans (UserId, BookId, LoanDate, DueDate) VALUES (@u, @b, @d, @due)", conn, tx))
            {
                cmd.Parameters.AddWithValue("@u", userId);
                cmd.Parameters.AddWithValue("@b", bookId);
                cmd.Parameters.AddWithValue("@d", today.ToString(DateFormat, CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("@due", dueDate.ToString(DateFormat, CultureInfo.InvariantCulture));
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new SqliteCommand("UPDATE Books SET IsAvailable = 0 WHERE Id = @b", conn, tx))
            {
                cmd.Parameters.AddWithValue("@b", bookId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }

        public static decimal Return(int loanId)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            int bookId;
            string loanDate;
            object? dueDateRaw;
            string category;

            string sql = @"SELECT l.BookId, l.LoanDate, l.DueDate, b.Category
                           FROM Loans l JOIN Books b ON b.Id = l.BookId
                           WHERE l.Id = @l AND l.ReturnDate IS NULL";
            using (var cmd = new SqliteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@l", loanId);
                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                    throw new InvalidOperationException("Paskola nerasta arba jau grąžinta.");

                bookId = reader.GetInt32(0);
                loanDate = reader.GetString(1);
                dueDateRaw = reader.GetValue(2);
                category = reader.GetString(3);
            }

            DateTime returnDate = DateTime.Today;
            DateTime loaned = DateTime.ParseExact(loanDate, DateFormat, CultureInfo.InvariantCulture);

            if (!LoanRules.IsReturnDateValid(loaned, returnDate))
                throw new InvalidOperationException("Grąžinimo data negali būti ankstesnė už paėmimo datą.");

            DateTime due = ResolveDueDate(loanDate, dueDateRaw, category);
            decimal fine = LoanRules.CalculateFine(due, returnDate, category);

            using (var cmd = new SqliteCommand("UPDATE Loans SET ReturnDate = @r, Fine = @f WHERE Id = @l", conn, tx))
            {
                cmd.Parameters.AddWithValue("@r", returnDate.ToString(DateFormat, CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("@f", (double)fine);
                cmd.Parameters.AddWithValue("@l", loanId);
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new SqliteCommand("UPDATE Books SET IsAvailable = 1 WHERE Id = @b", conn, tx))
            {
                cmd.Parameters.AddWithValue("@b", bookId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            return fine;
        }

        public static List<LoanInfo> GetActiveLoans(int? userId = null)
        {
            var loans = new List<LoanInfo>();

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = @"SELECT l.Id, l.BookId, b.Title, b.Author, u.Username, l.LoanDate, l.DueDate, b.Category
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
                string loanDate = reader.GetString(5);
                string category = reader.GetString(7);
                DateTime due = ResolveDueDate(loanDate, reader.GetValue(6), category);

                loans.Add(new LoanInfo
                {
                    LoanId = reader.GetInt32(0),
                    BookId = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    Author = reader.GetString(3),
                    Username = reader.GetString(4),
                    LoanDate = loanDate,
                    DueDate = due.ToString(DateFormat, CultureInfo.InvariantCulture),
                    Category = category
                });
            }

            return loans;
        }
    }
}