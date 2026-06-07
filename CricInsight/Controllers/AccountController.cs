using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CricInsight.Controllers
{
    public class AccountController : Controller
    {
        private readonly string? _conn;

        public AccountController(IConfiguration config)
        {
            _conn = config.GetConnectionString("CricDB");
        }

        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("AdminUser") != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter both username and password";
                return View();
            }

            try
            {
                using (var con = new SqlConnection(_conn))
                {
                    con.Open();
                    var cmd = new SqlCommand(@"
                        SELECT COUNT(*) FROM Admins 
                        WHERE Username = @u AND Password = @p", con);

                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        HttpContext.Session.SetString("AdminUser", username);
                        return RedirectToAction("Index", "Dashboard");
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error: " + ex.Message;
                return View();
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}