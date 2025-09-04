namespace sqllinkServer
{
    public class Projects
    {
        public int BugsCount { get; set; }
        public int DurationInDays { get; set; }
        public int Id { get; set; }
        public int Score { get; set; }
        public Boolean MadeDadeline { get; set; }
        public string Name { get; set; }
        public Users User { get; set; }
        public int UserId { get; set; }

    }
}
