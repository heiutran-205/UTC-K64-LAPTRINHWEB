using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult List()
        {
            ViewBag.Message = "Nhập danh sách sản phẩm: ";
            return View();
        }
        public IActionResult Details()
        {
            ViewBag.Message = "Chi tiết sản phẩm:  " ;
            return View();
        }
    }
}
