using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartNutriTracker.Modelos;

namespace SmartNutriTracker.Servicios;

public sealed class DemoDataSeeder(
    IDbContextFactory<SmartNutriTrackerContext> contextFactory,
    IPasswordHasher<Usuario> passwordHasher,
    ILogger<DemoDataSeeder> logger)
{
    private sealed record UsuarioDemo(string Nombre, string Correo, string Rol);
    private sealed record AlimentoDemo(
        string Nombre, string Categoria, string Porcion,
        decimal Calorias, decimal Proteinas, decimal Carbohidratos,
        decimal Grasas, decimal Fibra);

    private static readonly UsuarioDemo[] UsuariosDemo =
    [
        new("Camilo", "camilo@smartnutri.com", "Nutricionista"),
        new("Américo", "americo@smartnutri.com", "Nutricionista"),
        new("Guzmán", "guzman@smartnutri.com", "Nutricionista"),
        new("Oliver", "oliver@smartnutri.com", "Nutricionista"),
        new("Chris", "chris@smartnutri.com", "Nutricionista"),
        new("Estudiante Demo 1", "estudiante1@smartnutri.com", "Estudiante"),
        new("Estudiante Demo 2", "estudiante2@smartnutri.com", "Estudiante"),
        new("Docente Demo 1", "docente1@smartnutri.com", "Docente"),
        new("Docente Demo 2", "docente2@smartnutri.com", "Docente")
    ];

    private static readonly AlimentoDemo[] AlimentosDemo =
    [
        new("Avena", "Cereales", "40 g", 150, 5, 27, 3, 4),
        new("Manzana", "Frutas", "1 unidad", 95, 0.5m, 25, 0.3m, 4.4m),
        new("Pechuga de pollo", "Proteínas", "100 g", 165, 31, 0, 3.6m, 0),
        new("Arroz integral", "Cereales", "100 g", 123, 2.7m, 25.6m, 1, 1.8m),
        new("Yogur natural", "Lácteos", "125 g", 78, 4.5m, 6, 3.8m, 0)
    ];

    public async Task SeedAsync(string password)
    {
        await using var context = await contextFactory.CreateDbContextAsync();

        var roles = await context.Roles
            .ToDictionaryAsync(role => role.Nombre, StringComparer.OrdinalIgnoreCase);
        var users = new Dictionary<string, Usuario>(StringComparer.OrdinalIgnoreCase);

        foreach (var demo in UsuariosDemo)
        {
            var user = await context.Usuarios
                .Include(existing => existing.Rol)
                .SingleOrDefaultAsync(existing => existing.Correo == demo.Correo);

            if (user is null)
            {
                user = new Usuario
                {
                    Nombre = demo.Nombre,
                    Correo = demo.Correo,
                    RolId = roles[demo.Rol].Id,
                    Estado = true,
                    FechaRegistro = DateTime.Now
                };
                user.PasswordHash = passwordHasher.HashPassword(user, password);
                context.Usuarios.Add(user);
            }

            users.Add(demo.Correo, user);
        }

        await context.SaveChangesAsync();

        var nombresDemo = AlimentosDemo.Select(alimento => alimento.Nombre).ToArray();
        var alimentosExistentes = await context.Alimentos
            .Where(alimento => nombresDemo.Contains(alimento.Nombre))
            .ToListAsync();
        var alimentoPorNombre = alimentosExistentes
            .GroupBy(alimento => alimento.Nombre, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.First(), StringComparer.OrdinalIgnoreCase);
        foreach (var demo in AlimentosDemo)
        {
            if (!alimentoPorNombre.ContainsKey(demo.Nombre))
            {
                var alimento = new Alimento
                {
                    Nombre = demo.Nombre,
                    Categoria = demo.Categoria,
                    Porcion = demo.Porcion,
                    Calorias = demo.Calorias,
                    Proteinas = demo.Proteinas,
                    Carbohidratos = demo.Carbohidratos,
                    Grasas = demo.Grasas,
                    Fibra = demo.Fibra,
                    Estado = true,
                    FechaRegistro = DateTime.Now
                };
                context.Alimentos.Add(alimento);
                alimentoPorNombre.Add(demo.Nombre, alimento);
            }
        }

        await context.SaveChangesAsync();

        await CrearDatosEstudianteAsync(
            context, users["estudiante1@smartnutri.com"], alimentoPorNombre,
            new DateOnly(2005, 6, 15), 68, 1.72m);
        await CrearDatosEstudianteAsync(
            context, users["estudiante2@smartnutri.com"], alimentoPorNombre,
            new DateOnly(2004, 9, 20), 61, 1.65m);

        await context.SaveChangesAsync();
        logger.LogInformation("Datos de demostración verificados para {Cantidad} usuarios.", UsuariosDemo.Length);
    }

    private static async Task CrearDatosEstudianteAsync(
        SmartNutriTrackerContext context,
        Usuario usuario,
        IReadOnlyDictionary<string, Alimento> alimentos,
        DateOnly fechaNacimiento,
        decimal peso,
        decimal altura)
    {
        var perfil = await context.PerfilesEstudiante
            .Include(item => item.Historiales)
            .SingleOrDefaultAsync(item => item.UsuarioId == usuario.Id);

        if (perfil is null)
        {
            perfil = new PerfilEstudiante
            {
                UsuarioId = usuario.Id,
                FechaNacimiento = fechaNacimiento,
                Objetivo = "Mantener peso"
            };
            context.PerfilesEstudiante.Add(perfil);
        }

        if (!perfil.Historiales.Any())
        {
            perfil.Historiales.Add(new HistorialFisico
            {
                Peso = peso,
                Altura = altura,
                Imc = Math.Round(peso / (altura * altura), 2),
                FechaRegistro = DateTime.Now.AddDays(-7)
            });
        }

        var hoy = DateTime.Today;
        if (!await context.HabitosDiarios.AnyAsync(item =>
                item.UsuarioId == usuario.Id && item.Fecha == hoy))
        {
            context.HabitosDiarios.Add(new HabitoDiario
            {
                UsuarioId = usuario.Id,
                Fecha = hoy,
                HorasSueno = 8,
                AguaLitros = 2,
                MinutosActividad = 30,
                TipoActividad = "Caminata",
                FechaRegistro = DateTime.Now
            });
        }

        if (!await context.ConsumosAlimento.AnyAsync(item =>
                item.UsuarioId == usuario.Id && item.Fecha == hoy))
        {
            var manzana = alimentos["Manzana"];
            context.ConsumosAlimento.Add(new ConsumoAlimento
            {
                UsuarioId = usuario.Id,
                AlimentoId = manzana.Id,
                TipoComida = "Merienda",
                Porciones = 1,
                Fecha = hoy,
                Calorias = manzana.Calorias,
                Proteinas = manzana.Proteinas,
                Carbohidratos = manzana.Carbohidratos,
                Grasas = manzana.Grasas,
                FechaRegistro = DateTime.Now
            });
        }

        if (!await context.MenusDiarios.AnyAsync(item =>
                item.UsuarioId == usuario.Id && item.Fecha == DateOnly.FromDateTime(hoy)))
        {
            var menu = new MenusDiario
            {
                Nombre = "Menú de demostración",
                Descripcion = "Registro sintético para probar el seguimiento nutricional.",
                Fecha = DateOnly.FromDateTime(hoy),
                UsuarioId = usuario.Id,
                FechaRegistro = DateTime.Now
            };
            context.MenusDiarios.Add(menu);
            menu.MenuAlimentos.Add(new MenuAlimento
            {
                Alimento = alimentos["Avena"],
                Cantidad = 1
            });
            menu.MenuAlimentos.Add(new MenuAlimento
            {
                Alimento = alimentos["Manzana"],
                Cantidad = 1
            });
        }
    }
}
