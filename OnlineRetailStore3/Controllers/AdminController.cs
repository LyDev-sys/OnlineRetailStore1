using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineRetailStore3.Data;

namespace OnlineRetailStore3.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // Default page សម្រាប់ Admin Dashboard
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // រាប់ចំនួនទិន្នន័យសរុបសម្រាប់បង្ហាញលើ Cards
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalCategories = await _context.Categories.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalRoles = await _context.Roles.CountAsync();

            // ទាញយកផលិតផល 5 មុខចុងក្រោយមកបង្ហាញក្នុងតារាងសង្ខេប
            var recentProducts = await _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .ToListAsync();

            return View(recentProducts);
        }
    }
}
