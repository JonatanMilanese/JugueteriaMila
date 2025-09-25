using JugueteriaMila.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JugueteriaMila.API.Controllers;

public record LoginRequest(string Email, string Password);
public record LoginResponse(bool Ok, string? Nombre, string? Email, string? Rol, string? Mensaje);

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest req)
    {
        var user = await db.Usuarios.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == req.Email && u.Password == req.Password);

        if (user is null)
            return Unauthorized(new LoginResponse(false, null, null, null, "Credenciales inválidas"));

        return new LoginResponse(true, user.Nombre, user.Email, user.Rol, null);
    }
}
