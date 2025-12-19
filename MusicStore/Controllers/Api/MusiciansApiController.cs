using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusiciansApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public MusiciansApiController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Musicians.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var m = await _db.Musicians.FindAsync(id);
            return m == null ? NotFound() : Ok(m);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] Musician model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Musicians.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.MusicianId }, model);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] Musician model)
        {
            if (id != model.MusicianId) return BadRequest();
            _db.Entry(model).State = EntityState.Modified;
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!await _db.Musicians.AnyAsync(x => x.MusicianId == id)) return NotFound(); else throw; }
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var m = await _db.Musicians.FindAsync(id);
            if (m == null) return NotFound();
            _db.Musicians.Remove(m);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
