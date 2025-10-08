using Microsoft.AspNetCore.Mvc;

namespace Purple_Puzzle_Backend_MVC.Controllers
{
    public class AccountController : Controller
    {
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Register()
        {
            return View();
        }
    }
}
