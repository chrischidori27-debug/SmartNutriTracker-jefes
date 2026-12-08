using SmartNutriTracker.Servicios;

namespace SmartNutriTracker.Api;

public sealed record InicioSesionRequest(string Correo, string Contrasena);
public sealed record RegistroEstudianteRequest(
    string Nombre,
    string Correo,
    string Contrasena);
public sealed record TokenRespuesta(string AccessToken, string TokenType, DateTime ExpiresAt);

public static class AutenticacionEndpoints
{
    public static void MapAutenticacionEndpoints(this WebApplication app)
    {
        var auth = app.MapGroup("/api/auth")
            .AllowAnonymous()
            .WithTags("Autenticación");

        auth.MapPost("/login", async (
            InicioSesionRequest request,
            UsuarioServicio usuarios,
            JwtTokenService tokens) =>
        {
            var usuario = await usuarios.IniciarSesionAsync(request.Correo, request.Contrasena);
            if (usuario is null)
            {
                return Results.Unauthorized();
            }

            var (token, expira) = tokens.CrearToken(usuario);
            return Results.Ok(new TokenRespuesta(token, "Bearer", expira));
        })
        .WithName("IniciarSesionApi")
        .WithSummary("Valida las credenciales y emite un token JWT.")
        .Produces<TokenRespuesta>()
        .Produces(StatusCodes.Status401Unauthorized);

        auth.MapPost("/registro", async (
            RegistroEstudianteRequest request,
            UsuarioServicio usuarios) =>
        {
            var resultado = await usuarios.RegistrarAsync(
                request.Nombre,
                request.Correo,
                request.Contrasena,
                "Estudiante");

            return resultado.Exito
                ? Results.Created("/api/auth/login", new { mensaje = resultado.Mensaje })
                : Results.BadRequest(new { error = resultado.Mensaje });
        })
        .WithName("RegistrarEstudianteApi")
        .WithSummary("Registra una cuenta de estudiante. Las cuentas de personal las crea un administrador.")
        .Produces(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest);
    }
}
