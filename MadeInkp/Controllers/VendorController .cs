using System.Diagnostics;
using MadeInkp.Models;
using Microsoft.AspNetCore.Mvc;

namespace MadeInkp.Controllers
{
    public class VendorController : Controller
    {
        private readonly ILogger<VendorController> _logger;

        public VendorController(ILogger<VendorController> logger)
        {
            _logger = logger;
        }

        public IActionResult AddProduct()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult AddSale()
        {
            return View();
        }
        public IActionResult DeliveryDetails()
        {
            return View();
        }
        public IActionResult CancellationPolicy()
        {
            return View();
        }
        public IActionResult MessageVendor()
        {
            return View();
        }
        public IActionResult ProductVendor()
        {
            return View();
        }
        public IActionResult Profile()
        {
            return View();
        }
        public IActionResult ReturnProductVendor()
        {
            return View();
        }
        public IActionResult Sales()
        {
            return View();
        }
        public IActionResult SalesHistory()
        {
            return View();
        }
        public IActionResult VendorDashboard()
        {
            return View();
        }
        public IActionResult VendorRegister()
        {
            return View();
        }
        public IActionResult ProductRegister()
        {
            return View();
        }
        public IActionResult InventoryManagementSystem() => View();
        public IActionResult ReportsAndInformation() => View();
        public IActionResult Order()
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
