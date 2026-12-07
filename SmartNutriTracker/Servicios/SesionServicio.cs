using SmartNutriTracker.Modelos;

namespace SmartNutriTracker.Servicios;

// Sesión sencilla del usuario (Blazor Server). No reemplaza JWT: solo permite
// saber quién está usando la interfaz para dirigirle sus notificaciones.
public class SesionServicio
{
    public int? UsuarioId { get; private set; }
    public string? Nombre { get; private set; }
    public string? Rol { get; private set; }
    public bool Autenticado => UsuarioId.HasValue;

    public bool TieneRol(params string[] roles) =>
        Autenticado &&
        Rol is not null &&
        roles.Contains(Rol, StringComparer.OrdinalIgnoreCase);

    public void Iniciar(Usuario usuario)
    {
        UsuarioId = usuario.Id;
        Nombre = usuario.Nombre;
        Rol = usuario.Rol?.Nombre;
    }

    public void Cerrar()
    {
        UsuarioId = null;
        Nombre = null;
        Rol = null;
    }
}
