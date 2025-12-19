using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class DisksApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public DisksApiController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Disks.Include(d=>d.DiskCompositions).ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var d = await _db.Disks.Include(dd=>dd.DiskCompositions).ThenInclude(dc=>dc.Composition).FirstOrDefaultAsync(x=>x.DiskId==id);
            return d == null ? NotFound() : Ok(d);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] Disk model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Disks.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.DiskId }, model);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] Disk model)
        {
            if (id != model.DiskId) return BadRequest();
            _db.Entry(model).State = EntityState.Modified;
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!await _db.Disks.AnyAsync(x => x.DiskId == id)) return NotFound(); else throw; }
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var d = await _db.Disks.FindAsync(id);
            if (d == null) return NotFound();
            _db.Disks.Remove(d);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
