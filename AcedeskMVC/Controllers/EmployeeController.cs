using Microsoft.AspNetCore.Mvc;

namespace AcedeskMVC.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}