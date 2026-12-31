using Microsoft.AspNetCore.Mvc;

namespace MadeInkp.Components
{
    public class Footer : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
