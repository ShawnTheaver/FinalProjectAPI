using FinalProjectAPI.Data;
using FinalProjectAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamMembersController : ControllerBase
{
    private readonly AppDbContext _context;
    public TeamMembersController(AppDbContext context) => _context = context;

    // GET: api/TeamMembers/{id?}
    [HttpGet("{id?}")]
    public async Task<IActionResult> Get(int? id)
    {
        if (id == null || id == 0)
            return Ok(await _context.TeamMembers.Take(5).ToListAsync());

        var item = await _context.TeamMembers.FindAsync(id.Value);
        return item is null ? NotFound() : Ok(item);
    }

    // POST: api/TeamMembers
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] TeamMember item)
    {
        _context.TeamMembers.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    // PUT: api/TeamMembers/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] TeamMember item)
    {
        if (id != item.Id) return BadRequest("Id mismatch.");
        _context.Entry(item).State = EntityState.Modified;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.TeamMembers.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    // DELETE: api/TeamMembers/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.TeamMembers.FindAsync(id);
        if (item == null) return NotFound();

        _context.TeamMembers.Remove(item);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
