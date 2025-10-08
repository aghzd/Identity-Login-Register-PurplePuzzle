using Microsoft.AspNetCore.Mvc;

namespace Purple_Puzzle_Backend_MVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
