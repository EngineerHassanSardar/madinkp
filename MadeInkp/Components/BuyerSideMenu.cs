using Microsoft.AspNetCore.Mvc;

namespace MadeInkp.Components
{
    public class BuyerSideMenu:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
