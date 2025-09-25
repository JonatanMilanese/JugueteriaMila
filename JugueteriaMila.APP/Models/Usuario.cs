using System.ComponentModel.DataAnnotations;

namespace JugueteriaMila.APP.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(20)]
    // Valores esperados: "Administrador" | "General"
    public string Rol { get; set; } = "General";

    [Required, StringLength(200)]
    public string Password { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Imagen { get; set; }
}
