namespace objektinis
{
    public class LoanInfo
    {
        public int LoanId { get; set; }
        public int BookId { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Username { get; set; } = "";
        public string LoanDate { get; set; } = "";

        public override string ToString()
        {
            return $"{Title} - {Author} | skolininkas: {Username} | nuo {LoanDate}";
        }
    }
}