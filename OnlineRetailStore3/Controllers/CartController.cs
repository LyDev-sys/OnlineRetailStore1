using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineRetailStore3.Data;
using OnlineRetailStore3.Models;

namespace OnlineRetailStore3.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // 1. បង្ហាញទំព័រកន្ត្រកទំនិញ (GET: /Cart)
        public async Task<IActionResult> Index(int userId)
        {

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId, CartItems = new List<CartItem>() };
            }

            return View(cart);
        }

        // 2. បន្ថែមទំនិញចូលកន្ត្រក (POST: /Cart/AddToCart)
        [HttpPost]
        public async Task<IActionResult> AddToCart(int userId, int productId, int quantity)
        {
            var product = await _context.Products.FindAsync(productId);

            if (product == null || !product.IsActive || product.StockQuantity < quantity)
            {
                TempData["Error"] = "ផលិតផលមិនមាន ឬអស់ពីស្តុកហើយ!";
                return RedirectToAction("Index", "Product");
            }

            if (quantity <= 0)
            {
                TempData["Error"] = "ចំនួនទំនិញត្រូវតែធំជាងសូន្យ!";
                return RedirectToAction("Index", "Product");
            }

            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == userId);
            var newItem = new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = product.Price,
                    TotalPrice = quantity * product.Price
                };
                _context.CartItems.Add(newItem);
                await _context.SaveChangesAsync();
            

            
            return RedirectToAction("Index", new { userId = userId });
        }

        // 3. កែប្រែចំនួនទំនិញក្នុងកន្ត្រក (POST: /Cart/UpdateQuantity)
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity, int userId)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId);

            if (cartItem != null)
            {
                if (quantity <= 0)
                {
                    _context.CartItems.Remove(cartItem);
                }
                else
                {
                    // ត្រួតពិនិត្យស្តុកមុនពេលកែប្រែ
                    if (cartItem.Product != null && quantity > cartItem.Product.StockQuantity)
                    {
                        quantity = cartItem.Product.StockQuantity;
                        TempData["Error"] = $"ចំនួនអតិបរមាដែលអាចទិញបានគឺ {quantity} ប៉ុណ្ណោះ!";
                    }

                    cartItem.Quantity = quantity;
                    cartItem.TotalPrice = cartItem.Quantity * cartItem.UnitPrice;
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", new{userId});
        }

        // 4. លុបទំនិញចេញពីកន្ត្រក (POST: /Cart/RemoveItem)
        [HttpPost]
        public async Task<IActionResult> RemoveItem(int cartItemId, int userId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", new {userId});
        }

        public IActionResult ReturnToCustomerHome(int userId)
        {
            return RedirectToAction("Index", "CustomerHome", new{userId});
        }
    }
}
