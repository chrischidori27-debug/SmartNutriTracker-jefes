using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SmartNutriTracker.Modelos;

namespace SmartNutriTracker.Servicios;

// Límites configurables en appsettings.json (sección LimitesAlertas).
public class LimitesAlertas
{
    public decimal CaloriasMaximas { get; set; } = 2500m;
    public decimal CaloriasMinimas { get; set; } = 1200m;
    public decimal PorcentajeGrasaMaximo { get; set; } = 40m;
}

public record EvaluacionAlertasDto(
    int UsuarioId,
    string Estudiante,
    DateOnly Fecha,
    decimal Calorias,
    decimal Proteinas,
    decimal PorcentajeGrasas,
    List<string> Alertas,
    int NotificacionesCreadas);

// HU-27: evalúa los menús registrados y avisa a los docentes cuando un
// estudiante supera (o queda por debajo de) los límites nutricionales.
public class AlertaServicio
{
    private readonly IDbContextFactory<SmartNutriTrackerContext> _contextFactory;
    private readonly NutricionServicio _nutricion;
    private readonly NotificacionServicio _notificaciones;
    private readonly LimitesAlertas _limites;
    private readonly ILogger<AlertaServicio> _logger;

    public AlertaServicio(
        IDbContextFactory<SmartNutriTrackerContext> contextFactory,
        NutricionServicio nutricion,
        NotificacionServicio notificaciones,
        IOptions<LimitesAlertas> limites,
        ILogger<AlertaServicio> logger)
    {
        _contextFactory = contextFactory;
        _nutricion = nutricion;
        _notificaciones = notificaciones;
        _limites = limites.Value;
        _logger = logger;
    }

    public async Task<EvaluacionAlertasDto?> EvaluarAsync(int usuarioId, DateOnly? fecha = null)
    {
        var dia = fecha ?? DateOnly.FromDateTime(DateTime.Today);

        await using var contexto = await _contextFactory.CreateDbContextAsync();

        var estudiante = await contexto.Usuarios
            .AsNoTracking()
            .Where(u => u.Id == usuarioId)
            .Select(u => u.Nombre)
            .FirstOrDefaultAsync();

        if (estudiante == null)
        {
            return null;
        }

        var resumen = await _nutricion.CalcularDiaAsync(usuarioId, dia);
        var alertas = new List<(string Regla, string Nivel, string Titulo, string Mensaje)>();

        if (resumen.Calorias > _limites.CaloriasMaximas)
        {
            alertas.Add((
                "CALORIAS_ALTAS",
                resumen.Calorias > _limites.CaloriasMaximas * 1.2m ? "peligro" : "advertencia",
                "Alerta de hábito no saludable: exceso calórico",
                $"{estudiante} registró {resumen.Calorias:0.##} kcal el {dia:dd/MM/yyyy}, por encima del límite de {_limites.CaloriasMaximas:0} kcal. Se recomienda revisar porciones y acompañar al estudiante."));
        }
        else if (resumen.Calorias > 0 && resumen.Calorias < _limites.CaloriasMinimas)
        {
            alertas.Add((
                "CALORIAS_BAJAS",
                "advertencia",
                "Alerta de hábito no saludable: consumo insuficiente",
                $"{estudiante} registró solo {resumen.Calorias:0.##} kcal el {dia:dd/MM/yyyy} (mínimo recomendado: {_limites.CaloriasMinimas:0} kcal). Puede indicar ayuno o registro incompleto."));
        }

        if (resumen.PorcentajeGrasas > _limites.PorcentajeGrasaMaximo)
        {
            alertas.Add((
                "GRASAS_ALTAS",
                "advertencia",
                "Alerta de hábito no saludable: exceso de grasas",
                $"La dieta de {estudiante} tiene {resumen.PorcentajeGrasas:0.#}% de calorías provenientes de grasas (límite: {_limites.PorcentajeGrasaMaximo:0}%). Revisar frituras y ultraprocesados."));
        }

        var docentes = await contexto.Usuarios
            .AsNoTracking()
            .Where(u => u.Estado && u.Rol.Nombre == "Docente")
            .Select(u => (int?)u.Id)
            .ToListAsync();

        // Si aún no hay docentes registrados, la alerta queda como general.
        var destinatarios = docentes.Count > 0 ? docentes : new List<int?> { null };

        var creadas = 0;

        foreach (var alerta in alertas)
        {
            foreach (var docenteId in destinatarios)
            {
                var creada = await _notificaciones.CrearAsync(
                    docenteId,
                    "alerta",
                    alerta.Titulo,
                    alerta.Mensaje,
                    alerta.Nivel,
                    usuarioId,
                    $"alerta|{alerta.Regla}|{dia:yyyy-MM-dd}|{usuarioId}|{docenteId ?? 0}");

                if (creada)
                {
                    creadas++;
                }
            }
        }

        if (alertas.Count > 0)
        {
            _logger.LogWarning(
                "Alertas HU-27 para {Estudiante} ({Fecha}): {Cantidad}. Notificaciones creadas: {Creadas}.",
                estudiante, dia, alertas.Count, creadas);
        }

        return new EvaluacionAlertasDto(
            usuarioId,
            estudiante,
            dia,
            resumen.Calorias,
            resumen.Proteinas,
            resumen.PorcentajeGrasas,
            alertas.Select(a => a.Titulo).ToList(),
            creadas);
    }

    public async Task<int> EvaluarTodosAsync(DateOnly? fecha = null)
    {
        var dia = fecha ?? DateOnly.FromDateTime(DateTime.Today);

        await using var contexto = await _contextFactory.CreateDbContextAsync();

        var usuarios = await contexto.MenusDiarios
            .AsNoTracking()
            .Where(m => m.Fecha == dia)
            .Select(m => m.UsuarioId)
            .Distinct()
            .ToListAsync();

        var total = 0;

        foreach (var usuarioId in usuarios)
        {
            var resultado = await EvaluarAsync(usuarioId, dia);
            total += resultado?.NotificacionesCreadas ?? 0;
        }

        return total;
    }
}
