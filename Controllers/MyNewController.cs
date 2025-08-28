using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class MyNewController : Controller
    {
        public IActionResult Index()
        {
            return View("Samble");
        }
        public IActionResult Sample()
        {
            return RedirectToAction("Index");
        }
    }
}
