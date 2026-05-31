using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CricInsight.Models;

namespace CricInsight.Controllers
{
    public class DashboardController : Controller
    {
        private readonly string _conn;

        public DashboardController(IConfiguration config)
        {
            _conn = config.GetConnectionString("CricDB");
        }

        public IActionResult Index()
        {
            string connectinString = "Server=.\\MSSQLSERVER01;Database=CricInsight;Trusted_Connection=True;TrustServerCertificate=True;";
            if (HttpContext.Session.GetString("AdminUser") == null)
                return RedirectToAction("Login", "Account");

            var model = new DashboardViewModel();

            using (var con = new SqlConnection(connectinString))
            {
                con.Open();

                var cmd1 = new SqlCommand("SELECT COUNT(*) FROM Players", con);
                model.TotalPlayers = Convert.ToInt32(cmd1.ExecuteScalar());

                var cmd2 = new SqlCommand("SELECT COUNT(*) FROM Matches", con);
                model.TotalMatches = Convert.ToInt32(cmd2.ExecuteScalar());

                var cmd3 = new SqlCommand("SELECT ISNULL(SUM(Runs), 0) FROM Players", con);
                model.TotalRuns = Convert.ToInt32(cmd3.ExecuteScalar());

                var cmd4 = new SqlCommand("SELECT ISNULL(SUM(Wickets), 0) FROM Players", con);
                model.TotalWickets = Convert.ToInt32(cmd4.ExecuteScalar());

                var cmd5 = new SqlCommand(@"
    SELECT TOP 5
        p.PlayerName,
        t.TeamName,
        p.Runs AS TotalRuns
    FROM Players p
    JOIN Teams t ON p.TeamId = t.TeamId
    WHERE p.Role = 'Batsman'
    AND p.Runs IS NOT NULL
    ORDER BY p.Runs DESC", con); var r5 = cmd5.ExecuteReader();
                while (r5.Read())
                {
                    model.TopBatsmen.Add(new TopBatsman
                    {
                        PlayerName = r5["PlayerName"].ToString(),
                        TeamName = r5["TeamName"].ToString(),
                        Runs = r5["TotalRuns"] == DBNull.Value ? 0 : Convert.ToInt32(r5["TotalRuns"])
                    });
                }
                r5.Close();

                var cmd7 = new SqlCommand(@"
                SELECT TOP 5
                 p.PlayerName,
                 t.TeamName,
                 p.Wickets AS TotalWickets
                 FROM Players p
                 JOIN Teams t ON p.TeamId = t.TeamId
                 WHERE p.Role = 'Bowler'
                 AND p.Wickets IS NOT NULL
                 ORDER BY p.Wickets DESC", con);
                var r7 = cmd7.ExecuteReader();
                while (r7.Read())
                {
                    model.TopBowlers.Add(new TopBowler
                    {
                        PlayerName = r7["PlayerName"].ToString(),
                        TeamName = r7["TeamName"].ToString(),
                        Wickets = r7["TotalWickets"] == DBNull.Value ? 0 : Convert.ToInt32(r7["TotalWickets"])
                    });
                }
                r7.Close();

                var cmd6 = new SqlCommand(@"
                    SELECT TOP 5
                        t1.TeamName AS Team1,
                        t2.TeamName AS Team2,
                        m.MatchDate,
                        m.Venue,
                        m.Format
                    FROM Matches m
                    JOIN Teams t1 ON m.Team1Id = t1.TeamId
                    JOIN Teams t2 ON m.Team2Id = t2.TeamId
                    WHERE m.MatchDate >= CAST(GETDATE() AS DATE)
                    ORDER BY m.MatchDate ASC", con);
                var r6 = cmd6.ExecuteReader();
                while (r6.Read())
                {
                    model.UpcomingMatches.Add(new UpcomingMatch
                    {
                        Teams = r6["Team1"].ToString() + " vs " + r6["Team2"].ToString(),
                        Date = Convert.ToDateTime(r6["MatchDate"]).ToString("dd MMM yyyy"),
                        Venue = r6["Venue"].ToString(),
                        Format = r6["Format"].ToString()
                    });
                }
                r6.Close();
            }

            return View(model);
        }
    }
}