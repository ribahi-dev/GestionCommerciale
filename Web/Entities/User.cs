namespace Web.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = "";

        public string EMail { get; set; } = "";
        public string Password { get; set; } = "";

    }
}
