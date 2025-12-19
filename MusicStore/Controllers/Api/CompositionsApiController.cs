using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompositionsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public CompositionsApiController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Compositions.Include(c=>c.Style).Include(c=>c.Group).ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var c = await _db.Compositions.Include(cmp=>cmp.Style).Include(cmp=>cmp.Group).FirstOrDefaultAsync(x=>x.CompositionId==id);
            return c == null ? NotFound() : Ok(c);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] Composition model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Compositions.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.CompositionId }, model);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] Composition model)
        {
            if (id != model.CompositionId) return BadRequest();
            _db.Entry(model).State = EntityState.Modified;
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!await _db.Compositions.AnyAsync(x => x.CompositionId == id)) return NotFound(); else throw; }
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var c = await _db.Compositions.FindAsync(id);
            if (c == null) return NotFound();
            _db.Compositions.Remove(c);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
