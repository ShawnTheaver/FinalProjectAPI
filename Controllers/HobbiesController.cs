using FinalProjectAPI.Data;
using FinalProjectAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HobbiesController : ControllerBase
{
    private readonly AppDbContext _context;
    public HobbiesController(AppDbContext context) => _context = context;

    [HttpGet("{id?}")]
    public async Task<IActionResult> Get(int? id)
    {
        if (id == null || id == 0)
            return Ok(await _context.Hobbies.Take(5).ToListAsync());

        var item = await _context.Hobbies.FindAsync(id.Value);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Hobby item)
    {
        _context.Hobbies.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Hobby item)
    {
        if (id != item.Id) return BadRequest("Id mismatch.");
        _context.Entry(item).State = EntityState.Modified;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Hobbies.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Hobbies.FindAsync(id);
        if (item == null) return NotFound();
        _context.Hobbies.Remove(item);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
