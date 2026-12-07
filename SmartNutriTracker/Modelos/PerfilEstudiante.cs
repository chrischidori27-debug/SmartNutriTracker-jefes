using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SmartNutriTracker.Modelos;

[Index(nameof(UsuarioId), Name = "UQ_PerfilesEstudiante_UsuarioId", IsUnique = true)]
public class PerfilEstudiante
{
    [Key]
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    [Column(TypeName = "date")]
    public DateOnly FechaNacimiento { get; set; }

    [StringLength(50)]
    public string Objetivo { get; set; } = "";

    [ForeignKey(nameof(UsuarioId))]
    public virtual Usuario Usuario { get; set; } = null!;

    public virtual ICollection<HistorialFisico> Historiales { get; set; } = new List<HistorialFisico>();
}
