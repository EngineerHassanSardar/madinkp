using System.Diagnostics;
using MadeInkp.Models;
using Microsoft.AspNetCore.Mvc;

namespace MadeInkp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult About()
        {
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult IndexTwo()
        {
            return View();
        }
        public IActionResult Blogs()
        {
            return View();
        }
        public IActionResult DigitalShops()
        {
            return View();
        }
        public IActionResult Profile()
        {
            return View();
        }
        public  IActionResult Shop()
        {
            return View();
        }
        public IActionResult DigitalShopsDetails()
        {
            return View();
        }
        public IActionResult Account()
        {
            return View();
        }
        public IActionResult Cart()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
        public IActionResult BlogDetails()
        {
            return View();
        }
        public IActionResult ProductDetails()
        {
            return View();
        }
        public IActionResult ProductDetailsTwo()
        {
            return View();
        }
        public IActionResult Sales()
        {
            return View();
        }
        public IActionResult CheckOut()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
