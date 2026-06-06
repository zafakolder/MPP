using Microsoft.AspNetCore.Mvc;

namespace МПП.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
