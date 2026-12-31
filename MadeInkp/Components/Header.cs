using Microsoft.AspNetCore.Mvc;

namespace MadeInkp.Components
{
    public class Header : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
