using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SmartNutriTracker.Modelos;

[Index(nameof(PerfilId), nameof(FechaRegistro), Name = "IX_HistorialFisico_Perfil_Fecha")]
public class HistorialFisico
{
    [Key]
    public int Id { get; set; }

    public int PerfilId { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal Peso { get; set; }

    [Column(TypeName = "decimal(4, 2)")]
    public decimal Altura { get; set; }

    [Column("IMC", TypeName = "decimal(5, 2)")]
    public decimal Imc { get; set; }

    public DateTime FechaRegistro { get; set; }

    [ForeignKey(nameof(PerfilId))]
    public virtual PerfilEstudiante Perfil { get; set; } = null!;
}
