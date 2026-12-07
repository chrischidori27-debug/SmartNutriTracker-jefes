using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartNutriTracker.Api;
using SmartNutriTracker.Modelos;

namespace SmartNutriTracker.Servicios;

public sealed record ResultadoPerfil(
    bool Exito,
    string? Campo,
    string Mensaje,
    bool RequiereConfirmacion = false);

public class PerfilEstudianteServicio
{
    private const string RolEstudiante = "Estudiante";

    private readonly IDbContextFactory<SmartNutriTrackerContext> _contextFactory;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly AuditoriaServicio _auditoria;

    public PerfilEstudianteServicio(
        IDbContextFactory<SmartNutriTrackerContext> contextFactory,
        IPasswordHasher<Usuario> passwordHasher,
        AuditoriaServicio auditoria)
    {
        _contextFactory = contextFactory;
        _passwordHasher = passwordHasher;
        _auditoria = auditoria;
    }

    public async Task<List<EstudianteDTO>> ListarAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var perfiles = await Perfiles(context)
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync();

        return perfiles.Select(EstudianteMapper.Mapear).ToList();
    }

    public async Task<EstudianteDTO?> ObtenerAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var perfil = await Perfiles(context)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        return perfil is null ? null : EstudianteMapper.Mapear(perfil);
    }

    public async Task<EstudianteDTO?> ObtenerPropioAsync(int usuarioId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var perfil = await Perfiles(context)
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.UsuarioId == usuarioId &&
                p.Usuario.Estado &&
                p.Usuario.Rol.Nombre == RolEstudiante);

        return perfil is null ? null : EstudianteMapper.Mapear(perfil);
    }

    public async Task<(ResultadoPerfil Resultado, EstudianteDTO? Estudiante)> RegistrarAsync(
        RegistroEstudianteDTO solicitud)
    {
        if (solicitud.FechaNacimiento is not DateOnly fechaNacimiento)
        {
            return (new(false, "fechaNacimiento", "Ingresa la fecha de nacimiento."), null);
        }

        var error = ValidarRegistro(solicitud, fechaNacimiento);
        if (error is not null)
        {
            return (error, null);
        }

        var nombres = ValidadorCampos.NormalizarTexto(solicitud.Nombres);
        var apellidos = ValidadorCampos.NormalizarTexto(solicitud.Apellidos);
        var nombre = $"{nombres} {apellidos}";
        var correo = solicitud.Correo.Trim().ToLowerInvariant();
        var altura = CalculosNutricionales.NormalizarAltura(solicitud.Altura);

        await using var context = await _contextFactory.CreateDbContextAsync();

        if (await context.Usuarios.AnyAsync(u => u.Correo == correo))
        {
            return (new(false, "correo", "Ya existe un estudiante con este correo."), null);
        }

        var rol = await context.Roles.FirstOrDefaultAsync(r => r.Nombre == RolEstudiante);
        if (rol is null)
        {
            return (new(false, null, $"No existe el rol '{RolEstudiante}' en la base de datos."), null);
        }

        var ahora = DateTime.Now;
        var usuario = new Usuario
        {
            Nombre = nombre,
            Correo = correo,
            RolId = rol.Id,
            Estado = true,
            FechaRegistro = ahora
        };
        usuario.PasswordHash = _passwordHasher.HashPassword(usuario, solicitud.Password);

        var perfil = new PerfilEstudiante
        {
            Usuario = usuario,
            FechaNacimiento = fechaNacimiento,
            Objetivo = solicitud.Objetivo
        };
        perfil.Historiales.Add(new HistorialFisico
        {
            Peso = Math.Round((decimal)solicitud.Peso, 2),
            Altura = (decimal)altura,
            Imc = (decimal)CalculosNutricionales.CalcularImc(solicitud.Peso, altura),
            FechaRegistro = ahora
        });

        context.PerfilesEstudiante.Add(perfil);
        await context.SaveChangesAsync();

        await _auditoria.RegistrarAsync(usuario.Id, "REGISTRO_ESTUDIANTE", $"Se registró al estudiante {correo}.");

        return (new(true, null, "Estudiante registrado correctamente."), EstudianteMapper.Mapear(perfil));
    }

    public async Task<ResultadoPerfil> ActualizarControlAsync(int id, ActualizarControlDTO solicitud)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var perfil = await Perfiles(context).FirstOrDefaultAsync(p => p.Id == id);
        if (perfil is null)
        {
            return new(false, null, "No se encontró al estudiante.");
        }

        return await GuardarControlAsync(context, perfil, solicitud);
    }

    public async Task<ResultadoPerfil> ActualizarPerfilPropioAsync(
        int usuarioId,
        ActualizarControlDTO solicitud)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var perfil = await Perfiles(context).FirstOrDefaultAsync(p =>
            p.UsuarioId == usuarioId &&
            p.Usuario.Estado &&
            p.Usuario.Rol.Nombre == RolEstudiante);

        if (perfil is null)
        {
            return new(false, null, "No se encontró un perfil activo para esta cuenta de estudiante.");
        }

        return await GuardarControlAsync(context, perfil, solicitud);
    }

    private async Task<ResultadoPerfil> GuardarControlAsync(
        SmartNutriTrackerContext context,
        PerfilEstudiante perfil,
        ActualizarControlDTO solicitud)
    {
        var errorPeso = ValidadorCampos.Peso(solicitud.Peso);
        if (errorPeso is not null)
        {
            return new(false, "peso", errorPeso);
        }

        if (!CalculosNutricionales.Objetivos.Contains(solicitud.Objetivo))
        {
            return new(false, "objetivo", "Selecciona un objetivo válido.");
        }

        var ultimo = perfil.Historiales.OrderBy(h => h.FechaRegistro).LastOrDefault();
        if (ultimo is null)
        {
            return new(false, null, "El estudiante no tiene una altura registrada.");
        }

        var errorImc = ValidadorCampos.CoherenciaImc(solicitud.Peso, (double)ultimo.Altura);
        if (errorImc is not null)
        {
            return new(false, "peso", errorImc);
        }

        var pesoAnterior = (double)ultimo.Peso;
        if (!solicitud.ConfirmarCambioGrande &&
            ValidadorCampos.CambioPesoRequiereConfirmacion(pesoAnterior, solicitud.Peso))
        {
            return new(
                false,
                "confirmacion",
                ValidadorCampos.MensajeCambioPeso(pesoAnterior, solicitud.Peso),
                true);
        }

        var ahora = DateTime.Now;
        var peso = Math.Round((decimal)solicitud.Peso, 2);
        var imc = (decimal)CalculosNutricionales.CalcularImc(solicitud.Peso, (double)ultimo.Altura);
        var controlDeHoy = perfil.Historiales.FirstOrDefault(h => h.FechaRegistro.Date == ahora.Date);

        if (controlDeHoy is null)
        {
            perfil.Historiales.Add(new HistorialFisico
            {
                Peso = peso,
                Altura = ultimo.Altura,
                Imc = imc,
                FechaRegistro = ahora
            });
        }
        else
        {
            controlDeHoy.Peso = peso;
            controlDeHoy.Imc = imc;
            controlDeHoy.FechaRegistro = ahora;
        }

        perfil.Objetivo = solicitud.Objetivo;
        await context.SaveChangesAsync();
        await _auditoria.RegistrarAsync(
            perfil.UsuarioId,
            "ACTUALIZAR_PERFIL",
            $"Peso {peso} kg, objetivo '{solicitud.Objetivo}'.");

        return new(true, null, "Control actualizado correctamente.");
    }

    public async Task<ReporteSemanalDTO?> ObtenerReporteSemanalAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var perfil = await Perfiles(context)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (perfil is null)
        {
            return null;
        }

        var semanas = new List<SemanaDTO>();
        double? pesoAnterior = null;
        var grupos = perfil.Historiales
            .GroupBy(h => CalculosNutricionales.InicioSemana(DateOnly.FromDateTime(h.FechaRegistro)))
            .OrderBy(g => g.Key);

        foreach (var grupo in grupos)
        {
            var controles = grupo.OrderBy(h => h.FechaRegistro).ToList();
            var ultimo = controles[^1];
            var pesoFinal = (double)ultimo.Peso;

            semanas.Add(new SemanaDTO
            {
                Inicio = grupo.Key,
                Fin = grupo.Key.AddDays(6),
                Controles = controles.Count,
                PesoPromedio = Math.Round(
                    controles.Average(h => (double)h.Peso),
                    1,
                    MidpointRounding.AwayFromZero),
                PesoFinal = pesoFinal,
                ImcFinal = (double)ultimo.Imc,
                Variacion = pesoAnterior is null
                    ? null
                    : Math.Round(pesoFinal - pesoAnterior.Value, 1, MidpointRounding.AwayFromZero)
            });
            pesoAnterior = pesoFinal;
        }

        return new ReporteSemanalDTO
        {
            EstudianteId = perfil.Id,
            Nombre = perfil.Usuario?.Nombre ?? "",
            Objetivo = perfil.Objetivo,
            Semanas = semanas
        };
    }

    private static IQueryable<PerfilEstudiante> Perfiles(SmartNutriTrackerContext context) =>
        context.PerfilesEstudiante
            .Include(p => p.Usuario)
            .Include(p => p.Historiales);

    private static ResultadoPerfil? ValidarRegistro(
        RegistroEstudianteDTO solicitud,
        DateOnly fechaNacimiento)
    {
        var nombres = ValidadorCampos.NormalizarTexto(solicitud.Nombres);
        var apellidos = ValidadorCampos.NormalizarTexto(solicitud.Apellidos);

        var error = ValidadorCampos.Nombre(nombres, "los nombres");
        if (error is not null) return new(false, "nombres", error);

        error = ValidadorCampos.Nombre(apellidos, "los apellidos");
        if (error is not null) return new(false, "apellidos", error);

        error = ValidadorCampos.NombreCompleto(nombres, apellidos);
        if (error is not null) return new(false, "apellidos", error);

        error = ValidadorCampos.Correo(solicitud.Correo);
        if (error is not null) return new(false, "correo", error);

        error = ValidadorCampos.Password(solicitud.Password);
        if (error is not null) return new(false, "password", error);

        error = ValidadorCampos.FechaNacimiento(
            fechaNacimiento,
            DateOnly.FromDateTime(DateTime.Today));
        if (error is not null) return new(false, "fechaNacimiento", error);

        error = ValidadorCampos.Peso(solicitud.Peso);
        if (error is not null) return new(false, "peso", error);

        error = ValidadorCampos.Altura(solicitud.Altura);
        if (error is not null) return new(false, "altura", error);

        error = ValidadorCampos.CoherenciaImc(
            solicitud.Peso,
            CalculosNutricionales.NormalizarAltura(solicitud.Altura));
        if (error is not null) return new(false, "peso", error);

        if (!CalculosNutricionales.Objetivos.Contains(solicitud.Objetivo))
        {
            return new(false, "objetivo", "Selecciona un objetivo válido.");
        }

        return null;
    }
}
