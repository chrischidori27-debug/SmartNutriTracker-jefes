using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNutriTracker.Modelos;

// HU-27, HU-28 y recomendaciones: bandeja de notificaciones interna del sistema.
public partial class Notificacion
{
    [Key]
    public int Id { get; set; }

    // Destinatario. Null = notificación general (visible para todos).
    public int? UsuarioId { get; set; }

    // Estudiante relacionado con una alerta (HU-27).
    public int? EstudianteId { get; set; }

    [StringLength(50)]
    public string Tipo { get; set; } = "info"; // alerta | recordatorio | recomendacion

    [StringLength(20)]
    public string Nivel { get; set; } = "info"; // info | advertencia | peligro

    [StringLength(200)]
    public string Titulo { get; set; } = null!;

    [StringLength(1000)]
    public string Mensaje { get; set; } = null!;

    public bool Leida { get; set; }

    public DateTime Fecha { get; set; }

    public DateTime? FechaLectura { get; set; }

    // Permite evitar alertas/recordatorios duplicados para el mismo día.
    [StringLength(200)]
    public string? Clave { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public virtual Usuario? Usuario { get; set; }

    [ForeignKey(nameof(EstudianteId))]
    public virtual Usuario? Estudiante { get; set; }
}
