using Microsoft.AspNetCore.Mvc;

namespace AcedeskMVC.Controllers
{
    public class TicketController : Controller
    {
        public IActionResult Index()
        {
            return Content("ACEDESK Ticket List Page");
        }
    }
}
