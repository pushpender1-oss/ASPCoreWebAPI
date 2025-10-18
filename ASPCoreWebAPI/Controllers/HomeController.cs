using Microsoft.AspNetCore.Mvc;

namespace ASPCoreWebAPI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
