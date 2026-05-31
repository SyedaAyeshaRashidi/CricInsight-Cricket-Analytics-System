using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CricInsight.Models;

namespace CricInsight.Controllers
{
    public class PlayersController : Controller
    {
        private readonly string? _conn;

        public PlayersController(IConfiguration config)
        {
            _conn = config.GetConnectionString("CricDB");
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("AdminUser") == null)
                return RedirectToAction("Login", "Account");

            var players = new List<Player>();
            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                var cmd = new SqlCommand(@"
                    SELECT p.*, t.TeamName
                    FROM Players p
                    JOIN Teams t ON p.TeamId = t.TeamId", con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    players.Add(new Player
                    {
                        PlayerId = (int)reader["PlayerId"],
                        PlayerName = reader["PlayerName"].ToString(),
                        Role = reader["Role"].ToString(),
                        TeamId = (int)reader["TeamId"],
                        TeamName = reader["TeamName"].ToString(),
                        BattingStyle = reader["BattingStyle"].ToString(),
                        BowlingStyle = reader["BowlingStyle"].ToString(),
                        DateOfBirth = reader["DateOfBirth"] == DBNull.Value ? null : (DateTime?)reader["DateOfBirth"],
                        TotalMatches = reader["TotalMatches"] == DBNull.Value ? null : (int?)reader["TotalMatches"],
                        Runs = reader["Runs"] == DBNull.Value ? null : (int?)reader["Runs"],
                        Balls = reader["Balls"] == DBNull.Value ? null : (int?)reader["Balls"],
                        Outs = reader["Outs"] == DBNull.Value ? null : (int?)reader["Outs"],
                        Centuries = reader["Centuries"] == DBNull.Value ? null : (int?)reader["Centuries"],
                        HalfCenturies = reader["HalfCenturies"] == DBNull.Value ? null : (int?)reader["HalfCenturies"],
                        HighestScore = reader["HighestScore"] == DBNull.Value ? null : (int?)reader["HighestScore"],
                        BattingAvg = reader["BattingAvg"] == DBNull.Value ? null : (decimal?)reader["BattingAvg"],
                        StrikeRate = reader["StrikeRate"] == DBNull.Value ? null : (decimal?)reader["StrikeRate"],
                        Wickets = reader["Wickets"] == DBNull.Value ? null : (int?)reader["Wickets"],
                        Overs = reader["Overs"] == DBNull.Value ? null : (decimal?)reader["Overs"],
                        BowlRuns = reader["BowlRuns"] == DBNull.Value ? null : (int?)reader["BowlRuns"],
                        Economy = reader["Economy"] == DBNull.Value ? null : (decimal?)reader["Economy"],
                        BowlingAvg = reader["BowlingAvg"] == DBNull.Value ? null : (decimal?)reader["BowlingAvg"],
                        BestFigures = reader["BestFigures"].ToString()
                    });
                }
            }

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

            return View(players);
        }

        [HttpPost]
        public IActionResult AddPlayer(Player p)
        {
            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                var check = new SqlCommand(
                    "SELECT COUNT(*) FROM Players WHERE PlayerName = @n AND TeamId != @t", con);
                check.Parameters.AddWithValue("@n", p.PlayerName);
                check.Parameters.AddWithValue("@t", p.TeamId);
                int exists = (int)check.ExecuteScalar();

                if (exists > 0)
                {
                    TempData["Error"] = "This player already exists in another team!";
                    return RedirectToAction("Index");
                }
                var cmd = new SqlCommand(@"
                    INSERT INTO Players 
                    (PlayerName, Role, TeamId, BattingStyle, BowlingStyle, DateOfBirth,
                     TotalMatches, Runs, Balls, Outs, Centuries, HalfCenturies, HighestScore,
                     BattingAvg, StrikeRate, Wickets, Overs, BowlRuns, Economy, BowlingAvg, BestFigures)
                    VALUES
                    (@n, @r, @t, @bs, @bws, @dob,
                     @tm, @ru, @ba, @ou, @ce, @hc, @hs,
                     @bavg, @sr, @wi, @ov, @br, @ec, @bwavg, @bf)", con);

                cmd.Parameters.AddWithValue("@n", p.PlayerName ?? "");
                cmd.Parameters.AddWithValue("@r", p.Role ?? "");
                cmd.Parameters.AddWithValue("@t", p.TeamId);
                cmd.Parameters.AddWithValue("@bs", p.BattingStyle ?? "");
                cmd.Parameters.AddWithValue("@bws", p.BowlingStyle ?? "");
                cmd.Parameters.AddWithValue("@dob", (object?)p.DateOfBirth ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@tm", (object?)p.TotalMatches ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ru", (object?)p.Runs ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ba", (object?)p.Balls ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ou", (object?)p.Outs ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ce", (object?)p.Centuries ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@hc", (object?)p.HalfCenturies ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@hs", (object?)p.HighestScore ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@bavg", (object?)p.BattingAvg ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@sr", (object?)p.StrikeRate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@wi", (object?)p.Wickets ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ov", (object?)p.Overs ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@br", (object?)p.BowlRuns ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ec", (object?)p.Economy ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@bwavg", (object?)p.BowlingAvg ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@bf", p.BestFigures ?? "");
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult EditPlayer(Player p)
        {
            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                var cmd = new SqlCommand(@"
                    UPDATE Players SET
                        PlayerName    = @n,
                        Role          = @r,
                        TeamId        = @t,
                        BattingStyle  = @bs,
                        BowlingStyle  = @bws,
                        DateOfBirth   = @dob,
                        TotalMatches  = @tm,
                        Runs          = @ru,
                        Balls         = @ba,
                        Outs          = @ou,
                        Centuries     = @ce,
                        HalfCenturies = @hc,
                        HighestScore  = @hs,
                        BattingAvg    = @bavg,
                        StrikeRate    = @sr,
                        Wickets       = @wi,
                        Overs         = @ov,
                        BowlRuns      = @br,
                        Economy       = @ec,
                        BowlingAvg    = @bwavg,
                        BestFigures   = @bf
                    WHERE PlayerId = @id", con);

                cmd.Parameters.AddWithValue("@id", p.PlayerId);
                cmd.Parameters.AddWithValue("@n", p.PlayerName ?? "");
                cmd.Parameters.AddWithValue("@r", p.Role ?? "");
                cmd.Parameters.AddWithValue("@t", p.TeamId);
                cmd.Parameters.AddWithValue("@bs", p.BattingStyle ?? "");
                cmd.Parameters.AddWithValue("@bws", p.BowlingStyle ?? "");
                cmd.Parameters.AddWithValue("@dob", (object?)p.DateOfBirth ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@tm", (object?)p.TotalMatches ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ru", (object?)p.Runs ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ba", (object?)p.Balls ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ou", (object?)p.Outs ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ce", (object?)p.Centuries ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@hc", (object?)p.HalfCenturies ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@hs", (object?)p.HighestScore ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@bavg", (object?)p.BattingAvg ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@sr", (object?)p.StrikeRate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@wi", (object?)p.Wickets ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ov", (object?)p.Overs ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@br", (object?)p.BowlRuns ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ec", (object?)p.Economy ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@bwavg", (object?)p.BowlingAvg ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@bf", p.BestFigures ?? "");
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeletePlayer(int playerId)
        {
            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                var cmd = new SqlCommand(
                    "DELETE FROM Players WHERE PlayerId = @id", con);
                cmd.Parameters.AddWithValue("@id", playerId);
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }
    }
}