using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNutriTracker.Modelos;

public sealed class CitaNutricional
{
    [Key]
    public int Id { get; set; }

    public int EstudianteId { get; set; }

    public int NutricionistaId { get; set; }

    public DateTime FechaHora { get; set; }

    [StringLength(500)]
    public string? Motivo { get; set; }

    [StringLength(20)]
    public string Estado { get; set; } = "Pendiente";

    public DateTime FechaSolicitud { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    [ForeignKey(nameof(EstudianteId))]
    public Usuario Estudiante { get; set; } = null!;

    [ForeignKey(nameof(NutricionistaId))]
    public Usuario Nutricionista { get; set; } = null!;
}
