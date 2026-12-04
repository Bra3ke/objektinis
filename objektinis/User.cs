namespace objektinis
{
    public abstract class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public abstract string Role { get; }

        protected User(int id, string username, string password)
        {
            Id = id;
            Username = username;
            Password = password;
        }

        public abstract string GetWelcomeMessage();
    }
}