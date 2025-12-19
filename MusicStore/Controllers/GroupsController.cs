using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using MusicStore.Models;
using Microsoft.AspNetCore.Authorization;

namespace MusicStore.Controllers
{
    public class GroupsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public GroupsController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Groups.ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var g = await _db.Groups.Include(x => x.Compositions).FirstOrDefaultAsync(x => x.GroupId == id);
            if (g == null) return NotFound();
            return View(g);
        }

        [Authorize]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(Group model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Groups.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var g = await _db.Groups.FindAsync(id);
            if (g == null) return NotFound();
            return View(g);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(Group model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var g = await _db.Groups.FindAsync(id);
            if (g == null) return NotFound();
            return View(g);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var g = await _db.Groups.FindAsync(id);
            if (g == null) return NotFound();
            _db.Groups.Remove(g);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
