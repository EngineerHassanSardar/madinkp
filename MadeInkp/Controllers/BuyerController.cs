using System.Diagnostics;
using MadeInkp.Models;
using Microsoft.AspNetCore.Mvc;

namespace MadeInkp.Controllers
{
    public class BuyerController : Controller
    {
        private readonly ILogger<BuyerController> _logger;

        public BuyerController(ILogger<BuyerController> logger)
        {
            _logger = logger;
        }

        public IActionResult Accounts()
        {
            return View();
        }

       public IActionResult Buyerdashboard()
        {
            return View();
        }
        public IActionResult Creditbuyer()
        {
            return View();
        }
        
        //public IActionResult Invoice()
        //{
        //    return View();
        //}
        public IActionResult MessageBuyers()
        {
            return View();
        }
        public IActionResult PaymentadnInvoiceBuyer()
        {
            return View();
        }
        public IActionResult Privacy()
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
        public IActionResult Profile()
        {
            return View();
        }
        public IActionResult PurchaseHistoryBuyer()
        {
            return View();
        }
        public IActionResult ReportsBuyer()
        {
            return View();
        }

        public IActionResult ReturningProducts()
        {
            return View();
        }
        public IActionResult Shop()
        {
            return View();
        }
        
        public IActionResult UserDashboard()
        {
            return View();
        }
       
        public IActionResult Vendor(){
                return View();
            }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
