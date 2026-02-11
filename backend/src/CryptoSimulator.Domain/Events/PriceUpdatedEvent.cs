using CryptoSimulator.Domain.ValueObjects;

namespace CryptoSimulator.Domain.Events;

/// <summary>
/// Event raised when a cryptocurrency price has been updated.
/// This event is immutable and represents a fact that has occurred.
/// </summary>
public sealed record PriceUpdatedEvent
{
    /// <summary>
    /// The cryptocurrency symbol whose price was updated
    /// </summary>
    public CryptoSymbol Symbol { get; }

    /// <summary>
    /// The previous price (if any)
    /// </summary>
    public Price? PreviousPrice { get; }

    /// <summary>
    /// The new/current price
    /// </summary>
    public Price CurrentPrice { get; }

    /// <summary>
    /// When this event occurred
    /// </summary>
    public DateTimeOffset OccurredAt { get; }

    /// <summary>
    /// Calculated price change percentage (null if no previous price)
    /// </summary>
    public decimal? ChangePercentage => PreviousPrice is not null && PreviousPrice.Amount != 0
        ? (CurrentPrice.Amount - PreviousPrice.Amount) / PreviousPrice.Amount * 100
        : null;

    /// <summary>
    /// Indicates if the price went up, down, or stayed the same
    /// </summary>
    public PriceDirection Direction => PreviousPrice switch
    {
        null => PriceDirection.Unchanged,
        _ when CurrentPrice.Amount > PreviousPrice.Amount => PriceDirection.Up,
        _ when CurrentPrice.Amount < PreviousPrice.Amount => PriceDirection.Down,
        _ => PriceDirection.Unchanged
    };

    public PriceUpdatedEvent(
        CryptoSymbol symbol,
        Price currentPrice,
        Price? previousPrice = null,
        DateTimeOffset? occurredAt = null)
    {
        Symbol = symbol ?? throw new ArgumentNullException(nameof(symbol));
        CurrentPrice = currentPrice ?? throw new ArgumentNullException(nameof(currentPrice));
        PreviousPrice = previousPrice;
        OccurredAt = occurredAt ?? DateTimeOffset.UtcNow;
    }
}

/// <summary>
/// Represents the direction of a price change.
/// </summary>
public enum PriceDirection
{
    Unchanged = 0,
    Up = 1,
    Down = -1
}
