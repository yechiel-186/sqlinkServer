namespace sqllinkServer
{
    public class Users
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Team { get; set; }
        public string joinedAt { get; set; }
        public string avatar { get; set; }
        public string Password { get; set; }
        public ICollection<Projects> Projects { get; set; } = new List<Projects>();
    }
}
