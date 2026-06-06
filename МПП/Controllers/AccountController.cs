using Microsoft.AspNetCore.Mvc;

namespace МПП.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
