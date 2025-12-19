using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Data;
using MusicStore.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace MusicStore.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        public CustomersController(ApplicationDbContext db, UserManager<IdentityUser> userManager) { _db = db; _userManager = userManager; }

        // GET: Customers/Profile
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var identityUserId = _userManager.GetUserId(User);
            if (identityUserId == null) return Forbid();

            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.IdentityUserId == identityUserId);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // GET: Customers/Edit
        [Authorize]
        public async Task<IActionResult> Edit()
        {
            var identityUserId = _userManager.GetUserId(User);
            if (identityUserId == null) return Forbid();

            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.IdentityUserId == identityUserId);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(Customer model)
        {
            var identityUserId = _userManager.GetUserId(User);
            if (identityUserId == null) return Forbid();
            if (model.IdentityUserId != identityUserId) return BadRequest();

            if (!ModelState.IsValid) return View(model);

            _db.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Profile));
        }

        // Admin area: list all customers
        public async Task<IActionResult> Index()
        {
            var list = await _db.Customers.ToListAsync();
            return View(list);
        }

        // Admin create/edit/delete for Customers
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Customer model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Customers.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var c = await _db.Customers.FindAsync(id);
            if (c == null) return NotFound();
            return View(c);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var c = await _db.Customers.FindAsync(id);
            if (c == null) return NotFound();
            _db.Customers.Remove(c);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
