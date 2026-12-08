using Microsoft.Extensions.Logging.Abstractions;
using SmartNutriTracker.Servicios;
using Xunit;

namespace SmartNutriTracker.Tests;

public class ImcServicioTests
{
    [Theory]
    [InlineData(68, 1.72, 23.0, "Peso normal")]
    [InlineData(68, 172, 23.0, "Peso normal")]
    public void Calcular_AcceptsMetersAndCentimeters(
        decimal peso, decimal altura, decimal expectedImc, string expectedCategory)
    {
        var result = new ImcServicio(NullLogger<ImcServicio>.Instance).Calcular(peso, altura);

        Assert.Equal(expectedImc, result.Imc);
        Assert.Equal(expectedCategory, result.Categoria);
    }

    [Fact]
    public void Calcular_RejectsInvalidHeight()
    {
        var servicio = new ImcServicio(NullLogger<ImcServicio>.Instance);

        Assert.Throws<ArgumentOutOfRangeException>(() => servicio.Calcular(68, 0));
    }
}
