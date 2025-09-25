using JugueteriaMila.API.Data;
using JugueteriaMila.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JugueteriaMila.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JuguetesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Juguete>>> Get() =>
        await db.Juguetes.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Juguete>> GetById(int id)
    {
        var j = await db.Juguetes.FindAsync(id);
        return j is null ? NotFound() : j;
    }

    [HttpPost]
    public async Task<ActionResult<Juguete>> Post(Juguete j)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        db.Juguetes.Add(j);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = j.Id }, j);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, Juguete j)
    {
        if (id != j.Id) return BadRequest();
        if (!ModelState.IsValid) return BadRequest(ModelState);

        db.Entry(j).State = EntityState.Modified;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var j = await db.Juguetes.FindAsync(id);
        if (j is null) return NotFound();
        db.Juguetes.Remove(j);
        await db.SaveChangesAsync();
        return NoContent(); // 204
    }
}
