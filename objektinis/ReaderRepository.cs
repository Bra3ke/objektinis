using Microsoft.Data.Sqlite;

namespace objektinis
{
    public class ReaderInfo
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public bool IsBlocked { get; set; }
        public int ActiveLoans { get; set; }

        public override string ToString()
        {
            string status = IsBlocked ? " [UŽBLOKUOTAS]" : "";
            return $"{Username} (aktyvios paskolos: {ActiveLoans}){status}";
        }
    }

    public static class ReaderRepository
    {
        public static List<ReaderInfo> GetAll()
        {
            var list = new List<ReaderInfo>();

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = @"SELECT u.Id, u.Username, u.IsBlocked,
                                  (SELECT COUNT(*) FROM Loans l
                                   WHERE l.UserId = u.Id AND l.ReturnDate IS NULL)
                           FROM Users u
                           WHERE u.Role = 'Member'
                           ORDER BY u.Username";
            using var cmd = new SqliteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new ReaderInfo
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    IsBlocked = reader.GetInt32(2) == 1,
                    ActiveLoans = reader.GetInt32(3)
                });
            }

            return list;
        }

        public static void Add(string username, string password)
        {
            DatabaseHelper.AddUser(username, password, "Member");
        }

        public static void Update(int id, string username, string password)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = password == ""
                ? "UPDATE Users SET Username = @u WHERE Id = @id"
                : "UPDATE Users SET Username = @u, Password = @p WHERE Id = @id";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            if (password != "")
                cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static void SetBlocked(int id, bool blocked)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = "UPDATE Users SET IsBlocked = @b WHERE Id = @id";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@b", blocked ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static void Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string check = "SELECT COUNT(*) FROM Loans WHERE UserId = @id";
            using (var cmd = new SqliteCommand(check, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                long count = (long)cmd.ExecuteScalar()!;
                if (count > 0)
                    throw new InvalidOperationException("Negalima ištrinti: skaitytojas turi paskolų istoriją. Užblokuokite jį.");
            }

            string sql = "DELETE FROM Users WHERE Id = @id";
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}