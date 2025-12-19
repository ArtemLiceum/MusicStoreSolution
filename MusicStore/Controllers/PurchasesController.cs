using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using MusicStore.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace MusicStore.Controllers
{
    public class PurchasesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public PurchasesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // List all purchases (admin)
        public async Task<IActionResult> Index()
        {
            var purchases = await _db.Purchases
                .Include(p => p.Customer)
                .Include(p => p.PurchaseDisks)
                    .ThenInclude(pd => pd.Disk)
                .ToListAsync();
            return View(purchases);
        }

        // GET: Purchases/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var purchase = await _db.Purchases
                .Include(p => p.Customer)
                .Include(p => p.PurchaseDisks)
                    .ThenInclude(pd => pd.Disk)
                .FirstOrDefaultAsync(p => p.PurchaseId == id);

            if (purchase == null) return NotFound();
            return View(purchase);
        }

        // GET: Purchases/My
        [Authorize]
        public async Task<IActionResult> My()
        {
            var customerIdClaim = User.FindFirst("CustomerId")?.Value;
            if (!int.TryParse(customerIdClaim, out var customerId)) return Forbid();

            var purchases = await _db.Purchases
                .Where(p => p.CustomerId == customerId)
                .Include(p => p.PurchaseDisks)
                    .ThenInclude(pd => pd.Disk)
                .ToListAsync();

            return View(purchases);
        }

        [Authorize]
        public async Task<IActionResult> Create()
        {
            ViewBag.Disks = await _db.Disks.ToListAsync();
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(PurchaseCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Disks = await _db.Disks.ToListAsync();
                return View(model);
            }

            var customerIdClaim = User.FindFirst("CustomerId")?.Value;
            if (!int.TryParse(customerIdClaim, out var customerId)) return Forbid();

            var purchase = new Purchase { PurchaseDate = model.PurchaseDate, CustomerId = customerId };
            decimal total = 0m;
            foreach (var it in model.Items)
            {
                var disk = await _db.Disks.FindAsync(it.DiskId);
                if (disk == null) return BadRequest("Invalid disk");
                purchase.PurchaseDisks.Add(new PurchaseDisk { DiskId = disk.DiskId, Quantity = it.Quantity });
                total += disk.Price * it.Quantity;
            }
            purchase.TotalPrice = total;
            _db.Purchases.Add(purchase);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(My));
        }

        // Admin edit/delete similar to others
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _db.Purchases.FindAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var p = await _db.Purchases.FindAsync(id);
            if (p == null) return NotFound();
            _db.Purchases.Remove(p);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }

    public class PurchaseCreateViewModel
    {
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
        public List<PurchaseItemDto> Items { get; set; } = new List<PurchaseItemDto>();
    }

    public class PurchaseCreateDto
    {
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
        public int CustomerId { get; set; }
        public List<PurchaseItemDto> Items { get; set; } = new();
    }

    public class PurchaseUpdateDto
    {
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
        public List<PurchaseItemDto> Items { get; set; } = new();
    }

    public class PurchaseItemDto
    {
        public int DiskId { get; set; }
        public int Quantity { get; set; }
    }
}
