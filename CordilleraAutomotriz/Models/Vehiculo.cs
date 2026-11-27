using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace CordilleraAutomotriz.Models;

public class Vehiculo
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Marca { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Modelo { get; set; } = string.Empty;

    [Range(1900, 2100, ErrorMessage = "El año debe estar entre 1900 y 2027.")]
    public int Anio { get; set; }

    [Range(0.01, 999999999)]
    public decimal Precio { get; set; }

    [Precision(18, 2)]

    [Range(0, 2000000, ErrorMessage = "El kilometraje no puede ser negativo.")]
    public int Kilometraje { get; set; }

    [StringLength(500)]
    public string? Descripcion { get; set; }

    public bool Disponible { get; set; } = true;
}