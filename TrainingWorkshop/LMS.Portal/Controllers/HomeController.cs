using Microsoft.AspNetCore.Mvc;

namespace LMS.Portal.Controllers
{
    public class HomeController : Controller
    {
        // Main Page For Dashboard
        public IActionResult Index()
        {
            return View();
        }
    }
}
