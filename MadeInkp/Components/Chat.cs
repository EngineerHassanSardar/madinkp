using Microsoft.AspNetCore.Mvc;

namespace MadeInkp.Components
{
    public class Chat : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
