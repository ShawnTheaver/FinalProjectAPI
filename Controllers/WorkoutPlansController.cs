using FinalProjectAPI.Data;
using FinalProjectAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutPlansController : ControllerBase
{
    private readonly AppDbContext _context;
    public WorkoutPlansController(AppDbContext context) => _context = context;

    [HttpGet("{id?}")]
    public async Task<IActionResult> Get(int? id)
    {
        if (id == null || id == 0)
            return Ok(await _context.WorkoutPlans.Take(5).ToListAsync());

        var item = await _context.WorkoutPlans.FindAsync(id.Value);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] WorkoutPlan item)
    {
        _context.WorkoutPlans.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] WorkoutPlan item)
    {
        if (id != item.Id) return BadRequest("Id mismatch.");
        _context.Entry(item).State = EntityState.Modified;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.WorkoutPlans.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.WorkoutPlans.FindAsync(id);
        if (item == null) return NotFound();
        _context.WorkoutPlans.Remove(item);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
