using System.Diagnostics;

using Microsoft.AspNetCore.Mvc;

namespace Assignment6.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult GetToKnowJoel()
        {
            return View();
        }

    }
}
