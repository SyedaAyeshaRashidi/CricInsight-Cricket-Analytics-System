namespace CricInsight.Models
{
    public class Player
    {
        public int PlayerId { get; set; }
        public string? PlayerName { get; set; }
        public string? Role { get; set; }
        public int TeamId { get; set; }
        public string? TeamName { get; set; }
        public string? BattingStyle { get; set; }
        public string? BowlingStyle { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? TotalMatches { get; set; }
        public int? Runs { get; set; }
        public int? Balls { get; set; }
        public int? Outs { get; set; }
        public int? Centuries { get; set; }
        public int? HalfCenturies { get; set; }
        public int? HighestScore { get; set; }
        public decimal? BattingAvg { get; set; }
        public decimal? StrikeRate { get; set; }
        public int? Wickets { get; set; }
        public decimal? Overs { get; set; }
        public int? BowlRuns { get; set; }
        public decimal? Economy { get; set; }
        public decimal? BowlingAvg { get; set; }
        public string? BestFigures { get; set; }
    }
}