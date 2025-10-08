using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_MVC.Data;
using Purple_Puzzle_Backend_MVC.ViewModels.Product;

namespace Purple_Puzzle_Backend_MVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Include(p => p.Category).Include(p => p.ProductImages)
                                                                             .ToListAsync();
            var result = products.Select(p => new ProductVM
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                CategoryName = p.Category.Name,
                MainImage = p.ProductImages.FirstOrDefault(p => p.IsMain).Image
            }).ToList();

            return View(result);
        }
    }
}
