using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class GroupsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public GroupsApiController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Groups.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var g = await _db.Groups.FindAsync(id);
            return g == null ? NotFound() : Ok(g);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] Group model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Groups.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.GroupId }, model);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] Group model)
        {
            if (id != model.GroupId) return BadRequest();
            _db.Entry(model).State = EntityState.Modified;
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!await _db.Groups.AnyAsync(x => x.GroupId == id)) return NotFound(); else throw; }
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var g = await _db.Groups.FindAsync(id);
            if (g == null) return NotFound();
            _db.Groups.Remove(g);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
