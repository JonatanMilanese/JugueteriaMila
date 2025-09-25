using JugueteriaMila.API.Data;
using JugueteriaMila.API.Models;
using Microsoft.EntityFrameworkCore;

namespace JugueteriaMila.API.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Crea el esquema si no existe (sin migraciones)
        await ctx.Database.EnsureCreatedAsync();

        // Base pública para imágenes (Development/Production)
        var baseUrl = config["PublicBaseUrl"];
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            // fallback razonable en desarrollo
            baseUrl = "https://localhost:7080/";
        }
        baseUrl = baseUrl.TrimEnd('/') + "/";

        // ----------------------------
        // SEED USUARIOS (si no hay)
        // ----------------------------
        if (!await ctx.Usuarios.AnyAsync())
        {
            ctx.Usuarios.AddRange(
                new Usuario
                {
                    Nombre = "**Nombre**",
                    Email = "**mail**@**extension**.com",
                    Rol = "**Rol**",
                    Password = "**pasword**",
                    Imagen = $"{baseUrl}images/usuarios/**imagen**.png"
                },
                new Usuario
                {
                    Nombre = "**Nombre**",
                    Email = "**mail**@**extension**.com",
                    Rol = "**Rol**",
                    Password = "**pasword**",
                    Imagen = $"{baseUrl}images/usuarios/**imagen**.png"
                }
            );
        }

        // ----------------------------
        // SEED JUGUETES (si no hay)
        // ----------------------------
        if (!await ctx.Juguetes.AnyAsync())
        {
            ctx.Juguetes.AddRange(
                new Juguete
                {
                    Nombre = "Auto de Carrera",
                    Categoria = "Vehículos",
                    Precio = 14999m,
                    Stock = 8,
                    Imagen = $"{baseUrl}images/juguetes/auto.png",
                    Descripcion = "Auto deportivo a fricción."
                },
                new Juguete
                {
                    Nombre = "Bloques",
                    Categoria = "Didáctico",
                    Precio = 31999m,
                    Stock = 12,
                    Imagen = $"{baseUrl}images/juguetes/bloques.png",
                    Descripcion = "Set de bloques de construcción."
                }
            );
        }

        // ----------------------------
        // NORMALIZACIÓN DE RUTAS DE IMAGEN
        // (si hay registros previos con rutas relativas)
        // ----------------------------
        var usuariosSinHttp = await ctx.Usuarios
            .Where(u => u.Imagen != null && !u.Imagen.StartsWith("http"))
            .ToListAsync();

        foreach (var u in usuariosSinHttp)
        {
            var path = u.Imagen.TrimStart('/');
            u.Imagen = $"{baseUrl}{path}";
        }

        var juguetesSinHttp = await ctx.Juguetes
            .Where(j => j.Imagen != null && !j.Imagen.StartsWith("http"))
            .ToListAsync();

        foreach (var j in juguetesSinHttp)
        {
            var path = j.Imagen.TrimStart('/');
            j.Imagen = $"{baseUrl}{path}";
        }

        await ctx.SaveChangesAsync();
    }
}
