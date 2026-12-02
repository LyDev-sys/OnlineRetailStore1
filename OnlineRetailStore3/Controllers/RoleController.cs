using Microsoft.AspNetCore.Mvc;
using OnlineRetailStore3.Data;
using Microsoft.EntityFrameworkCore;
using OnlineRetailStore3.Models;

namespace OnlineRetailStore3.Controllers
{
    public class RoleController : Controller
    {
        private readonly AppDbContext _context;
        public RoleController(AppDbContext context)
        {
            _context = context;
        }
        //Index view to display all roles
        public async Task<IActionResult> Index()
        {
            var role = await _context.Roles.ToListAsync();
            return View(role);
        }
        //Details view to display a specific role
        public async Task<IActionResult> Details(int id)
        {
            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleId == id);
            if (role == null)
            {
                return NotFound();
            }
            return View(role);
        }
        //Create view to add a new role
        public IActionResult Create()
        {
            return View();
        }
        //Create action to handle the form submission for creating a new role
        [HttpPost]
        public async Task<IActionResult> Create(Role role)
        {
            if (ModelState.IsValid)
            {
                _context.Roles.Add(role);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(role);
        }
        //Edit view to modify an existing role
        public async Task<IActionResult> Edit(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            return View(role);
        }
        //Edit action to handle the form submission for editing an existing role
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Role role)
        {
            if (id != role.RoleId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(role);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RoleExists(role.RoleId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(role);
        }

        private bool RoleExists(int roleId)
        {
            throw new NotImplementedException();
        }
        //Delete view to confirm the deletion of a role
        public async Task<IActionResult> Delete(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            return View(role);
        }
        //Delete action to handle the deletion of a role
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
