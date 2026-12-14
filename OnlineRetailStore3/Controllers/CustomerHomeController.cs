using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineRetailStore3.Data;
using Microsoft.EntityFrameworkCore;

namespace OnlineRetailStore3.Controllers
{
    public class CustomerHomeController : Controller
    {
        private readonly AppDbContext _context;

        public CustomerHomeController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index(string? searchString, int? categoryId, int userId)
        {
            // ទាញយកទំនិញដែលសកម្ម (IsActive == true) ភ្ជាប់ជាមួយ Category
            var productsQuery = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive);

            // ច្រោះតាមពាក្យស្វែងរក
            if (!string.IsNullOrEmpty(searchString))
            {
                productsQuery = productsQuery.Where(p => p.ProductName.Contains(searchString));
            }

            // ច្រោះតាម CategoryId
            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }

            // បង្កើតទិន្នន័យសម្រាប់ DropDownList
            var categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName", categoryId);
            ViewBag.CurrentSearch = searchString;
            ViewBag.userId = userId;
            var product = await productsQuery.ToListAsync();
            return View(product);
        }
    }
}
