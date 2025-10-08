using Microsoft.AspNetCore.Mvc;
using Purple_Puzzle_Backend_MVC.Services.Interfaces;
using Purple_Puzzle_Backend_MVC.ViewModels;
using System.Diagnostics;

namespace Purple_Puzzle_Backend_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISliderService _sliderService;
        public HomeController(ISliderService sliderService)
        {
            _sliderService = sliderService;
        }
        public async Task<IActionResult> Index()
        {
            var sliders = await _sliderService.GetAllAsync();
            var sliderImage = await _sliderService.GetImageAsync();
            HomeVM result = new()
            {
                SliderImage = sliderImage,
                Sliders = sliders
            };
            return View(result);
        }
    }
    
}
