namespace objektinis
{
    public class Member : User
    {
        public override string Role => "Member";

        public Member(int id, string username, string password)
            : base(id, username, password) { }

        public override string GetWelcomeMessage()
        {
            return $"Sveiki, {Username}!";
        }
    }
}