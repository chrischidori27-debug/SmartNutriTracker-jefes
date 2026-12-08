using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmartNutriTracker.Modelos;

namespace SmartNutriTracker.Servicios;

public sealed record UsuarioCitaDto(int Id, string Nombre);

public sealed record CitaNutricionalDto(
    int Id,
    string Estudiante,
    string Nutricionista,
    DateTime FechaHora,
    string? Motivo,
    string Estado,
    DateTime FechaSolicitud);

public sealed class CitaNutricionalServicio(
    IDbContextFactory<SmartNutriTrackerContext> contextFactory)
{
    public async Task<List<UsuarioCitaDto>> ListarNutricionistasAsync()
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        return await context.Usuarios
            .AsNoTracking()
            .Where(usuario => usuario.Estado && usuario.Rol.Nombre == "Nutricionista")
            .OrderBy(usuario => usuario.Nombre)
            .Select(usuario => new UsuarioCitaDto(usuario.Id, usuario.Nombre))
            .ToListAsync();
    }

    public async Task<List<CitaNutricionalDto>> ListarAsync(int usuarioId, string rol)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var citas = context.CitasNutricionales
            .AsNoTracking()
            .Include(cita => cita.Estudiante)
            .Include(cita => cita.Nutricionista)
            .AsQueryable();

        if (rol.Equals("Estudiante", StringComparison.OrdinalIgnoreCase))
        {
            citas = citas.Where(cita => cita.EstudianteId == usuarioId);
        }
        else if (rol.Equals("Nutricionista", StringComparison.OrdinalIgnoreCase))
        {
            citas = citas.Where(cita => cita.NutricionistaId == usuarioId);
        }
        else if (!rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("Este rol no puede consultar citas nutricionales.");
        }

        return await citas
            .OrderBy(cita => cita.FechaHora)
            .Select(cita => new CitaNutricionalDto(
                cita.Id,
                cita.Estudiante.Nombre,
                cita.Nutricionista.Nombre,
                cita.FechaHora,
                cita.Motivo,
                cita.Estado,
                cita.FechaSolicitud))
            .ToListAsync();
    }

    public async Task<(bool Exito, string Mensaje)> SolicitarAsync(
        int estudianteId,
        int nutricionistaId,
        DateTime fechaHora,
        string? motivo)
    {
        if (fechaHora <= DateTime.Now)
        {
            return (false, "Selecciona una fecha y hora futuras.");
        }

        if (motivo?.Trim().Length > 500)
        {
            return (false, "El motivo no puede superar los 500 caracteres.");
        }

        await using var context = await contextFactory.CreateDbContextAsync();
        var estudianteValido = await context.Usuarios.AnyAsync(usuario =>
            usuario.Id == estudianteId &&
            usuario.Estado &&
            usuario.Rol.Nombre == "Estudiante");
        if (!estudianteValido)
        {
            return (false, "No se encontró una cuenta de estudiante activa.");
        }

        var nutricionistaValido = await context.Usuarios.AnyAsync(usuario =>
            usuario.Id == nutricionistaId &&
            usuario.Estado &&
            usuario.Rol.Nombre == "Nutricionista");
        if (!nutricionistaValido)
        {
            return (false, "Selecciona un nutricionista activo.");
        }

        var horarioOcupado = await context.CitasNutricionales.AnyAsync(cita =>
            cita.NutricionistaId == nutricionistaId &&
            cita.FechaHora == fechaHora &&
            cita.Estado != "Rechazada" &&
            cita.Estado != "Cancelada");
        if (horarioOcupado)
        {
            return (false, "El nutricionista ya tiene una cita en ese horario.");
        }

        context.CitasNutricionales.Add(new CitaNutricional
        {
            EstudianteId = estudianteId,
            NutricionistaId = nutricionistaId,
            FechaHora = fechaHora,
            Motivo = string.IsNullOrWhiteSpace(motivo) ? null : motivo.Trim(),
            Estado = "Pendiente",
            FechaSolicitud = DateTime.Now
        });

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return (false, "El nutricionista ya tiene una cita en ese horario.");
        }

        return (true, "Solicitud de cita enviada.");
    }

    public async Task<(bool Exito, string Mensaje)> CambiarEstadoAsync(
        int citaId,
        int usuarioId,
        string rol,
        string nuevoEstado)
    {
        var esEstudiante = string.Equals(rol, "Estudiante", StringComparison.OrdinalIgnoreCase);
        var esNutricionista = string.Equals(rol, "Nutricionista", StringComparison.OrdinalIgnoreCase);
        var esAdministrador = string.Equals(rol, "Administrador", StringComparison.OrdinalIgnoreCase);
        var estadoPermitido = esEstudiante
            ? nuevoEstado == "Cancelada"
            : (esNutricionista || esAdministrador) &&
              nuevoEstado is ("Confirmada" or "Rechazada" or "Cancelada");

        if (!estadoPermitido)
        {
            return (false, "No tienes permiso para cambiar el estado de esta cita.");
        }

        await using var context = await contextFactory.CreateDbContextAsync();
        var cita = await context.CitasNutricionales
            .SingleOrDefaultAsync(item => item.Id == citaId);
        if (cita is null)
        {
            return (false, "No se encontró la cita.");
        }

        if ((esEstudiante && cita.EstudianteId != usuarioId) ||
            (esNutricionista && cita.NutricionistaId != usuarioId))
        {
            return (false, "No tienes permiso para cambiar esta cita.");
        }

        var transicionValida = nuevoEstado switch
        {
            "Confirmada" or "Rechazada" => cita.Estado == "Pendiente",
            "Cancelada" => cita.Estado is "Pendiente" or "Confirmada",
            _ => false
        };
        if (!transicionValida)
        {
            return (false, "La cita ya no admite ese cambio de estado.");
        }

        cita.Estado = nuevoEstado;
        cita.FechaActualizacion = DateTime.Now;
        await context.SaveChangesAsync();

        return (true, $"Cita {nuevoEstado.ToLowerInvariant()}.");
    }
}
