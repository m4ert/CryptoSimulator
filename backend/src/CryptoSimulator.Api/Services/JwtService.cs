using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using CryptoSimulator.Domain.Aggregates;

namespace CryptoSimulator.Api.Services;

/// <summary>
/// JWT SERVICE 
/// </summary>
/// <remarks>
/// - Handles generation and validation of JSON Web Tokens.
/// - Used for stateless authentication of API requests.
/// </remarks>
/// <param name="configuration"></param>
/// <param name="timeProvider"></param>
public sealed class JwtService(IConfiguration configuration, TimeProvider timeProvider)
{
    private const int RefreshTokenSize = 32;

    public (string AccessToken, DateTimeOffset ExpiresAt) GenerateAccessToken(User user)
    {
        // Secret key should be at least 32 characters
        var jwtKey = configuration["Jwt:Key"] ?? 
                     throw new InvalidOperationException("Jwt:Key is not configured.");
        var issuer = configuration["Jwt:Issuer"] ?? "CryptoSimulator";
        var audience = configuration["Jwt:Audience"] ?? "CryptoSimulator";
        
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.SerialNumber, Guid.NewGuid().ToString())
        };

        if (!string.IsNullOrEmpty(user.DisplayName))
        {
            claims.Add(new Claim("name", user.DisplayName));
        }

        var expiresAt = timeProvider.GetUtcNow().AddMinutes(15);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }

    public (string Token, string Hash) GenerateRefreshToken()
    {
        var randomNumber = new byte[RefreshTokenSize];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        
        var token = Convert.ToBase64String(randomNumber);
        
        // Hash for storage
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
        var hash = Convert.ToBase64String(hashBytes);

        return (token, hash);
    }
}
