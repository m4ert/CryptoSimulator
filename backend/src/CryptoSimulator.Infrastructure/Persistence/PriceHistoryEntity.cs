namespace CryptoSimulator.Infrastructure.Persistence;

/// <summary>
/// Entity for batch-persisted price history.
/// </summary>
public sealed class PriceHistoryEntity
{
    /// <summary>
    /// Unique identifier.
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// The cryptocurrency symbol.
    /// </summary>
    public string Symbol { get; set; } = null!;

    /// <summary>
    /// The price at this point in time.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// The currency (e.g., USD).
    /// </summary>
    public string Currency { get; set; } = "USD";

    /// <summary>
    /// When this price was recorded.
    /// </summary>
    public DateTimeOffset Timestamp { get; set; }

    /// <summary>
    /// Create from price event data.
    /// </summary>
    public static PriceHistoryEntity Create(string symbol, decimal price, DateTimeOffset timestamp)
    {
        return new PriceHistoryEntity
        {
            Symbol = symbol.ToUpperInvariant(),
            Price = price,
            Timestamp = timestamp
        };
    }
}
