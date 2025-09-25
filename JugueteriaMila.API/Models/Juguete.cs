using System.ComponentModel.DataAnnotations;

namespace JugueteriaMila.API.Models;

public class Juguete
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nombre { get; set; } = "";

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [Required, StringLength(80)]
    public string Categoria { get; set; } = "";

    [StringLength(300)]
    public string? Imagen { get; set; }
}
