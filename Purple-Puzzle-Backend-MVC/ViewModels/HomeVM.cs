using Purple_Puzzle_Backend_MVC.Models;

namespace Purple_Puzzle_Backend_MVC.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<Slider> Sliders { get; set; }
        public SliderImage SliderImage { get; set; }
    }
}
