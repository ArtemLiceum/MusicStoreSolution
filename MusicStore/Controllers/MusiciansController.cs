using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using MusicStore.Models;
using Microsoft.AspNetCore.Authorization;

namespace MusicStore.Controllers
{
    public class MusiciansController : Controller
    {
        private readonly ApplicationDbContext _db;
        public MusiciansController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Musicians.ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var m = await _db.Musicians.Include(x => x.Groups).FirstOrDefaultAsync(x => x.MusicianId == id);
            if (m == null) return NotFound();
            return View(m);
        }

        [Authorize]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(Musician model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Musicians.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var m = await _db.Musicians.FindAsync(id);
            if (m == null) return NotFound();
            return View(m);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(Musician model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var m = await _db.Musicians.FindAsync(id);
            if (m == null) return NotFound();
            return View(m);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var m = await _db.Musicians.FindAsync(id);
            if (m == null) return NotFound();
            _db.Musicians.Remove(m);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
