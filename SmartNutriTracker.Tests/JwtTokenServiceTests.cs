using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SmartNutriTracker.Modelos;
using SmartNutriTracker.Servicios;
using Xunit;

namespace SmartNutriTracker.Tests;

public class JwtTokenServiceTests
{
    private const string SigningKey = "unit-test-signing-key-that-is-at-least-32-bytes-long";

    [Fact]
    public void FromConfiguration_RejectsMissingOrWeakSigningKey()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();

        Assert.Throws<InvalidOperationException>(() => JwtOptions.FromConfiguration(configuration));
    }

    [Fact]
    public void CrearToken_EmitsSignedTokenWithUserRoleAndExpiration()
    {
        var options = new JwtOptions
        {
            Issuer = "SmartNutriTracker.Tests",
            Audience = "SmartNutriTracker.Tests.Client",
            SigningKey = SigningKey
        };
        var user = new Usuario
        {
            Id = 42,
            Nombre = "Demo",
            Correo = "demo@example.test",
            Rol = new Role { Nombre = "Estudiante" }
        };

        var (token, expiresAt) = new JwtTokenService(options).CrearToken(user);
        var principal = new JwtSecurityTokenHandler().ValidateToken(
            token,
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = options.Issuer,
                ValidateAudience = true,
                ValidAudience = options.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                RoleClaimType = ClaimTypes.Role
            },
            out var validatedToken);

        Assert.Equal("42", principal.FindFirstValue(ClaimTypes.NameIdentifier));
        Assert.Equal("Estudiante", principal.FindFirstValue(ClaimTypes.Role));
        Assert.IsType<JwtSecurityToken>(validatedToken);
        Assert.True(expiresAt > DateTime.UtcNow);
    }
}
