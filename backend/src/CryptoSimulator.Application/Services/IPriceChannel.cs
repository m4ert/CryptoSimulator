using CryptoSimulator.Domain.Aggregates;
using CryptoSimulator.Domain.Events;

namespace CryptoSimulator.Application.Services;

/// <summary>
/// Abstraction for the price update channel used for backpressure management.
/// The producer (simulator) writes to this channel, and consumers (SignalR)
/// read from it at their own pace.
/// </summary>
public interface IPriceChannel
{
    /// <summary>
    /// Writes a price update event to the channel.
    /// </summary>
    /// <param name="event">The price update event to publish</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>ValueTask that completes when the write succeeds or fails</returns>
    ValueTask WriteAsync(PriceUpdatedEvent @event, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads price update events from the channel.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Async enumerable of price events</returns>
    IAsyncEnumerable<PriceUpdatedEvent> ReadAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Current count of items in the channel (for diagnostics)
    /// </summary>
    int Count { get; }

    /// <summary>
    /// Whether the channel can accept more items (not at capacity)
    /// </summary>
    bool CanWrite { get; }
}

/// <summary>
/// Interface for the in-memory price store.
/// </summary>
public interface IPriceStore
{
    /// <summary>
    /// Gets all current prices.
    /// </summary>
    IReadOnlyList<CryptoPrice> GetAll();

    /// <summary>
    /// Gets a price by symbol.
    /// </summary>
    CryptoPrice? GetBySymbol(string symbol);

    /// <summary>
    /// Updates or adds a price.
    /// </summary>
    void AddOrUpdate(CryptoPrice price);
}
