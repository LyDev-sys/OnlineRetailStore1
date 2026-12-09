using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineRetailStore3.Data;
using OnlineRetailStore3.Models;

public class AccountController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher;

    public AccountController(AppDbContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<User>();
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var user = await _context.Users.Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);

        if (user != null)
        {
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (result == PasswordVerificationResult.Success)
            {
                // បញ្ជាក់ការ Login (អាចប្រើ ASP.NET Core Identity ឬ Cookie Authentication តាមតម្រូវការ)
                if (user.Role.RoleName == "Admin")
                {
                    return RedirectToAction("Index", "Category");
                }
                return RedirectToAction("Index", "CustomerHome");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "ពាក្យសម្ងាត់មិនត្រឹមត្រូវ (Invalid Password)");
                return View();
            }
        }
        else
        {
            ModelState.AddModelError(string.Empty, "រកមិនឃើញគណនី ឬគណនីត្រូវបានបិទ (User Not Found or Inactive)");
            return View();
        }

        //return View();
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(User user)
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
        if (existingUser != null)
        {
            ModelState.AddModelError(string.Empty, "អ៊ីមែលនេះត្រូវបានប្រើប្រាស់រួចហើយ (Email Already Taken)");
            return View();
        }
        if (string.IsNullOrEmpty(user.PasswordHash) || user.PasswordHash.Length < 6)
        {
            ModelState.AddModelError(string.Empty, "ពាក្យសម្ងាត់ត្រូវមានយ៉ាងហោចណាស់ 6 តួអក្សរ (Password must be at least 6 characters)");
            return View();
        }

        // កំណត់សិទ្ធិលំនាំដើមជា Customer (RoleId = 4 ឧទាហរណ៍)
        user.RoleId = 4;
        user.PasswordHash = _passwordHasher.HashPassword(user, user.PasswordHash);
        //string hashedPassword = _passwordHasher.HashPassword(user, password);
        //user.PasswordHash = hashedPassword;
        ////user.PasswordHash = password; // គួរធ្វើ Hash Password មុនរក្សាទុកក្នុង Production
        ////user.FullName = fullname;
        //user.Email = email;
        //user.Phone = phone;
        user.IsActive = true;
        user.CreatedAt = DateTime.Now;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        //create a new cart for the user

        var cart = new Cart
        {
            UserId = user.UserId,
            CreatedAt = DateTime.Now
        };

        
        _context.Carts.Add(cart);
        await _context.SaveChangesAsync();

        return RedirectToAction("Login");
    }

    public IActionResult Logout()
    {
        return RedirectToAction("Index", "Home");
    }
}