using Microsoft.AspNetCore.Mvc;

namespace MadeInkp.Controllers
{
    public class OrdersController : Controller
    {
        
        public IActionResult Invoice()
        {
            return View(); 
        }
    }
}
