using CryptoSimulator.Domain.ValueObjects;

namespace CryptoSimulator.Domain.Aggregates;

/// <summary>
/// A user's watchlist item with price alert configuration.
/// </summary>
public sealed class WatchlistItem
{
    /// <summary>
    /// Unique identifier for this watchlist item.
    /// </summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>
    /// Foreign key to the owning user.
    /// </summary>
    public string UserId { get; private set; } = null!;

    /// <summary>
    /// Navigation property to the user.
    /// </summary>
    public User? User { get; private set; }

    /// <summary>
    /// The cryptocurrency symbol (e.g., BTC, ETH).
    /// </summary>
    public string CoinId { get; private set; } = null!;

    /// <summary>
    /// The target price that triggers the alert.
    /// </summary>
    public decimal TargetPrice { get; private set; }

    /// <summary>
    /// Whether to alert when price goes Above or Below target.
    /// </summary>
    public AlertCondition Condition { get; private set; }

    /// <summary>
    /// Whether this alert is currently active.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// When this watchlist item was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// When this alert was last triggered (if ever).
    /// </summary>
    public DateTimeOffset? LastTriggeredAt { get; private set; }

    // Private constructor for EF Core
    private WatchlistItem() { }

    /// <summary>
    /// Creates a new watchlist item.
    /// </summary>
    public static WatchlistItem Create(
        string userId,
        string coinId,
        decimal targetPrice,
        AlertCondition condition)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("UserId is required.", nameof(userId));
        if (string.IsNullOrWhiteSpace(coinId))
            throw new ArgumentException("CoinId is required.", nameof(coinId));
        if (targetPrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(targetPrice), "Target price must be positive.");

        return new WatchlistItem
        {
            UserId = userId,
            CoinId = coinId.ToUpperInvariant(),
            TargetPrice = targetPrice,
            Condition = condition
        };
    }

    /// <summary>
    /// Checks if the alert should trigger based on current price.
    /// </summary>
    public bool ShouldTrigger(decimal currentPrice)
    {
        if (!IsActive) return false;

        return Condition switch
        {
            AlertCondition.Above => currentPrice >= TargetPrice,
            AlertCondition.Below => currentPrice <= TargetPrice,
            _ => false
        };
    }

    /// <summary>
    /// Marks the alert as triggered and optionally deactivates it.
    /// </summary>
    public void MarkTriggered(bool deactivate = true)
    {
        LastTriggeredAt = DateTimeOffset.UtcNow;
        if (deactivate)
        {
            IsActive = false;
        }
    }

    /// <summary>
    /// Deactivates this alert.
    /// </summary>
    public void Deactivate() => IsActive = false;

    /// <summary>
    /// Reactivates this alert.
    /// </summary>
    public void Reactivate() => IsActive = true;
}
