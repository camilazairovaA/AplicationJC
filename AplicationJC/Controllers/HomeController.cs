using Microsoft.AspNetCore.Mvc;

namespace AplicationJC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
