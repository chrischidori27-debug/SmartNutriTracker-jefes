using SmartNutriTracker.Components;
using SmartNutriTracker.Api;
using SmartNutriTracker.Logging;
using SmartNutriTracker.Modelos;
using SmartNutriTracker.Servicios;
using SmartNutriTracker.Middleware;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

// HU-27: tabla nueva. Si la base de datos ya existía, EnsureCreated no la agrega;
// este SQL con IF NOT EXISTS deja el esquema al día sin borrar información.
const string SqlAsegurarNotificaciones = """
IF OBJECT_ID(N'dbo.Notificaciones', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Notificaciones](
        [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Notificaciones] PRIMARY KEY CLUSTERED,
        [UsuarioId] int NULL,
        [EstudianteId] int NULL,
        [Tipo] nvarchar(50) NOT NULL,
        [Nivel] nvarchar(20) NOT NULL,
        [Titulo] nvarchar(200) NOT NULL,
        [Mensaje] nvarchar(1000) NOT NULL,
        [Leida] bit NOT NULL CONSTRAINT [DF_Notificaciones_Leida] DEFAULT ((0)),
        [Fecha] datetime2 NOT NULL CONSTRAINT [DF_Notificaciones_Fecha] DEFAULT (sysdatetime()),
        [FechaLectura] datetime2 NULL,
        [Clave] nvarchar(200) NULL,
        CONSTRAINT [FK_Notificaciones_Usuarios] FOREIGN KEY ([UsuarioId]) REFERENCES [dbo].[Usuarios]([Id]),
        CONSTRAINT [FK_Notificaciones_Estudiantes] FOREIGN KEY ([EstudianteId]) REFERENCES [dbo].[Usuarios]([Id])
    );
END
""";

var builder = WebApplication.CreateBuilder(args);

// HU-29: logger global a archivo (carpeta logs/)
builder.Logging.AddProvider(
    new ArchivoLoggerProvider(Path.Combine(builder.Environment.ContentRootPath, "logs")));

// Servicios de Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Conexion con SQL Server
builder.Services.AddDbContextFactory<SmartNutriTrackerContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexionSQL")
    )
);

// Servicio para proteger y verificar contrasenas
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

// Servicio de usuarios
builder.Services.AddScoped<UsuarioServicio>();

// HU-29: auditoría de acciones
builder.Services.AddScoped<AuditoriaServicio>();

// HU-26: cálculo nutricional automático
builder.Services.AddScoped<NutricionServicio>();

// HU-24: IMC y recomendación base
builder.Services.AddScoped<ImcServicio>();

// Equipo 5 (HU-23 a HU-26): motor de recomendaciones inteligentes
builder.Services.AddScoped<RecomendacionServicio>();

// Equipo 6: notificaciones, alertas y sesión de la interfaz
builder.Services.AddScoped<NotificacionServicio>();
builder.Services.AddScoped<ContadorNotificacionesServicio>();
builder.Services.AddScoped<AlertaServicio>();
builder.Services.AddScoped<SesionServicio>();
builder.Services.Configure<LimitesAlertas>(
    builder.Configuration.GetSection("LimitesAlertas"));

// HU-32: documento OpenAPI (Swagger)
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((documento, _, _) =>
    {
        documento.Info.Title = "SmartNutriTracker API";
        documento.Info.Version = "v1";
        documento.Info.Description =
            "API REST de SmartNutriTracker: alimentos, menús, nutrición, recomendaciones, " +
            "notificaciones, alertas y logs. Documentación de la UI en /swagger.";
        return Task.CompletedTask;
    });
});

var app = builder.Build();

// Crea la base de datos/tablas si no existen y asegura los roles base.
// Sin estos roles el registro de usuarios no funciona.
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        var factory = scope.ServiceProvider
            .GetRequiredService<IDbContextFactory<SmartNutriTrackerContext>>();

        await using var context = await factory.CreateDbContextAsync();

        await context.Database.EnsureCreatedAsync();

        var roles = new (string Nombre, string Descripcion)[]
        {
            ("Administrador", "Control general del sistema."),
            ("Docente", "Seguimiento de estudiantes."),
            ("Estudiante", "Consulta y registro de información."),
            ("Nutricionista", "Gestión nutricional y alimentos.")
        };

        foreach (var (nombre, descripcion) in roles)
        {
            if (!await context.Roles.AnyAsync(r => r.Nombre == nombre))
            {
                context.Roles.Add(new Role { Nombre = nombre, Descripcion = descripcion });
            }
        }

        await context.SaveChangesAsync();

        // La tabla de notificaciones puede no existir en una BD creada antes.
        await context.Database.ExecuteSqlRawAsync(SqlAsegurarNotificaciones);

        // Equipo 6: deja la bandeja lista al arrancar (HU-27 y HU-28).
        var notificaciones = scope.ServiceProvider.GetRequiredService<NotificacionServicio>();
        var alertas = scope.ServiceProvider.GetRequiredService<AlertaServicio>();

        await notificaciones.GenerarRecordatoriosDiariosAsync();
        await alertas.EvaluarTodosAsync(DateOnly.FromDateTime(DateTime.Today));
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "No se pudo inicializar la base de datos. Revisa la cadena de conexión.");
    }
}

// HU-29: middleware global de logs y errores.
app.UseMiddleware<RegistroSolicitudesMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseAntiforgery();

app.MapStaticAssets();

// HU-32: /openapi/v1.json y /swagger
app.MapOpenApi();
app.MapApiEndpoints();

// Equipo 5 (HU-23 a HU-26): endpoints de recomendaciones inteligentes
app.MapRecomendacionesEndpoints();

// Equipo 6 (HU-27, HU-28, HU-29 y HU-32)
app.MapNotificacionEndpoints();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();