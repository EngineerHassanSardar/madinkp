using Microsoft.AspNetCore.Mvc;

namespace MadeInkp.Components
{
    public class VendorSideMenu: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
