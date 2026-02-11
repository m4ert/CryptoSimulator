using System.Security.Claims;
using CryptoSimulator.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CryptoSimulator.Application.DTOs;
using CryptoSimulator.Domain.Aggregates;
using CryptoSimulator.Infrastructure.Persistence;

namespace CryptoSimulator.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication")
            .WithOpenApi();

        group.MapPost("/register", RegisterAsync);
        group.MapPost("/login", LoginAsync);
        group.MapPost("/refresh", RefreshTokenAsync);
        group.MapPost("/logout", LogoutAsync).RequireAuthorization();
    }

    private static async Task<IResult> RegisterAsync(
        [FromBody] RegisterRequest request,
        UserManager<User> userManager,
        TimeProvider timeProvider)
    {
        var user = new User
        {
            UserName = request.Email,
            Email = request.Email,
            DisplayName = request.DisplayName
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return Results.BadRequest(result.Errors);
        }

        return Results.Ok(new { message = "Registration successful" });
    }

    private static async Task<IResult> LoginAsync(
        [FromBody] LoginRequest request,
        UserManager<User> userManager,
        ApplicationDbContext dbContext,
        JwtService jwtService)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            return Results.Unauthorized();
        }

        // Generate tokens
        var (accessToken, expiresAt) = jwtService.GenerateAccessToken(user);
        var (refreshToken, refreshTokenHash) = jwtService.GenerateRefreshToken();

        // Save refresh token
        var tokenEntity = RefreshToken.Create(user.Id, refreshTokenHash, TimeSpan.FromDays(7));
        dbContext.RefreshTokens.Add(tokenEntity);
        await dbContext.SaveChangesAsync();

        return Results.Ok(new AuthResponse(
            accessToken,
            refreshToken,
            expiresAt,
            new UserDto(user.Id, user.Email!, user.DisplayName ?? "User")
        ));
    }

    private static async Task<IResult> RefreshTokenAsync(
        [FromBody] RefreshRequest request,
        ApplicationDbContext dbContext,
        UserManager<User> userManager,
        JwtService jwtService,
        TimeProvider timeProvider)
    {
        // Hash the incoming token to match storage
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var hashBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(request.RefreshToken));
        var hash = Convert.ToBase64String(hashBytes);

        // Find valid token
        var existingToken = await dbContext.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.TokenHash == hash);

        if (existingToken is null)
        {
            return Results.Unauthorized();
        }

        // Security checks
        if (existingToken.IsRevoked)
        {
            // Token Reuse Detection: Revoke all descendant tokens (family)
            // For now, simpler approach: Revoke all user tokens
            // In a full implementation, we'd walk the ReplacedBy chain
            return Results.Unauthorized();
        }

        if (existingToken.IsExpired)
        {
            return Results.Unauthorized();
        }

        var user = existingToken.User;
        if (user is null) return Results.Unauthorized();

        // Rotate token
        var (newAccessToken, expiresAt) = jwtService.GenerateAccessToken(user);
        var (newRefreshToken, newRefreshTokenHash) = jwtService.GenerateRefreshToken();

        // Revoke old
        existingToken.Revoke(reason: "Refreshed", replacedByTokenId: null); // Could link IDs here

        // Add new
        var newTokenEntity = RefreshToken.Create(user.Id, newRefreshTokenHash, TimeSpan.FromDays(7));
        
        dbContext.RefreshTokens.Add(newTokenEntity);
        await dbContext.SaveChangesAsync();

        return Results.Ok(new AuthResponse(
            newAccessToken,
            newRefreshToken,
            expiresAt,
            new UserDto(user.Id, user.Email!, user.DisplayName ?? "User")
        ));
    }

    private static async Task<IResult> LogoutAsync(
        ClaimsPrincipal principal,
        [FromBody] RefreshRequest request,
        ApplicationDbContext dbContext)
    {
        // Hash and find
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var hashBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(request.RefreshToken));
        var hash = Convert.ToBase64String(hashBytes);

        var token = await dbContext.RefreshTokens.FirstOrDefaultAsync(r => r.TokenHash == hash);
        if (token is not null)
        {
            token.Revoke(reason: "Logout");
            await dbContext.SaveChangesAsync();
        }

        return Results.NoContent();
    }
}
