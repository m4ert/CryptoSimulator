namespace CryptoSimulator.Application.DTOs;

/// <summary>
/// Data transfer object representing cryptocurrency price information.
/// </summary>
public sealed record CryptoPriceDto
{
    /// <summary>
    /// The cryptocurrency symbol (e.g., "BTC", "ETH")
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// The display name (e.g., "Bitcoin", "Ethereum")
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The current price value
    /// </summary>
    public required decimal Price { get; init; }

    /// <summary>
    /// The currency denomination (e.g., "USD")
    /// </summary>
    public required string Currency { get; init; }

    /// <summary>
    /// When the price was last updated (ISO 8601 format)
    /// </summary>
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Price change percentage from previous update (null if first update)
    /// </summary>
    public decimal? ChangePercent { get; init; }

    /// <summary>
    /// Direction of price change: "up", "down", or "unchanged"
    /// </summary>
    public string Direction { get; init; } = "unchanged";
}

/// <summary>
/// DTO for a batch of price updates, typically sent over SignalR.
/// </summary>
public sealed record PriceBatchDto
{
    /// <summary>
    /// Collection of price updates in this batch
    /// </summary>
    public required IReadOnlyList<CryptoPriceDto> Prices { get; init; }

    /// <summary>
    /// Server timestamp when this batch was created
    /// </summary>
    public required DateTimeOffset ServerTime { get; init; }
}
