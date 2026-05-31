namespace CricInsight.Models
{
    public class Team
    {
        public int TeamId { get; set; }
        public string? TeamName { get; set; }
        public string? TeamCode { get; set; }
        public int PlayerCount { get; set; } 
        public int MatchCount { get; set; }
    }
}