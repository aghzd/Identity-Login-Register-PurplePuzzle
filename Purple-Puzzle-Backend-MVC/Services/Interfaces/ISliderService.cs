using Purple_Puzzle_Backend_MVC.Models;

namespace Purple_Puzzle_Backend_MVC.Services.Interfaces
{
    public interface ISliderService
    {
        Task<IEnumerable<Slider>> GetAllAsync();
        Task<SliderImage> GetImageAsync();
    }
}
