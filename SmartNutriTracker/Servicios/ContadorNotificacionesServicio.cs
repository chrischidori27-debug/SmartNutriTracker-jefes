namespace SmartNutriTracker.Servicios;

// Mantiene el número de notificaciones sin leer del menú sin tener que
// recargar la página. El valor siempre se lee desde la base de datos.
public class ContadorNotificacionesServicio
{
    private readonly NotificacionServicio _notificaciones;

    public ContadorNotificacionesServicio(NotificacionServicio notificaciones)
    {
        _notificaciones = notificaciones;
    }

    public int NoLeidas { get; private set; }

    public event Action? Cambio;

    public async Task ActualizarAsync()
    {
        NoLeidas = await _notificaciones.ContarNoLeidasAsync(null, todas: true);
        Cambio?.Invoke();
    }
}
