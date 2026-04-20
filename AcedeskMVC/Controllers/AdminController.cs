using Microsoft.AspNetCore.Mvc;

namespace AcedeskMVC.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult TicketManagement()
        {
            return View();
        }
    }
}