using System.Security.Claims;
using SmartNutriTracker.Servicios;

namespace SmartNutriTracker.Api
{
    public static class RecomendacionesEndpoints
    {
        public static void MapRecomendacionesEndpoints(this WebApplication app)
        {
            var grupo = app.MapGroup("/api/recomendaciones")
                .RequireAuthorization(policy =>
                    policy.RequireRole("Estudiante", "Nutricionista", "Administrador"))
                .WithTags("Recomendaciones Inteligentes (Equipo 5)");

            grupo.MapGet("/generar", async (
                decimal pesoKg,
                decimal altura,
                int edad,
                string sexo,
                ObjetivoNutricional? objetivo,
                int? usuarioId,
                ClaimsPrincipal principal,
                RecomendacionServicio servicio) =>
            {
                try
                {
                    if (principal.IsInRole("Estudiante"))
                    {
                        var idPropio = principal.FindFirstValue(ClaimTypes.NameIdentifier);
                        if (!int.TryParse(idPropio, out var estudianteId))
                        {
                            return Results.Unauthorized();
                        }

                        usuarioId = estudianteId;
                    }

                    var plan = await servicio.GenerarRecomendacionAsync(
                        pesoKg, altura, edad, sexo, objetivo, usuarioId);
                    return Results.Ok(plan);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithName("GenerarRecomendacionMenu")
            .WithSummary("Genera un menú saludable personalizado según IMC, edad, sexo y objetivo (HU-23, HU-24, HU-25, HU-26).")
            .WithDescription("El parámetro opcional usuarioId dirige a ese usuario la notificación resumida de la recomendación.")
            .Produces<PlanRecomendacionDto>()
            .Produces(StatusCodes.Status400BadRequest);
        }
    }
}