using Microsoft.AspNetCore.Mvc;

namespace AcedeskMVC.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}