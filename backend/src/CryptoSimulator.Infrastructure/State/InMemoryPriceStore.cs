using System.Collections.Concurrent;
using CryptoSimulator.Application.Services;
using CryptoSimulator.Domain.Aggregates;
using CryptoSimulator.Domain.ValueObjects;

namespace CryptoSimulator.Infrastructure.State;

/// <summary>
/// Thread-safe in-memory store for cryptocurrency prices.
/// Uses ConcurrentDictionary for lock-free, thread-safe operations.
/// </summary>
public sealed class InMemoryPriceStore : IPriceStore
{
    // Key is the uppercase symbol for case-insensitive lookups
    private readonly ConcurrentDictionary<string, CryptoPrice> _prices;

    /// <summary>
    /// Creates a new in-memory price store with initial seed data.
    /// </summary>
    /// <param name="timeProvider">Time provider for creating initial prices</param>
    public InMemoryPriceStore(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        // Initialize with seed cryptocurrencies
        // These are the top cryptos that the simulator will update
        var seedData = new[]
        {
            CryptoPrice.Create("BTC", "Bitcoin", 67500.00m, timeProvider),
            CryptoPrice.Create("ETH", "Ethereum", 3450.00m, timeProvider),
            CryptoPrice.Create("SOL", "Solana", 175.00m, timeProvider),
            CryptoPrice.Create("ADA", "Cardano", 0.65m, timeProvider),
            CryptoPrice.Create("DOT", "Polkadot", 8.50m, timeProvider),
            CryptoPrice.Create("AVAX", "Avalanche", 42.00m, timeProvider),
            CryptoPrice.Create("MATIC", "Polygon", 0.95m, timeProvider),
            CryptoPrice.Create("LINK", "Chainlink", 18.50m, timeProvider),
            CryptoPrice.Create("UNI", "Uniswap", 12.00m, timeProvider),
            CryptoPrice.Create("ATOM", "Cosmos", 11.50m, timeProvider)
        };

        _prices = new ConcurrentDictionary<string, CryptoPrice>(
            seedData.Select(p => new KeyValuePair<string, CryptoPrice>(
                p.Symbol.Value.ToUpperInvariant(), p)),
            StringComparer.OrdinalIgnoreCase);
    }

    /// <inheritdoc />
    public IReadOnlyList<CryptoPrice> GetAll()
    {
        // ToList creates a snapshot
        return _prices.Values.ToList();
    }

    /// <inheritdoc />
    public CryptoPrice? GetBySymbol(string symbol)
    {
        if (string.IsNullOrWhiteSpace(symbol))
        {
            return null;
        }
        
        return _prices.GetValueOrDefault(symbol.ToUpperInvariant());
    }

    /// <inheritdoc />
    public void AddOrUpdate(CryptoPrice price)
    {
        ArgumentNullException.ThrowIfNull(price);

        _prices.AddOrUpdate(
            price.Symbol.Value.ToUpperInvariant(),
            price,                    // Value to add if key doesn't exist
            (_, __) => price);        // Value to set if key exists
    }
}
