using CryptoSimulator.Domain.Events;
using CryptoSimulator.Domain.ValueObjects;

namespace CryptoSimulator.Domain.Aggregates;

/// <summary>
/// Aggregate Root representing a cryptocurrency and its current price.
/// This is the main entity in our domain model.
/// </summary>
public sealed class CryptoPrice
{
    // Private backing field for encapsulation
    private Price _currentPrice;
    private readonly List<PriceUpdatedEvent> _domainEvents = new();

    /// <summary>
    /// The cryptocurrency symbol (e.g., BTC, ETH)
    /// </summary>
    public CryptoSymbol Symbol { get; }

    /// <summary>
    /// The full name of the cryptocurrency
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// The current price of the cryptocurrency
    /// </summary>
    public Price CurrentPrice => _currentPrice;

    /// <summary>
    /// Domain events raised by this aggregate, waiting to be dispatched.
    /// </summary>
    public IReadOnlyCollection<PriceUpdatedEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Creates a new CryptoPrice aggregate.
    /// </summary>
    /// <param name="symbol">The cryptocurrency symbol</param>
    /// <param name="name">The display name</param>
    /// <param name="initialPrice">The initial price</param>
    /// <exception cref="ArgumentNullException">If any required parameter is null</exception>
    public CryptoPrice(CryptoSymbol symbol, string name, Price initialPrice)
    {
        Symbol = symbol ?? throw new ArgumentNullException(nameof(symbol));
        Name = !string.IsNullOrWhiteSpace(name) 
            ? name 
            : throw new ArgumentException("Name cannot be empty.", nameof(name));
        _currentPrice = initialPrice ?? throw new ArgumentNullException(nameof(initialPrice));
    }

    /// <summary>
    /// Updates the price and raises a domain event.
    /// </summary>
    /// <param name="newPrice">The new price</param>
    public void UpdatePrice(Price newPrice)
    {
        ArgumentNullException.ThrowIfNull(newPrice);

        var previousPrice = _currentPrice;
        _currentPrice = newPrice;

        // Raise domain event so other parts of the system can react
        // For example, the SignalR broadcaster listens to these events
        var @event = new PriceUpdatedEvent(Symbol, newPrice, previousPrice);
        _domainEvents.Add(@event);
    }

    /// <summary>
    /// Clears all pending domain events.
    /// </summary>
    public void ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>
    /// Factory method to create a crypto with an initial USD price.
    /// </summary>
    public static CryptoPrice Create(
        string symbol, 
        string name, 
        decimal initialPriceUsd,
        TimeProvider? timeProvider = null)
    {
        var cryptoSymbol = new CryptoSymbol(symbol);
        var price = timeProvider is not null
            ? Price.CreateAt(initialPriceUsd, timeProvider)
            : Price.CreateNow(initialPriceUsd);
            
        return new CryptoPrice(cryptoSymbol, name, price);
    }
}
