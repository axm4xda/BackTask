using Microsoft.AspNetCore.Mvc;

namespace BackTask.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<string> items = new List<string>
            {
                "Item 1",
                "Item 2",
                "Item 3",
                "Item 4",
                "Item 5"
            };

            return View(items);
        }
    }
}
