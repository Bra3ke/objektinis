namespace objektinis
{
    public class LoanInfo
    {
        public int LoanId { get; set; }
        public int BookId { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Username { get; set; } = "";
        public string Category { get; set; } = "Knyga";
        public string LoanDate { get; set; } = "";
        public string DueDate { get; set; } = "";

        public override string ToString()
        {
            string text = $"{Title} - {Author} | {Username} | grąžinti iki {DueDate}";

            if (DateTime.TryParse(DueDate, out DateTime due) && due.Date < DateTime.Today)
            {
                decimal fine = LoanRules.CalculateFine(due, DateTime.Today, Category);
                text += $" [VĖLUOJA, bauda {fine:0.00} €]";
            }

            return text;
        }
    }
}