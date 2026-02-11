using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using CryptoSimulator.Application.DTOs;
using CryptoSimulator.Domain.Aggregates;
using CryptoSimulator.Domain.ValueObjects;
using CryptoSimulator.Infrastructure.Caching;
using CryptoSimulator.Infrastructure.Persistence;

namespace CryptoSimulator.Api.Endpoints;

public static class WatchlistEndpoints
{
    public static void MapWatchlistEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/watchlist")
            .WithTags("Watchlist")
            .WithOpenApi()
            .RequireAuthorization();

        group.MapGet("/", GetWatchlistAsync);
        group.MapPost("/", AddWatchlistItemAsync);
        group.MapDelete("/{id:guid}", DeleteWatchlistItemAsync);
    }

    private static async Task<IResult> GetWatchlistAsync(
        ClaimsPrincipal principal,
        ApplicationDbContext dbContext)
    {
        var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null) return Results.Unauthorized();

        var items = await dbContext.WatchlistItems
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .Select(w => new WatchlistItemDto(
                w.Id,
                w.CoinId,
                w.TargetPrice,
                w.Condition.ToString(),
                w.IsActive,
                w.CreatedAt
            ))
            .ToListAsync();

        return Results.Ok(items);
    }

    private static async Task<IResult> AddWatchlistItemAsync(
        ClaimsPrincipal principal,
        [FromBody] CreateWatchlistItemRequest request,
        ApplicationDbContext dbContext,
        IAlertCacheService alertCache)
    {
        var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null) return Results.Unauthorized();

        if (!Enum.TryParse<AlertCondition>(request.Condition, true, out var condition))
        {
            return Results.BadRequest("Invalid condition. Use 'Above' or 'Below'.");
        }

        var item = WatchlistItem.Create(
            userId,
            request.CoinId,
            request.TargetPrice,
            condition);

        dbContext.WatchlistItems.Add(item);
        await dbContext.SaveChangesAsync();

        // Update Redis Cache
        // Simple strategy: Just add the new alert to the cache
        var cachedAlert = new CachedAlert(
            item.Id,
            item.UserId,
            item.CoinId,
            item.TargetPrice,
            item.Condition);
            
        await alertCache.AddAlertAsync(cachedAlert);

        return Results.Created($"/api/watchlist/{item.Id}", new WatchlistItemDto(
            item.Id,
            item.CoinId,
            item.TargetPrice,
            item.Condition.ToString(),
            item.IsActive,
            item.CreatedAt
        ));
    }

    private static async Task<IResult> DeleteWatchlistItemAsync(
        Guid id,
        ClaimsPrincipal principal,
        ApplicationDbContext dbContext,
        IAlertCacheService alertCache)
    {
        var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null) return Results.Unauthorized();

        var item = await dbContext.WatchlistItems
            .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

        if (item is null)
        {
            return Results.NotFound();
        }

        dbContext.WatchlistItems.Remove(item);
        await dbContext.SaveChangesAsync();

        // Remove from Redis Cache
        await alertCache.RemoveAlertAsync(id, item.CoinId);

        return Results.NoContent();
    }
}
