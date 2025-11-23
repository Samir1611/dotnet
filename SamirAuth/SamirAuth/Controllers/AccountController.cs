using Microsoft.AspNetCore.Mvc;

namespace SamirAuth.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (!string.IsNullOrEmpty(username) && username == password)
            {
                HttpContext.Session.SetString("Username", username);
                return RedirectToAction("Welcome");
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        public IActionResult Welcome()
        {
            var user = HttpContext.Session.GetString("Username");
            if (user == null)
                return RedirectToAction("Login");

            ViewBag.Username = user;
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}