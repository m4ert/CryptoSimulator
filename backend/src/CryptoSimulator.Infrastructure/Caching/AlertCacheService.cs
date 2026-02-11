using System.Text.Json;
using StackExchange.Redis;
using CryptoSimulator.Domain.ValueObjects;

namespace CryptoSimulator.Infrastructure.Caching;

/// <summary>
/// Service for caching and retrieving active price alerts.
/// </summary>
public interface IAlertCacheService
{
    /// <summary>
    /// Gets all active alerts for a coin.
    /// </summary>
    Task<IReadOnlyList<CachedAlert>> GetAlertsForCoinAsync(string coinId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the alerts for a coin (replaces existing).
    /// </summary>
    Task SetAlertsForCoinAsync(string coinId, IEnumerable<CachedAlert> alerts, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a single alert to the cache.
    /// </summary>
    Task AddAlertAsync(CachedAlert alert, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a specific alert from the cache.
    /// </summary>
    Task RemoveAlertAsync(Guid alertId, string coinId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears all alerts for a coin (used when rebuilding from DB).
    /// </summary>
    Task ClearAlertsForCoinAsync(string coinId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Cached representation of an alert for Redis storage.
/// </summary>
public sealed record CachedAlert(
    Guid Id,
    string UserId,
    string CoinId,
    decimal TargetPrice,
    AlertCondition Condition);

/// <summary>
/// Redis implementation of alert caching.
/// </summary>
public sealed class RedisAlertCacheService(IConnectionMultiplexer redis) : IAlertCacheService
{
    private readonly IConnectionMultiplexer _redis = redis ?? throw new ArgumentNullException(nameof(redis));
    private const string KeyPrefix = "alerts:";
    private static readonly TimeSpan CacheExpiry = TimeSpan.FromHours(24);

    private static string GetKey(string coinId) => $"{KeyPrefix}{coinId.ToUpperInvariant()}";

    public async Task<IReadOnlyList<CachedAlert>> GetAlertsForCoinAsync(
        string coinId, 
        CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var key = GetKey(coinId);
        
        var json = await db.StringGetAsync(key);
        if (json.IsNullOrEmpty)
        {
            return Array.Empty<CachedAlert>();
        }

        try
        {
            var alerts = JsonSerializer.Deserialize<List<CachedAlert>>(json!);
            return alerts ?? [];
        }
        catch (JsonException)
        {
            // Corrupted cache entry - clear it
            await db.KeyDeleteAsync(key);
            return Array.Empty<CachedAlert>();
        }
    }

    public async Task SetAlertsForCoinAsync(
        string coinId, 
        IEnumerable<CachedAlert> alerts, 
        CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var key = GetKey(coinId);
        var alertList = alerts.ToList();

        if (alertList.Count == 0)
        {
            await db.KeyDeleteAsync(key);
            return;
        }

        var json = JsonSerializer.Serialize(alertList);
        await db.StringSetAsync(key, json, CacheExpiry);
    }

    public async Task AddAlertAsync(CachedAlert alert, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var key = GetKey(alert.CoinId);

        // Get existing alerts
        var existing = await GetAlertsForCoinAsync(alert.CoinId, cancellationToken);
        var updated = existing
            .Where(a => a.Id != alert.Id)
            .Append(alert)
            .ToList();

        var json = JsonSerializer.Serialize(updated);
        await db.StringSetAsync(key, json, CacheExpiry);
    }

    public async Task RemoveAlertAsync(
        Guid alertId, 
        string coinId, 
        CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var key = GetKey(coinId);

        var existing = await GetAlertsForCoinAsync(coinId, cancellationToken);
        var updated = existing
            .Where(a => a.Id != alertId)
            .ToList();

        if (updated.Count == 0)
        {
            await db.KeyDeleteAsync(key);
        }
        else
        {
            var json = JsonSerializer.Serialize(updated);
            await db.StringSetAsync(key, json, CacheExpiry);
        }
    }

    public async Task ClearAlertsForCoinAsync(string coinId, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var key = GetKey(coinId);
        await db.KeyDeleteAsync(key);
    }
}
