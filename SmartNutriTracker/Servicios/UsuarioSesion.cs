namespace SmartNutriTracker.Servicios;

public sealed class UsuarioSesion
{
    private readonly SesionServicio _sesion;

    public UsuarioSesion(SesionServicio sesion)
    {
        _sesion = sesion;
    }

    public int UsuarioId => _sesion.UsuarioId ?? 0;
    public string? Nombre => _sesion.Nombre;
    public string? Rol => _sesion.Rol;
    public bool EstaAutenticado => _sesion.Autenticado;
    public bool TieneRol(params string[] roles) => _sesion.TieneRol(roles);
}
