namespace CodeChallenge.NowPlaying.Models
{
    public class Crew
    {
        public bool Adult { get; set; }
        public int Gender { get; set; }
        public int Id { get; set; }
        public string KnownForDepartment { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string OriginalName { get; set; } = string.Empty;
        public float Popularity { get; set; }
        public string ProfilePath { get; set; } = string.Empty;
        public string CreditId { get; set; } = string.Empty;
        public required string Department { get; set; }
        public string Job { get; set; } = string.Empty;
    }

}
