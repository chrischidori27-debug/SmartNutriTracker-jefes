using System.Diagnostics;
using System.Text.Json;

namespace SmartNutriTracker.Middleware;

// HU-29: registro global de solicitudes y errores no controlados.
public sealed class RegistroSolicitudesMiddleware
{
    private readonly RequestDelegate _siguiente;
    private readonly ILogger<RegistroSolicitudesMiddleware> _logger;

    public RegistroSolicitudesMiddleware(
        RequestDelegate siguiente,
        ILogger<RegistroSolicitudesMiddleware> logger)
    {
        _siguiente = siguiente;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        var cronometro = Stopwatch.StartNew();

        try
        {
            await _siguiente(contexto);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error no controlado en {Metodo} {Ruta}",
                contexto.Request.Method,
                contexto.Request.Path);

            if (!contexto.Response.HasStarted)
            {
                contexto.Response.Clear();
                contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
                contexto.Response.ContentType = "application/json; charset=utf-8";
                await contexto.Response.WriteAsJsonAsync(new
                {
                    error = "Error interno del servidor.",
                    detalle = ex.Message
                }, JsonSerializerOptions.Default);
            }
        }
        finally
        {
            cronometro.Stop();

            _logger.LogInformation(
                "{Metodo} {Ruta} -> {Estado} ({Miliseconds} ms)",
                contexto.Request.Method,
                contexto.Request.Path,
                contexto.Response.StatusCode,
                cronometro.ElapsedMilliseconds);
        }
    }
}
