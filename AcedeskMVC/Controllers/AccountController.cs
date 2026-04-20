using Microsoft.AspNetCore.Mvc;

namespace AcedeskMVC.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            return RedirectToAction("Dashboard", "Admin");
        }

        public IActionResult Dashboard()
        {
            return View();
        }
    }
}

