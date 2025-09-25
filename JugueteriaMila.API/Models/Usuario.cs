using System.ComponentModel.DataAnnotations;

namespace JugueteriaMila.API.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nombre { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(20)]
    public string Rol { get; set; } = "General"; // Administrador | General

    [Required, StringLength(200)]
    public string Password { get; set; } = "";

    [StringLength(300)]
    public string? Imagen { get; set; }
}
