using FinalProjectAPI.Data;
using FinalProjectAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FavoriteFoodsController : ControllerBase
{
    private readonly AppDbContext _context;
    public FavoriteFoodsController(AppDbContext context) => _context = context;

    [HttpGet("{id?}")]
    public async Task<IActionResult> Get(int? id)
    {
        if (id == null || id == 0)
            return Ok(await _context.FavoriteFoods.Take(5).ToListAsync());

        var item = await _context.FavoriteFoods.FindAsync(id.Value);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] FavoriteFood item)
    {
        _context.FavoriteFoods.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] FavoriteFood item)
    {
        if (id != item.Id) return BadRequest("Id mismatch.");
        _context.Entry(item).State = EntityState.Modified;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.FavoriteFoods.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.FavoriteFoods.FindAsync(id);
        if (item == null) return NotFound();
        _context.FavoriteFoods.Remove(item);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
