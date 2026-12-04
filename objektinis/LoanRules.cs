namespace objektinis
{
    public static class LoanRules
    {
        public const int MaxActiveLoans = 3;

        public static int GetLoanDays(string category) => category switch
        {
            "Vadovėlis" => 30,
            "Žurnalas" => 7,
            _ => 14
        };

        public static decimal GetDailyFine(string category) => category switch
        {
            "Vadovėlis" => 0.05m,
            "Žurnalas" => 0.20m,
            _ => 0.10m
        };

        public static DateTime CalculateDueDate(DateTime loanDate, string category)
        {
            return loanDate.AddDays(GetLoanDays(category));
        }

        public static decimal CalculateFine(DateTime dueDate, DateTime returnDate, string category)
        {
            int lateDays = (returnDate.Date - dueDate.Date).Days;
            return lateDays > 0 ? lateDays * GetDailyFine(category) : 0m;
        }

        public static bool IsReturnDateValid(DateTime loanDate, DateTime returnDate)
        {
            return returnDate.Date >= loanDate.Date;
        }
    }
}