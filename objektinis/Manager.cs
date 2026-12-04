namespace objektinis
{
    public class Manager : User
    {
        public override string Role => "Manager";

        public Manager(int id, string username, string password)
            : base(id, username, password) { }

        public override string GetWelcomeMessage()
        {
            return $"Sveiki, bibliotininke {Username}!";
        }
    }
}