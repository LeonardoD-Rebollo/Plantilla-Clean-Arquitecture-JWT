using Application.DTOs;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

public class TokenService
{
    private readonly string _secretKey;
    private readonly IConfiguration configuration;


    public TokenService(string secretKey, IConfiguration configuration)
    {
        _secretKey = secretKey;
        this.configuration = configuration;
    }

    public DateTime GetExpirationToken(string tokenExpirationConfig)
    {
        if (string.IsNullOrWhiteSpace(tokenExpirationConfig))
        {
            throw new ArgumentException("JWT expiration time is not configured.");
        }
        var parts = tokenExpirationConfig.Split(" ");
        if (parts.Length != 2)
        {
            throw new FormatException("Invalid expiration format. Use format like '1 h', '30 m', '10 s', '2 d'.");
        }

        if (!double.TryParse(parts[0], out double expirationValue))
        {
            throw new FormatException("Invalid expiration value. Must be a numeric value.");
        }

        var expirationUnit = parts[1].ToLower();
        DateTime expirationTime = expirationUnit switch
        {
            "s" => DateTime.UtcNow.AddSeconds(expirationValue),
            "m" => DateTime.UtcNow.AddMinutes(expirationValue),
            "h" => DateTime.UtcNow.AddHours(expirationValue),
            "d" => DateTime.UtcNow.AddDays(expirationValue),
            _ => throw new ArgumentException("Invalid expiration unit. Use 's', 'm', 'h', or 'd'.")
        };

        return expirationTime;
    }

    public string GenerateJWTToken(Users user, string RoleName)
    {
        var TokenexpirationTime = GetExpirationToken(configuration["Jwt:ExpirationToken"]); // Ejemplo: "1 h", "30 m", "10 s", "2 d"

       

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        var userClaims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.IdUser.ToString()),
            new Claim(ClaimTypes.Name, user.UserName!),
            new Claim(ClaimTypes.Email, user.UserEmail!),
            new Claim(ClaimTypes.Role, RoleName),
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"], //Issuer <- Apunta a la configuracion 
            audience: configuration["Jwt:Audience"], //Audiencia <- Apunta a la configuracion 
            claims: userClaims,
            expires: TokenexpirationTime,
            signingCredentials: credentials // Firma con la clave
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken(Guid IdUser)
    {
        var refreshTokenExpirationTime = GetExpirationToken(configuration["Jwt:ExpirationRefreshToken"]); // Ejemplo: "7 d"

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var refreshTokenClaims = new[]
        {
        new Claim(ClaimTypes.NameIdentifier, IdUser.ToString()),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // ID único del refresh token
        new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
    };

        var refreshToken = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: refreshTokenClaims,
            expires: refreshTokenExpirationTime,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(refreshToken);
    }


    public string? GetUserIdFromToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        if (handler.CanReadToken(token))
        {
            var jwtToken = handler.ReadJwtToken(token);

            // Verificar la fecha de expiración
            var expirationClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "exp")?.Value;
            if (expirationClaim != null && long.TryParse(expirationClaim, out var expUnix))
            {
                var expirationDate = DateTimeOffset.FromUnixTimeSeconds(expUnix).UtcDateTime;
                if (expirationDate < DateTime.UtcNow)
                {
                    return null; // Token expirado
                }
            }
            return jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        }
        return null;
    }

}
