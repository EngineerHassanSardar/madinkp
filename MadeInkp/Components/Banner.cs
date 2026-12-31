using Microsoft.AspNetCore.Mvc;

namespace MadeInkp.Components
{
    public class Banner:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
