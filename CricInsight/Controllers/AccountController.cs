using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CricInsight.Controllers
{
    public class AccountController : Controller
    {
        private readonly string? _conn;

        public AccountController(IConfiguration config)
        {
            // Aapka connection string name "CricDB" hai
            _conn = config.GetConnectionString("CricDB");
        }

        public IActionResult Login()
        {
            // Agar pehle se login hai toh dashboard bhej do
            if (HttpContext.Session.GetString("AdminUser") != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Null check taake exception na aaye empty fields par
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
                    // Naye admin ke liye check karein ke table name aur columns sahi hain
                    var cmd = new SqlCommand(@"
                        SELECT COUNT(*) FROM Admins 
                        WHERE Username = @u AND Password = @p", con);

                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        // Session set karna zaroori hai
                        HttpContext.Session.SetString("AdminUser", username);
                        return RedirectToAction("Index", "Dashboard");
                    }
                }
            }
            catch (Exception ex)
            {
                // Exception ki wajah yahan nazar aa jayegi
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