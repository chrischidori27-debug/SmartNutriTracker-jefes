using SmartNutriTracker.Servicios;

namespace SmartNutriTracker.Api;

public record EvaluarAlertasRequest(int? UsuarioId, DateOnly? Fecha);

// HU-27, HU-28, HU-29 y HU-32: endpoints de notificaciones, alertas y logs.
public static class NotificacionesEndpoints
{
    public static void MapNotificacionEndpoints(this WebApplication app)
    {
        var notificaciones = app.MapGroup("/api/notificaciones")
            .WithTags("Notificaciones (Equipo 6)");

        notificaciones.MapGet("", async (
            int? usuarioId,
            bool? todas,
            string? tipo,
            NotificacionServicio servicio) =>
        {
            var lista = await servicio.ListarAsync(usuarioId, todas ?? true, tipo);
            return Results.Ok(lista);
        })
        .WithName("ListarNotificaciones")
        .WithSummary("Lista las notificaciones internas (alertas, recordatorios y recomendaciones).")
        .WithDescription("Con todas=false se muestran solo las del usuario y las generales. Filtro opcional por tipo: alerta, recordatorio o recomendacion.")
        .Produces<List<NotificacionDto>>();

        notificaciones.MapGet("/conteo", async (
            int? usuarioId,
            bool? todas,
            NotificacionServicio servicio) =>
        {
            var cantidad = await servicio.ContarNoLeidasAsync(usuarioId, todas ?? false);
            return Results.Ok(new { noLeidas = cantidad });
        })
        .WithName("ContarNotificacionesNoLeidas")
        .WithSummary("Devuelve la cantidad de notificaciones sin leer.")
        .Produces(StatusCodes.Status200OK);

        notificaciones.MapPost("/{id:int}/leida", async (
            int id,
            NotificacionServicio servicio) =>
        {
            var encontrada = await servicio.MarcarLeidaAsync(id);
            return encontrada
                ? Results.Ok(new { ok = true, id })
                : Results.NotFound(new { error = "Notificación no encontrada." });
        })
        .WithName("MarcarNotificacionLeida")
        .WithSummary("Marca una notificación como leída.")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        notificaciones.MapPost("/marcar-todas", async (
            int? usuarioId,
            NotificacionServicio servicio) =>
        {
            var cantidad = await servicio.MarcarTodasLeidasAsync(usuarioId);
            return Results.Ok(new { marcadas = cantidad });
        })
        .WithName("MarcarTodasNotificaciones")
        .WithSummary("Marca como leídas las notificaciones del usuario y las generales.")
        .Produces(StatusCodes.Status200OK);

        notificaciones.MapPost("/recordatorios", async (NotificacionServicio servicio) =>
        {
            var creadas = await servicio.GenerarRecordatoriosDiariosAsync();
            return Results.Ok(new { creadas });
        })
        .WithName("GenerarRecordatoriosDiarios")
        .WithSummary("Genera el recordatorio diario (HU-28) para usuarios sin menú registrado hoy.")
        .Produces(StatusCodes.Status200OK);

        var alertas = app.MapGroup("/api/alertas")
            .WithTags("Alertas de hábitos (Equipo 6)");

        alertas.MapPost("/evaluar", async (
            EvaluarAlertasRequest? request,
            AlertaServicio servicio) =>
        {
            if (request?.UsuarioId is int usuarioId)
            {
                var resultado = await servicio.EvaluarAsync(usuarioId, request.Fecha);

                return resultado is null
                    ? Results.NotFound(new { error = "Estudiante no encontrado." })
                    : Results.Ok(resultado);
            }

            var creadas = await servicio.EvaluarTodosAsync(request?.Fecha);
            return Results.Ok(new { notificacionesCreadas = creadas });
        })
        .WithName("EvaluarAlertas")
        .WithSummary("Evalúa los límites nutricionales (HU-27) y crea alertas para los docentes.")
        .WithDescription("Sin cuerpo evalúa a todos los estudiantes del día de hoy. Con { usuarioId, fecha } evalúa a uno solo.")
        .Produces<EvaluacionAlertasDto>()
        .Produces(StatusCodes.Status404NotFound);

        alertas.MapGet("", async (
            DateOnly? fecha,
            NotificacionServicio servicio) =>
        {
            var lista = await servicio.ListarAsync(null, true, "alerta");

            if (fecha.HasValue)
            {
                lista = lista
                    .Where(n => DateOnly.FromDateTime(n.Fecha) == fecha.Value)
                    .ToList();
            }

            return Results.Ok(lista);
        })
        .WithName("ListarAlertas")
        .WithSummary("Lista las alertas enviadas a los docentes.")
        .Produces<List<NotificacionDto>>();

        var logs = app.MapGroup("/api/logs")
            .WithTags("Logs globales (Equipo 6)");

        logs.MapGet("", (
            int? lineas,
            IHostEnvironment entorno) =>
        {
            var archivo = Path.Combine(
                entorno.ContentRootPath,
                "logs",
                $"smartnutri-{DateTime.Now:yyyyMMdd}.log");

            if (!File.Exists(archivo))
            {
                return Results.Ok(Array.Empty<string>());
            }

            var cantidad = Math.Clamp(lineas ?? 50, 1, 500);
            var ultimas = File.ReadAllLines(archivo).TakeLast(cantidad).ToArray();

            return Results.Ok(ultimas);
        })
        .WithName("VerLogsDelDia")
        .WithSummary("Devuelve las últimas líneas del archivo de log global (HU-29).")
        .Produces<string[]>();
    }
}
