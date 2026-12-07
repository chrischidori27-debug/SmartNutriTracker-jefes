using Microsoft.EntityFrameworkCore;

namespace SmartNutriTracker.Modelos;

public partial class SmartNutriTrackerContext
{
    public virtual DbSet<ConsumoAlimento> ConsumosAlimento { get; set; }

    public virtual DbSet<HabitoDiario> HabitosDiarios { get; set; }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConsumoAlimento>(entity =>
        {
            entity.ToTable("ConsumosAlimento");
            entity.HasKey(e => e.Id).HasName("PK_ConsumosAlimento");
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(sysdatetime())");
            entity.HasOne(e => e.Usuario).WithMany()
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConsumosAlimento_Usuarios");
            entity.HasOne(e => e.Alimento).WithMany()
                .HasForeignKey(e => e.AlimentoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConsumosAlimento_Alimentos");
        });

        modelBuilder.Entity<HabitoDiario>(entity =>
        {
            entity.ToTable("HabitosDiarios");
            entity.HasKey(e => e.Id).HasName("PK_HabitosDiarios");
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(sysdatetime())");
            entity.HasOne(e => e.Usuario).WithMany()
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HabitosDiarios_Usuarios");
        });

        modelBuilder.Entity<PerfilEstudiante>(entity =>
        {
            entity.ToTable("PerfilesEstudiante");
            entity.HasKey(e => e.Id).HasName("PK_PerfilesEstudiante");
            entity.Property(e => e.FechaNacimiento).HasColumnType("date");
            entity.Property(e => e.Objetivo).HasMaxLength(50);
            entity.HasOne(e => e.Usuario).WithOne(e => e.PerfilEstudiante)
                .HasForeignKey<PerfilEstudiante>(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PerfilesEstudiante_Usuarios");
        });

        modelBuilder.Entity<HistorialFisico>(entity =>
        {
            entity.ToTable("HistorialFisico");
            entity.HasKey(e => e.Id).HasName("PK_HistorialFisico");
            entity.Property(e => e.Peso).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Altura).HasColumnType("decimal(4, 2)");
            entity.Property(e => e.Imc).HasColumnName("IMC").HasColumnType("decimal(5, 2)");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime2");
            entity.HasOne(e => e.Perfil).WithMany(e => e.Historiales)
                .HasForeignKey(e => e.PerfilId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialFisico_PerfilesEstudiante");
        });
    }
}
