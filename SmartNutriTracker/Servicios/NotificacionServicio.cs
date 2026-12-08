using Microsoft.EntityFrameworkCore;
using SmartNutriTracker.Modelos;

namespace SmartNutriTracker.Servicios;

public record NotificacionDto(
    int Id,
    int? UsuarioId,
    int? EstudianteId,
    string Tipo,
    string Nivel,
    string Titulo,
    string Mensaje,
    bool Leida,
    DateTime Fecha,
    string? DestinatarioNombre,
    string? EstudianteNombre);

// HU-28: bandeja de notificaciones internas y recordatorios diarios.
public class NotificacionServicio
{
    private readonly IDbContextFactory<SmartNutriTrackerContext> _contextFactory;
    private readonly ILogger<NotificacionServicio> _logger;

    public NotificacionServicio(
        IDbContextFactory<SmartNutriTrackerContext> contextFactory,
        ILogger<NotificacionServicio> logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }

    // Devuelve false si ya existía una notificación con la misma clave.
    public async Task<bool> CrearAsync(
        int? usuarioId,
        string tipo,
        string titulo,
        string mensaje,
        string nivel = "info",
        int? estudianteId = null,
        string? clave = null)
    {
        await using var contexto = await _contextFactory.CreateDbContextAsync();

        if (!string.IsNullOrWhiteSpace(clave) &&
            await contexto.Notificaciones.AnyAsync(n => n.Clave == clave))
        {
            return false;
        }

        contexto.Notificaciones.Add(new Notificacion
        {
            UsuarioId = usuarioId,
            EstudianteId = estudianteId,
            Tipo = Recortar(tipo, 50) ?? "info",
            Nivel = Recortar(nivel, 20) ?? "info",
            Titulo = Recortar(titulo, 200) ?? titulo,
            Mensaje = Recortar(mensaje, 1000) ?? mensaje,
            Leida = false,
            Fecha = DateTime.Now,
            Clave = Recortar(clave, 200)
        });

        await contexto.SaveChangesAsync();

        _logger.LogInformation(
            "Notificación creada ({Tipo}/{Nivel}) para el usuario {UsuarioId}: {Titulo}",
            tipo, nivel, usuarioId ?? 0, titulo);

        return true;
    }

    public async Task<List<NotificacionDto>> ListarAsync(
        int? usuarioId = null, bool todas = true, string? tipo = null)
    {
        await using var contexto = await _contextFactory.CreateDbContextAsync();

        IQueryable<Notificacion> consulta = contexto.Notificaciones
            .AsNoTracking()
            .Include(n => n.Usuario)
            .Include(n => n.Estudiante);

        // "todas = false" muestra únicamente las del usuario + las generales.
        if (!todas)
        {
            consulta = usuarioId.HasValue
                ? consulta.Where(n => n.UsuarioId == usuarioId.Value || n.UsuarioId == null)
                : consulta.Where(n => n.UsuarioId == null);
        }

        if (!string.IsNullOrWhiteSpace(tipo))
        {
            consulta = consulta.Where(n => n.Tipo == tipo);
        }

        var lista = await consulta
            .OrderByDescending(n => n.Fecha)
            .ThenByDescending(n => n.Id)
            .ToListAsync();

        return lista.Select(n => new NotificacionDto(
            n.Id,
            n.UsuarioId,
            n.EstudianteId,
            n.Tipo,
            n.Nivel,
            n.Titulo,
            n.Mensaje,
            n.Leida,
            n.Fecha,
            n.Usuario?.Nombre,
            n.Estudiante?.Nombre)).ToList();
    }

    public async Task<int> ContarNoLeidasAsync(int? usuarioId, bool todas = false)
    {
        await using var contexto = await _contextFactory.CreateDbContextAsync();

        var consulta = contexto.Notificaciones.AsNoTracking().Where(n => !n.Leida);

        if (!todas)
        {
            consulta = usuarioId.HasValue
                ? consulta.Where(n => n.UsuarioId == usuarioId.Value || n.UsuarioId == null)
                : consulta.Where(n => n.UsuarioId == null);
        }

        return await consulta.CountAsync();
    }

    public async Task<bool> MarcarLeidaAsync(
        int id, int? usuarioId = null, bool puedeVerTodas = false)
    {
        await using var contexto = await _contextFactory.CreateDbContextAsync();

        var notificacion = await contexto.Notificaciones.FindAsync(id);
        if (notificacion == null ||
            (!puedeVerTodas && notificacion.UsuarioId != usuarioId && notificacion.UsuarioId is not null))
        {
            return false;
        }

        if (!notificacion.Leida)
        {
            notificacion.Leida = true;
            notificacion.FechaLectura = DateTime.Now;
            await contexto.SaveChangesAsync();
            _logger.LogInformation("Notificación {Id} marcada como leída.", id);
        }

        return true;
    }

    public async Task<int> MarcarTodasLeidasAsync(int? usuarioId, bool todas = false)
    {
        await using var contexto = await _contextFactory.CreateDbContextAsync();

        var consulta = contexto.Notificaciones.Where(n => !n.Leida);

        if (!todas)
        {
            consulta = usuarioId.HasValue
                ? consulta.Where(n => n.UsuarioId == usuarioId.Value || n.UsuarioId == null)
                : consulta.Where(n => n.UsuarioId == null);
        }

        var pendientes = await consulta.ToListAsync();

        foreach (var notificacion in pendientes)
        {
            notificacion.Leida = true;
            notificacion.FechaLectura = DateTime.Now;
        }

        await contexto.SaveChangesAsync();
        _logger.LogInformation("Se marcaron {Cantidad} notificaciones como leídas.", pendientes.Count);

        return pendientes.Count;
    }

    // HU-28: crea un recordatorio por cada usuario que no registró menú hoy.
    public async Task<int> GenerarRecordatoriosDiariosAsync()
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);

        await using var contexto = await _contextFactory.CreateDbContextAsync();

        var usuarios = await contexto.Usuarios
            .AsNoTracking()
            .Where(u => u.Estado)
            .Select(u => new { u.Id, u.Nombre })
            .ToListAsync();

        var conMenu = await contexto.MenusDiarios
            .Where(m => m.Fecha == hoy)
            .Select(m => m.UsuarioId)
            .Distinct()
            .ToListAsync();

        var creadas = 0;

        foreach (var usuario in usuarios.Where(u => !conMenu.Contains(u.Id)))
        {
            var creada = await CrearAsync(
                usuario.Id,
                "recordatorio",
                "Recordatorio diario de registro",
                $"Hola {usuario.Nombre}: aún no registras tu menú de hoy. Regístralo para mantener tu seguimiento nutricional.",
                "info",
                clave: $"recordatorio|{hoy:yyyy-MM-dd}|{usuario.Id}");

            if (creada)
            {
                creadas++;
            }
        }

        _logger.LogInformation(
            "Recordatorios diarios generados: {Cantidad} ({Fecha}).", creadas, hoy);

        return creadas;
    }

    private static string? Recortar(string? texto, int max) =>
        texto != null && texto.Length > max ? texto[..max] : texto;
}
