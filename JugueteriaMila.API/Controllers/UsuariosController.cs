using JugueteriaMila.API.Data;
using JugueteriaMila.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JugueteriaMila.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Usuario>>> Get() =>
        await db.Usuarios.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Usuario>> GetById(int id)
    {
        var u = await db.Usuarios.FindAsync(id);
        return u is null ? NotFound() : u;
    }

    [HttpPost]
    public async Task<ActionResult<Usuario>> Post(Usuario u)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        db.Usuarios.Add(u);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = u.Id }, u);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, Usuario u)
    {
        if (id != u.Id) return BadRequest();
        if (!ModelState.IsValid) return BadRequest(ModelState);

        db.Entry(u).State = EntityState.Modified;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var u = await db.Usuarios.FindAsync(id);
        if (u is null) return NotFound();
        db.Usuarios.Remove(u);
        await db.SaveChangesAsync();
        return NoContent(); // 204
    }
}
