using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Controllers
{
    public class CompositionsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CompositionsController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Compositions.Include(c => c.Style).Include(c => c.Group).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var c = await _db.Compositions.Include(cmp => cmp.Style).Include(cmp => cmp.Group).FirstOrDefaultAsync(x => x.CompositionId == id);
            if (c == null) return NotFound();
            return View(c);
        }

        [Authorize]
        public async Task<IActionResult> Create()
        {
            ViewBag.Styles = await _db.Styles.ToListAsync();
            ViewBag.Groups = await _db.Groups.ToListAsync();
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(Composition model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Styles = await _db.Styles.ToListAsync();
                ViewBag.Groups = await _db.Groups.ToListAsync();
                return View(model);
            }
            _db.Compositions.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var c = await _db.Compositions.FindAsync(id);
            if (c == null) return NotFound();
            ViewBag.Styles = await _db.Styles.ToListAsync();
            ViewBag.Groups = await _db.Groups.ToListAsync();
            return View(c);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(Composition model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Styles = await _db.Styles.ToListAsync();
                ViewBag.Groups = await _db.Groups.ToListAsync();
                return View(model);
            }
            _db.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var c = await _db.Compositions.FindAsync(id);
            if (c == null) return NotFound();
            return View(c);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var c = await _db.Compositions.FindAsync(id);
            if (c == null) return NotFound();
            _db.Compositions.Remove(c);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
