namespace CricInsight.Models
{
    public class DashboardViewModel
    {
        public int TotalPlayers { get; set; }
        public int TotalMatches { get; set; }
        public int TotalRuns { get; set; }
        public int TotalWickets { get; set; }
        public List<TopBatsman> TopBatsmen { get; set; } = new List<TopBatsman>();
        public List<TopBowler> TopBowlers { get; set; } = new List<TopBowler>();
        public List<UpcomingMatch> UpcomingMatches { get; set; } = new List<UpcomingMatch>();
    }

    public class TopBatsman
    {
        public string? PlayerName { get; set; }
        public string? TeamName { get; set; }
        public int Runs { get; set; }
    }

    public class TopBowler
    {
        public string? PlayerName { get; set; }
        public string? TeamName { get; set; }
        public int Wickets { get; set; }
    }
    public class UpcomingMatch
    {
        public string? Teams { get; set; }
        public string? Date { get; set; }
        public string? Venue { get; set; }
        public string? Format { get; set; }
    }
}