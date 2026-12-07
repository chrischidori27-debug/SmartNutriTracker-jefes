using System.Globalization;
using System.Text;
using SmartNutriTracker_biblio.DTOs;

namespace SmartNutriTracker_blazor.Services;

public record PdfControl(string Fecha, int Dia, double Peso, string PesoTexto, string ImcTexto, string Categoria, string ClaveCategoria);

public record PdfSemana(string Rango, int Controles, string PesoPromedio, string PesoFinal, string Variacion, string ImcFinal);

public record PdfSeguimiento(
    string Nombre,
    string Correo,
    string Objetivo,
    string Altura,
    int Edad,
    string Generado,
    string PesoInicial,
    string FechaInicial,
    string PesoActual,
    string FechaActual,
    string Variacion,
    bool VariacionFavorable,
    string ImcActual,
    string CategoriaActual,
    string ClaveCategoriaActual,
    List<PdfControl> Controles,
    List<PdfSemana> Semanas);

/// <summary>Prepara los datos (ya formateados) del PDF de seguimiento de un estudiante.</summary>
public static class SeguimientoPdf
{
    public static PdfSeguimiento Construir(EstudianteDTO e, ReporteSemanalDTO? reporte)
    {
        var historial = e.Historial.OrderBy(c => c.Fecha).ToList();
        var primero = historial.FirstOrDefault();
        var ultimo = historial.LastOrDefault();
        var categoria = ultimo is null ? null : Nutricion.CategoriaIMC(ultimo.Imc);
        var variacion = Nutricion.VariacionPeso(e);

        var controles = historial
            .Select(c =>
            {
                var cat = Nutricion.CategoriaIMC(c.Imc);
                return new PdfControl(
                    Nutricion.FormatearFecha(c.Fecha), c.Fecha.DayNumber, c.Peso,
                    Nutricion.Dec(c.Peso), Nutricion.Dec(c.Imc), cat.Texto, cat.Clave);
            })
            .ToList();

        var semanas = (reporte?.Semanas ?? new List<SemanaDTO>())
            .AsEnumerable().Reverse()
            .Select(s => new PdfSemana(
                $"{Nutricion.FormatearFecha(s.Inicio, true)} - {Nutricion.FormatearFecha(s.Fin, true)}",
                s.Controles,
                Nutricion.Dec(s.PesoPromedio),
                Nutricion.Dec(s.PesoFinal),
                TextoVariacion(s.Variacion),
                Nutricion.Dec(s.ImcFinal)))
            .ToList();

        return new PdfSeguimiento(
            e.Nombre,
            e.Correo,
            e.Objetivo,
            Nutricion.Dec(e.Altura, 2),
            Nutricion.CalcularEdad(e.FechaNacimiento),
            Nutricion.FormatearFecha(Nutricion.Hoy()),
            primero is null ? "-" : Nutricion.Dec(primero.Peso),
            primero is null ? "" : Nutricion.FormatearFecha(primero.Fecha),
            ultimo is null ? "-" : Nutricion.Dec(ultimo.Peso),
            ultimo is null ? "" : "Control del " + Nutricion.FormatearFecha(ultimo.Fecha),
            ultimo is null ? "-" : SinMenosUnicode(Nutricion.Signo(variacion)),
            Nutricion.VariacionFavorable(e.Objetivo, variacion),
            ultimo is null ? "-" : Nutricion.Dec(ultimo.Imc),
            categoria?.Texto ?? "",
            categoria?.Clave ?? "",
            controles,
            semanas);
    }

    /// <summary>Nombre de archivo seguro, p. ej. Seguimiento_Ana_Maria_Rojas_2026-12-07.pdf</summary>
    public static string NombreArchivo(EstudianteDTO e)
    {
        var sinAcentos = new StringBuilder();
        foreach (var c in e.Nombre.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            sinAcentos.Append(char.IsLetterOrDigit(c) ? c : ' ');
        }

        var partes = sinAcentos.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var nombre = partes.Length == 0 ? $"Estudiante_{e.Id}" : string.Join('_', partes);
        return $"Seguimiento_{nombre}_{Nutricion.HoyIso()}.pdf";
    }

    private static string TextoVariacion(double? cambio)
    {
        if (cambio is null) return "Control inicial";
        if (cambio == 0) return "Sin cambios";
        return SinMenosUnicode(Nutricion.Signo(cambio.Value)) + " kg";
    }

    // La fuente estándar del PDF no incluye el signo menos Unicode (U+2212).
    private static string SinMenosUnicode(string texto) => texto.Replace('−', '-');
}
