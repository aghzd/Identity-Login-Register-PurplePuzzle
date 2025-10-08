using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_MVC.Data;
using Purple_Puzzle_Backend_MVC.Models;
using Purple_Puzzle_Backend_MVC.Services.Interfaces;

namespace Purple_Puzzle_Backend_MVC.Services
{
    public class SliderService:ISliderService
    {
        private readonly AppDbContext _context;
        public SliderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Slider>> GetAllAsync()
        {
            return await _context.Sliders.ToListAsync();
        }

        public async Task<SliderImage> GetImageAsync()
        {
            return await _context.SliderImage.FirstOrDefaultAsync();
        }
    }
}
