using Microsoft.AspNetCore.Mvc;

namespace BackTask.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
