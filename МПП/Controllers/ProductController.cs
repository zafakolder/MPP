using Microsoft.AspNetCore.Mvc;

namespace МПП.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
