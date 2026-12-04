namespace objektinis
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string Category { get; set; }
        public bool IsAvailable { get; set; }

        public Book(int id, string title, string author, int year, string category, bool isAvailable)
        {
            Id = id;
            Title = title;
            Author = author;
            Year = year;
            Category = category;
            IsAvailable = isAvailable;
        }

        public override string ToString()
        {
            return $"{Title} - {Author} ({Year}) [{Category}]";
        }
    }
}