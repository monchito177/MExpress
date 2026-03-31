using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MExpress.Application.Common.Interfaces;
using MExpress.Domain.Entities;

namespace MExpress.Infrastructure.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerarTokenCliente(Cliente cliente)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, cliente.Id.ToString()),
            new(ClaimTypes.Email, cliente.Email),
            new(ClaimTypes.Name, cliente.NombreContacto),
            new(ClaimTypes.Role, "Cliente")
        };

        return GenerarToken(claims);
    }

    public string GenerarTokenMotorizado(Motorizado motorizado)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, motorizado.Id.ToString()),
            new(ClaimTypes.Email, motorizado.Email),
            new(ClaimTypes.Name, motorizado.NombreCompleto),
            new(ClaimTypes.Role, "Motorizado")
        };

        return GenerarToken(claims);
    }

    private string GenerarToken(List<Claim> claims)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expiracion = DateTime.UtcNow.AddHours(
            int.Parse(_configuration["Jwt:ExpirationHours"] ?? "8"));

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiracion,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}