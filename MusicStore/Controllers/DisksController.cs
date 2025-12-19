using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using MusicStore.Models;
using Microsoft.AspNetCore.Authorization;

namespace MusicStore.Controllers
{
    public class DisksController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DisksController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var disks = await _db.Disks.Include(d => d.DiskCompositions).ToListAsync();
            return View(disks);
        }

        public async Task<IActionResult> Details(int id)
        {
            var disk = await _db.Disks
                .Include(d => d.DiskCompositions)
                    .ThenInclude(dc => dc.Composition)
                .FirstOrDefaultAsync(d => d.DiskId == id);
            if (disk == null) return NotFound();
            return View(disk);
        }

        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(Disk model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Disks.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var disk = await _db.Disks.FindAsync(id);
            if (disk == null) return NotFound();
            return View(disk);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(Disk model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var disk = await _db.Disks.FindAsync(id);
            if (disk == null) return NotFound();
            return View(disk);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var disk = await _db.Disks.FindAsync(id);
            if (disk == null) return NotFound();
            _db.Disks.Remove(disk);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
