using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CricInsight.Models;

namespace CricInsight.Controllers
{
    public class TeamsController : Controller
    {
        private readonly string? _conn;

        public TeamsController(IConfiguration config)
        {
            _conn = config.GetConnectionString("CricDB");
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("AdminUser") == null)
                return RedirectToAction("Login", "Account");

            var teams = new List<Team>();

            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                var cmd = new SqlCommand(@"
            SELECT 
                t.TeamId, 
                t.TeamName, 
                t.TeamCode,
                COUNT(DISTINCT p.PlayerId) AS PlayerCount,
                COUNT(DISTINCT m.MatchId)  AS MatchCount
            FROM Teams t
            LEFT JOIN Players p ON p.TeamId = t.TeamId
            LEFT JOIN Matches m ON m.Team1Id = t.TeamId OR m.Team2Id = t.TeamId
            GROUP BY t.TeamId, t.TeamName, t.TeamCode", con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    teams.Add(new Team
                    {
                        TeamId = (int)reader["TeamId"],
                        TeamName = reader["TeamName"].ToString(),
                        TeamCode = reader["TeamCode"].ToString(),
                        PlayerCount = (int)reader["PlayerCount"],
                        MatchCount = (int)reader["MatchCount"]
                    });
                }
            }
            return View(teams);
        }

        [HttpPost]
        public IActionResult AddTeam(string teamName, string teamCode)
        {
            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Teams (TeamName, TeamCode) VALUES (@n, @c)", con);
                cmd.Parameters.AddWithValue("@n", teamName);
                cmd.Parameters.AddWithValue("@c", teamCode.ToUpper());
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [HttpPost]
        public IActionResult DeleteTeam(int teamId)
        {
            using (var con = new SqlConnection(_conn))
            {
                con.Open();

                var cmd1 = new SqlCommand(
                    "DELETE FROM Matches WHERE Team1Id=@id OR Team2Id=@id OR WinnerTeamId=@id", con);
                cmd1.Parameters.AddWithValue("@id", teamId);
                cmd1.ExecuteNonQuery();

                var cmd2 = new SqlCommand(
                    "DELETE FROM Players WHERE TeamId=@id", con);
                cmd2.Parameters.AddWithValue("@id", teamId);
                cmd2.ExecuteNonQuery();

                var cmd3 = new SqlCommand(
                    "DELETE FROM Teams WHERE TeamId=@id", con);
                cmd3.Parameters.AddWithValue("@id", teamId);
                cmd3.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }
    }
}