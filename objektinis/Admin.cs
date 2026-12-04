namespace objektinis
{
    public class Admin : User
    {
        public override string Role => "Admin";

        public Admin(int id, string username, string password)
            : base(id, username, password) { }

        public override string GetWelcomeMessage()
        {
            return $"Sveiki, administratoriau {Username}!";
        }
    }
}