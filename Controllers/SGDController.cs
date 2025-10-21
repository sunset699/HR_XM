using Microsoft.AspNetCore.Mvc;

namespace HR.Controllers
{
    public class SGDController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
