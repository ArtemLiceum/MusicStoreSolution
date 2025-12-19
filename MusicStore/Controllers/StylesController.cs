using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Controllers
{
    public class StylesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public StylesController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Styles.ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var s = await _db.Styles.Include(x => x.Compositions).FirstOrDefaultAsync(x => x.StyleId == id);
            if (s == null) return NotFound();
            return View(s);
        }

        [Authorize]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(Style model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Styles.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var s = await _db.Styles.FindAsync(id);
            if (s == null) return NotFound();
            return View(s);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(Style model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var s = await _db.Styles.FindAsync(id);
            if (s == null) return NotFound();
            return View(s);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var s = await _db.Styles.FindAsync(id);
            if (s == null) return NotFound();
            _db.Styles.Remove(s);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
