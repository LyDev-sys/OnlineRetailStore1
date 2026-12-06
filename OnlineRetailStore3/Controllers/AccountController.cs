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
                return RedirectToAction("Index", "Home");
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
    public async Task<IActionResult> Register(User user, string password)
    {
        // កំណត់សិទ្ធិលំនាំដើមជា Customer (RoleId = 3 ឧទាហរណ៍)
        user.RoleId = 3;
        user.PasswordHash = password; // គួរធ្វើ Hash Password មុនរក្សាទុកក្នុង Production

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return RedirectToAction("Login");
    }

    public IActionResult Logout()
    {
        return RedirectToAction("Index", "Home");
    }
}