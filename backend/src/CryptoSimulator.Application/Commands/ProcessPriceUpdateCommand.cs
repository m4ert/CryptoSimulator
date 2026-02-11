using CryptoSimulator.Application.DTOs;
using MediatR;

namespace CryptoSimulator.Application.Commands;

/// <summary>
/// Command to process an incoming cryptocurrency price update.
/// This is the "write" side of CQRS - it mutates state.
/// </summary>
public sealed record ProcessPriceUpdateCommand : IRequest<CryptoPriceDto>
{
    /// <summary>
    /// The cryptocurrency symbol (e.g., "BTC")
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// The new price value
    /// </summary>
    public required  decimal Price { get; init; }

    /// <summary>
    /// The currency denomination (default: USD)
    /// </summary>
    public string Currency { get; init; } = "USD";

    /// <summary>
    /// When this price was observed (for ordering and staleness detection)
    /// </summary>
    public DateTimeOffset? Timestamp { get; init; }
}

/// <summary>
/// Command to process a batch of price updates atomically.
/// </summary>
public sealed record ProcessPriceBatchCommand : IRequest<PriceBatchDto>
{
    /// <summary>
    /// Collection of individual price updates
    /// </summary>
    public required IReadOnlyList<ProcessPriceUpdateCommand> Updates { get; init; }
}
