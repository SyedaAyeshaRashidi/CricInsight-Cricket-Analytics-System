using Microsoft.AspNetCore.Mvc;
using CricInsight.Models;
using Microsoft.Data.SqlClient;

namespace CricInsight.Controllers
{
    public class MatchController : Controller
    {
        private readonly string? _conn;

        public MatchController(IConfiguration config)
        {
            _conn = config.GetConnectionString("CricDB");
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("AdminUser") == null)
                return RedirectToAction("Login", "Account");

            var matches = new List<Match>();

            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                var cmd = new SqlCommand(@"
                    SELECT m.MatchId, m.MatchDate, m.Venue, m.Format,
                           m.Team1Id, t1.TeamName AS Team1Name,
                           m.Team2Id, t2.TeamName AS Team2Name,
                           m.WinnerTeamId, tw.TeamName AS WinnerTeamName
                    FROM Matches m
                    JOIN Teams t1 ON m.Team1Id = t1.TeamId
                    JOIN Teams t2 ON m.Team2Id = t2.TeamId
                    LEFT JOIN Teams tw ON m.WinnerTeamId = tw.TeamId", con);

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    matches.Add(new Match
                    {
                        MatchId = (int)reader["MatchId"],
                        Team1Id = (int)reader["Team1Id"],
                        Team2Id = (int)reader["Team2Id"],
                        Team1Name = reader["Team1Name"].ToString(),
                        Team2Name = reader["Team2Name"].ToString(),
                        MatchDate = (DateTime)reader["MatchDate"],
                        Venue = reader["Venue"].ToString(),
                        Format = reader["Format"].ToString(),
                        WinnerTeamName = reader["WinnerTeamName"]?.ToString()
                    });
                }
            }

            // Teams dropdown
            var teams = new List<Team>();
            using (var con2 = new SqlConnection(_conn))
            {
                con2.Open();
                var cmd2 = new SqlCommand("SELECT TeamId, TeamName FROM Teams", con2);
                var r2 = cmd2.ExecuteReader();
                while (r2.Read())
                {
                    teams.Add(new Team
                    {
                        TeamId = (int)r2["TeamId"],
                        TeamName = r2["TeamName"].ToString()
                    });
                }
            }

            ViewBag.Teams = teams;
            return View(matches);
        }

        [HttpPost]
        public IActionResult AddMatch(int team1Id, int team2Id, string format,
                                      DateTime matchDate, string venue, int? winnerTeamId)
        {
            if (matchDate.Date > DateTime.Today)
            {
                winnerTeamId = null;
            }

            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                var cmd = new SqlCommand(@"
                    INSERT INTO Matches (Team1Id, Team2Id, Format, MatchDate, Venue, WinnerTeamId)
                    VALUES (@t1, @t2, @f, @d, @v, @w)", con);

                cmd.Parameters.Add("@t1", System.Data.SqlDbType.Int).Value = team1Id;
                cmd.Parameters.Add("@t2", System.Data.SqlDbType.Int).Value = team2Id;
                cmd.Parameters.Add("@f", System.Data.SqlDbType.VarChar).Value = format;
                cmd.Parameters.Add("@d", System.Data.SqlDbType.DateTime).Value = matchDate;
                cmd.Parameters.Add("@v", System.Data.SqlDbType.VarChar).Value = venue;
                cmd.Parameters.Add("@w", System.Data.SqlDbType.Int).Value =
                    (object?)winnerTeamId ?? DBNull.Value;

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteMatch(int matchId)
        {
            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                var cmd = new SqlCommand(
                    "DELETE FROM Matches WHERE MatchId = @id", con);
                cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = matchId;
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}