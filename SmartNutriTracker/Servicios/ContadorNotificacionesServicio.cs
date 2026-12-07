namespace SmartNutriTracker.Servicios;

// Mantiene el número de notificaciones sin leer del menú sin tener que
// recargar la página. El valor siempre se lee desde la base de datos.
public class ContadorNotificacionesServicio
{
    private readonly NotificacionServicio _notificaciones;
    private readonly SesionServicio _sesion;

    public ContadorNotificacionesServicio(
        NotificacionServicio notificaciones,
        SesionServicio sesion)
    {
        _notificaciones = notificaciones;
        _sesion = sesion;
    }

    public int NoLeidas { get; private set; }

    public event Action? Cambio;

    public async Task ActualizarAsync()
    {
        NoLeidas = !_sesion.Autenticado
            ? 0
            : await _notificaciones.ContarNoLeidasAsync(
                _sesion.UsuarioId,
                todas: _sesion.TieneRol("Administrador"));
        Cambio?.Invoke();
    }
}
