using SmartNutriTracker.Components;
using SmartNutriTracker.Api;
using SmartNutriTracker.Logging;
using SmartNutriTracker.Modelos;
using SmartNutriTracker.Servicios;
using SmartNutriTracker.Middleware;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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

const string SqlAsegurarRegistroHabitos = """
IF OBJECT_ID(N'dbo.ConsumosAlimento', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ConsumosAlimento](
        [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_ConsumosAlimento] PRIMARY KEY,
        [UsuarioId] int NOT NULL,
        [AlimentoId] int NOT NULL,
        [TipoComida] nvarchar(20) NOT NULL,
        [Porciones] decimal(10, 2) NOT NULL,
        [Fecha] date NOT NULL,
        [Calorias] decimal(10, 2) NOT NULL,
        [Proteinas] decimal(10, 2) NOT NULL,
        [Carbohidratos] decimal(10, 2) NOT NULL,
        [Grasas] decimal(10, 2) NOT NULL,
        [FechaRegistro] datetime2 NOT NULL CONSTRAINT [DF_ConsumosAlimento_FechaRegistro] DEFAULT (sysdatetime()),
        CONSTRAINT [FK_ConsumosAlimento_Usuarios] FOREIGN KEY ([UsuarioId]) REFERENCES [dbo].[Usuarios]([Id]),
        CONSTRAINT [FK_ConsumosAlimento_Alimentos] FOREIGN KEY ([AlimentoId]) REFERENCES [dbo].[Alimentos]([Id]),
        CONSTRAINT [CK_ConsumosAlimento_Porciones] CHECK ([Porciones] > 0),
        CONSTRAINT [CK_ConsumosAlimento_TipoComida] CHECK ([TipoComida] IN (N'Desayuno', N'Media mañana', N'Almuerzo', N'Merienda', N'Cena'))
    );
    CREATE INDEX [IX_ConsumosAlimento_Usuario_Fecha] ON [dbo].[ConsumosAlimento] ([UsuarioId], [Fecha]);
END

IF OBJECT_ID(N'dbo.HabitosDiarios', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[HabitosDiarios](
        [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_HabitosDiarios] PRIMARY KEY,
        [UsuarioId] int NOT NULL,
        [Fecha] date NOT NULL,
        [HorasSueno] decimal(4, 2) NOT NULL,
        [AguaLitros] decimal(4, 2) NOT NULL,
        [MinutosActividad] int NOT NULL,
        [TipoActividad] nvarchar(80) NULL,
        [FechaRegistro] datetime2 NOT NULL CONSTRAINT [DF_HabitosDiarios_FechaRegistro] DEFAULT (sysdatetime()),
        CONSTRAINT [FK_HabitosDiarios_Usuarios] FOREIGN KEY ([UsuarioId]) REFERENCES [dbo].[Usuarios]([Id]),
        CONSTRAINT [UQ_HabitosDiarios_Usuario_Fecha] UNIQUE ([UsuarioId], [Fecha]),
        CONSTRAINT [CK_HabitosDiarios_Sueno] CHECK ([HorasSueno] BETWEEN 0 AND 24),
        CONSTRAINT [CK_HabitosDiarios_Agua] CHECK ([AguaLitros] BETWEEN 0 AND 10),
        CONSTRAINT [CK_HabitosDiarios_Actividad] CHECK ([MinutosActividad] BETWEEN 0 AND 600)
    );
END
""";

const string SqlAsegurarPerfilesEstudiante = """
IF OBJECT_ID(N'dbo.PerfilesEstudiante', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PerfilesEstudiante](
        [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_PerfilesEstudiante] PRIMARY KEY,
        [UsuarioId] int NOT NULL,
        [FechaNacimiento] date NOT NULL,
        [Objetivo] nvarchar(50) NOT NULL,
        CONSTRAINT [UQ_PerfilesEstudiante_UsuarioId] UNIQUE ([UsuarioId]),
        CONSTRAINT [FK_PerfilesEstudiante_Usuarios] FOREIGN KEY ([UsuarioId]) REFERENCES [dbo].[Usuarios]([Id])
    );
END

IF OBJECT_ID(N'dbo.HistorialFisico', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[HistorialFisico](
        [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_HistorialFisico] PRIMARY KEY,
        [PerfilId] int NOT NULL,
        [Peso] decimal(5, 2) NOT NULL,
        [Altura] decimal(4, 2) NOT NULL,
        [IMC] decimal(5, 2) NOT NULL,
        [FechaRegistro] datetime2 NOT NULL,
        CONSTRAINT [FK_HistorialFisico_PerfilesEstudiante] FOREIGN KEY ([PerfilId]) REFERENCES [dbo].[PerfilesEstudiante]([Id])
    );
    CREATE INDEX [IX_HistorialFisico_Perfil_Fecha] ON [dbo].[HistorialFisico] ([PerfilId], [FechaRegistro]);
END
""";

const string SqlAsegurarCitasNutricionales = """
IF OBJECT_ID(N'dbo.CitasNutricionales', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CitasNutricionales](
        [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_CitasNutricionales] PRIMARY KEY,
        [EstudianteId] int NOT NULL,
        [NutricionistaId] int NOT NULL,
        [FechaHora] datetime2 NOT NULL,
        [Motivo] nvarchar(500) NULL,
        [Estado] nvarchar(20) NOT NULL CONSTRAINT [DF_CitasNutricionales_Estado] DEFAULT (N'Pendiente'),
        [FechaSolicitud] datetime2 NOT NULL CONSTRAINT [DF_CitasNutricionales_FechaSolicitud] DEFAULT (sysdatetime()),
        [FechaActualizacion] datetime2 NULL,
        CONSTRAINT [FK_CitasNutricionales_Estudiante] FOREIGN KEY ([EstudianteId]) REFERENCES [dbo].[Usuarios]([Id]),
        CONSTRAINT [FK_CitasNutricionales_Nutricionista] FOREIGN KEY ([NutricionistaId]) REFERENCES [dbo].[Usuarios]([Id])
    );
    CREATE INDEX [IX_CitasNutricionales_Estudiante_FechaHora] ON [dbo].[CitasNutricionales] ([EstudianteId], [FechaHora]);
    CREATE UNIQUE INDEX [UX_CitasNutricionales_Nutricionista_FechaHora]
        ON [dbo].[CitasNutricionales] ([NutricionistaId], [FechaHora])
        WHERE [Estado] <> N'Rechazada' AND [Estado] <> N'Cancelada';
END
""";

var builder = WebApplication.CreateBuilder(args);
var jwtOptions = JwtOptions.FromConfiguration(builder.Configuration);

// HU-29: logger global a archivo (carpeta logs/)
builder.Logging.AddProvider(
    new ArchivoLoggerProvider(Path.Combine(builder.Environment.ContentRootPath, "logs")));

// Servicios de Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey));
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateLifetime = true,
            RoleClaimType = System.Security.Claims.ClaimTypes.Role,
            NameClaimType = System.Security.Claims.ClaimTypes.Name,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddSingleton(jwtOptions);
builder.Services.AddSingleton<JwtTokenService>();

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
builder.Services.AddScoped<DemoDataSeeder>();
builder.Services.AddScoped<CitaNutricionalServicio>();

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
builder.Services.AddScoped<PerfilEstudianteServicio>();
builder.Services.AddScoped<SesionServicio>();
builder.Services.AddScoped<UsuarioSesion>();
builder.Services.AddScoped<AlimentoServicio>();
builder.Services.AddScoped<ConsumoServicio>();
builder.Services.AddScoped<HabitoServicio>();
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
        await context.Database.ExecuteSqlRawAsync(SqlAsegurarRegistroHabitos);
        await context.Database.ExecuteSqlRawAsync(SqlAsegurarPerfilesEstudiante);
        await context.Database.ExecuteSqlRawAsync(SqlAsegurarCitasNutricionales);

        if (app.Environment.IsDevelopment() &&
            builder.Configuration.GetValue<bool>("DemoData:Enabled"))
        {
            var password = builder.Configuration["DemoData:Password"];
            if (string.IsNullOrEmpty(password))
            {
                throw new InvalidOperationException(
                    "Configura DemoData:Password con User Secrets para crear las cuentas de demostración.");
            }

            var seeder = scope.ServiceProvider.GetRequiredService<DemoDataSeeder>();
            await seeder.SeedAsync(password);
        }

        // Equipo 6: deja la bandeja lista al arrancar (HU-27 y HU-28).
        var notificaciones = scope.ServiceProvider.GetRequiredService<NotificacionServicio>();
        var alertas = scope.ServiceProvider.GetRequiredService<AlertaServicio>();

        await notificaciones.GenerarRecordatoriosDiariosAsync();
        await alertas.EvaluarTodosAsync(DateOnly.FromDateTime(DateTime.Today));
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "No se pudo inicializar la base de datos. Revisa la cadena de conexión.");
        throw;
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

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

// HU-32: /openapi/v1.json y /swagger
app.MapOpenApi();
app.MapAutenticacionEndpoints();
app.MapApiEndpoints();

// Equipo 5 (HU-23 a HU-26): endpoints de recomendaciones inteligentes
app.MapRecomendacionesEndpoints();

// Equipo 6 (HU-27, HU-28, HU-29 y HU-32)
app.MapNotificacionEndpoints();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();