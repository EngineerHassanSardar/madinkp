using Microsoft.AspNetCore.Mvc;

namespace MadeInkp.Components
{
    public class ShopingFlyCart : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
