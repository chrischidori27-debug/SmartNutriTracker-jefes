using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SmartNutriTracker.Modelos;

namespace SmartNutriTracker.Servicios;

public sealed class JwtOptions
{
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public required string SigningKey { get; init; }
    public TimeSpan Lifetime { get; init; } = TimeSpan.FromHours(2);

    public static JwtOptions FromConfiguration(IConfiguration configuration)
    {
        var signingKey = configuration["Jwt:SigningKey"];
        if (string.IsNullOrWhiteSpace(signingKey) ||
            Encoding.UTF8.GetByteCount(signingKey) < 32)
        {
            throw new InvalidOperationException(
                "Configura Jwt:SigningKey con una clave aleatoria de al menos 32 bytes mediante User Secrets o una variable de entorno.");
        }

        return new JwtOptions
        {
            Issuer = configuration["Jwt:Issuer"] ?? "SmartNutriTracker",
            Audience = configuration["Jwt:Audience"] ?? "SmartNutriTracker.Client",
            SigningKey = signingKey
        };
    }
}

public sealed class JwtTokenService(JwtOptions options)
{
    private readonly SymmetricSecurityKey _key =
        new(Encoding.UTF8.GetBytes(options.SigningKey));

    public (string Token, DateTime ExpiresAt) CrearToken(Usuario usuario)
    {
        var ahora = DateTime.UtcNow;
        var expira = ahora.Add(options.Lifetime);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim(ClaimTypes.Email, usuario.Correo),
            new Claim(ClaimTypes.Role, usuario.Rol.Nombre)
        };

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            notBefore: ahora,
            expires: expira,
            signingCredentials: new SigningCredentials(_key, SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(token), expira);
    }
}
