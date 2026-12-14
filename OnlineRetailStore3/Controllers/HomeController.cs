using Microsoft.AspNetCore.Mvc;
using OnlineRetailStore3.Data;
using OnlineRetailStore3.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace OnlineRetailStore3.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // Default Page សម្រាប់អ្នកទស្សនាទូទៅ (មិនចាំបាច់ Login)
        [HttpGet]
        public async Task<IActionResult> Index(int? categoryId)
        {
            // ទាញយកប្រភេទទំនិញទាំងអស់ដែល Active សម្រាប់ធ្វើប៊ូតុងច្រោះ
            ViewBag.Categories = await _context.Categories
                .Where(c => c.IsActive)
                .ToListAsync();

            ViewBag.SelectedCategoryId = categoryId;

            // ទាញយកផលិតផលដែល Active
            var productsQuery = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive);

            // ប្រសិនបើអ្នកប្រើប្រាស់ចុចរើសប្រភេទទំនិញណាមួយ
            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }

            var products = await productsQuery
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
