using System.Security.Claims;
using SmartNutriTracker.Servicios;

namespace SmartNutriTracker.Api;

public record EvaluarAlertasRequest(int? UsuarioId, DateOnly? Fecha);

public static class NotificacionesEndpoints
{
    public static void MapNotificacionEndpoints(this WebApplication app)
    {
        var notificaciones = app.MapGroup("/api/notificaciones")
            .RequireAuthorization()
            .WithTags("Notificaciones (Equipo 6)");

        notificaciones.MapGet("", async (
            int? usuarioId,
            bool? todas,
            string? tipo,
            ClaimsPrincipal principal,
            NotificacionServicio servicio) =>
        {
            if (!TryGetUsuarioId(principal, out var usuarioAutenticado))
            {
                return Results.Unauthorized();
            }

            var esAdministrador = principal.IsInRole("Administrador");
            var verTodas = esAdministrador && (todas ?? true);
            var lista = await servicio.ListarAsync(
                esAdministrador ? usuarioId : usuarioAutenticado,
                verTodas,
                tipo);
            return Results.Ok(lista);
        })
        .WithName("ListarNotificaciones")
        .WithSummary("Lista las notificaciones propias o, para administradores, las de todos los usuarios.")
        .Produces<List<NotificacionDto>>();

        notificaciones.MapGet("/conteo", async (
            bool? todas,
            ClaimsPrincipal principal,
            NotificacionServicio servicio) =>
        {
            if (!TryGetUsuarioId(principal, out var usuarioId))
            {
                return Results.Unauthorized();
            }

            var verTodas = principal.IsInRole("Administrador") && (todas ?? false);
            var cantidad = await servicio.ContarNoLeidasAsync(usuarioId, verTodas);
            return Results.Ok(new { noLeidas = cantidad });
        })
        .WithName("ContarNotificacionesNoLeidas")
        .WithSummary("Devuelve la cantidad de notificaciones sin leer del usuario autenticado.")
        .Produces(StatusCodes.Status200OK);

        notificaciones.MapPost("/{id:int}/leida", async (
            int id,
            ClaimsPrincipal principal,
            NotificacionServicio servicio) =>
        {
            if (!TryGetUsuarioId(principal, out var usuarioId))
            {
                return Results.Unauthorized();
            }

            var encontrada = await servicio.MarcarLeidaAsync(
                id,
                usuarioId,
                principal.IsInRole("Administrador"));
            return encontrada
                ? Results.Ok(new { ok = true, id })
                : Results.NotFound(new { error = "Notificación no encontrada." });
        })
        .WithName("MarcarNotificacionLeida")
        .WithSummary("Marca como leída una notificación propia o general.")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        notificaciones.MapPost("/marcar-todas", async (
            ClaimsPrincipal principal,
            NotificacionServicio servicio) =>
        {
            if (!TryGetUsuarioId(principal, out var usuarioId))
            {
                return Results.Unauthorized();
            }

            var esAdministrador = principal.IsInRole("Administrador");
            var cantidad = await servicio.MarcarTodasLeidasAsync(
                usuarioId,
                esAdministrador);
            return Results.Ok(new { marcadas = cantidad });
        })
        .WithName("MarcarTodasNotificaciones")
        .WithSummary("Marca como leídas las notificaciones propias o todas si es administrador.")
        .Produces(StatusCodes.Status200OK);

        notificaciones.MapPost("/recordatorios", async (
            NotificacionServicio servicio) =>
        {
            var creadas = await servicio.GenerarRecordatoriosDiariosAsync();
            return Results.Ok(new { creadas });
        })
        .RequireAuthorization(policy => policy.RequireRole("Administrador"))
        .WithName("GenerarRecordatoriosDiarios")
        .WithSummary("Genera recordatorios diarios para usuarios sin menú registrado.")
        .Produces(StatusCodes.Status200OK);

        var alertas = app.MapGroup("/api/alertas")
            .RequireAuthorization(policy =>
                policy.RequireRole("Administrador", "Docente", "Nutricionista"))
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
        .RequireAuthorization(policy => policy.RequireRole("Administrador", "Nutricionista"))
        .WithName("EvaluarAlertas")
        .WithSummary("Evalúa los límites nutricionales y crea alertas para los docentes.")
        .WithDescription("Sin cuerpo evalúa todos los registros del día. Con { usuarioId, fecha } evalúa un estudiante.")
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
        .WithSummary("Lista las alertas enviadas a los docentes autorizados.")
        .Produces<List<NotificacionDto>>();

        var logs = app.MapGroup("/api/logs")
            .RequireAuthorization(policy => policy.RequireRole("Administrador"))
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
        .WithSummary("Devuelve las últimas líneas del archivo de log global (solo administradores).")
        .Produces<string[]>();
    }

    private static bool TryGetUsuarioId(ClaimsPrincipal principal, out int usuarioId) =>
        int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out usuarioId);
}
