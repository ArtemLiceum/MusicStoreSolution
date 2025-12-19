using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchasesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public PurchasesApiController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Purchases.Include(p=>p.PurchaseDisks).ThenInclude(pd=>pd.Disk).Include(p=>p.Customer).ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await _db.Purchases.Include(p=>p.PurchaseDisks).ThenInclude(pd=>pd.Disk).Include(p=>p.Customer).FirstOrDefaultAsync(x=>x.PurchaseId==id);
            return p == null ? NotFound() : Ok(p);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] PurchaseCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var customer = await _db.Customers.FindAsync(dto.CustomerId);
            if (customer == null) return BadRequest("Invalid customer id");
            var purchase = new Purchase { PurchaseDate = dto.PurchaseDate, CustomerId = dto.CustomerId };
            decimal total = 0m;
            foreach(var it in dto.Items)
            {
                var d = await _db.Disks.FindAsync(it.DiskId);
                if (d == null) return BadRequest($"Invalid disk {it.DiskId}");
                purchase.PurchaseDisks.Add(new PurchaseDisk { DiskId = d.DiskId, Quantity = it.Quantity });
                total += d.Price * it.Quantity;
            }
            purchase.TotalPrice = total;
            _db.Purchases.Add(purchase);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = purchase.PurchaseId }, purchase);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] PurchaseUpdateDto dto)
        {
            var p = await _db.Purchases.Include(x=>x.PurchaseDisks).FirstOrDefaultAsync(x=>x.PurchaseId==id);
            if (p==null) return NotFound();
            p.PurchaseDate = dto.PurchaseDate;
            p.PurchaseDisks.Clear();
            decimal total=0m;
            foreach(var it in dto.Items)
            {
                var d = await _db.Disks.FindAsync(it.DiskId);
                if (d==null) return BadRequest($"Invalid disk {it.DiskId}");
                p.PurchaseDisks.Add(new PurchaseDisk{DiskId=d.DiskId, Quantity=it.Quantity});
                total+=d.Price*it.Quantity;
            }
            p.TotalPrice = total;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _db.Purchases.FindAsync(id);
            if (p==null) return NotFound();
            _db.Purchases.Remove(p);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
