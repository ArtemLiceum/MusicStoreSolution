using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class StylesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public StylesApiController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Styles.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var s = await _db.Styles.FindAsync(id);
            return s == null ? NotFound() : Ok(s);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] Style model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Styles.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.StyleId }, model);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] Style model)
        {
            if (id != model.StyleId) return BadRequest();
            _db.Entry(model).State = EntityState.Modified;
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!await _db.Styles.AnyAsync(x => x.StyleId == id)) return NotFound(); else throw; }
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var s = await _db.Styles.FindAsync(id);
            if (s == null) return NotFound();
            _db.Styles.Remove(s);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
