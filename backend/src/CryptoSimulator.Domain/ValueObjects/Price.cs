namespace CryptoSimulator.Domain.ValueObjects;

/// <summary>
/// Represents a cryptocurrency price at a specific point in time.
/// </summary>
public sealed record Price
{
    /// <summary>
    /// The price amount (e.g., 45000.50 for $45,000.50)
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// The currency the price is denominated in (e.g., "USD", "EUR")
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// When this price was recorded/observed
    /// </summary>
    public DateTimeOffset Timestamp { get; }

    /// <summary>
    /// Creates a new Price instance with validation.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown if amount is negative or currency is empty</exception>
    public Price(decimal amount, string currency, DateTimeOffset timestamp)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Price amount cannot be negative.", nameof(amount));
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency cannot be null or empty.", nameof(currency));
        }

        Amount = amount;
        Currency = currency.ToUpperInvariant();
        Timestamp = timestamp;
    }

    /// <summary>
    /// Creates a price with the current timestamp.
    /// </summary>
    public static Price CreateNow(decimal amount, string currency = "USD")
        => new(amount, currency, DateTimeOffset.UtcNow);

    /// <summary>
    /// Creates a price using a TimeProvider for testability.
    /// </summary>
    public static Price CreateAt(decimal amount, TimeProvider timeProvider, string currency = "USD")
        => new(amount, currency, timeProvider.GetUtcNow());

    public override string ToString() => $"{Amount:N2} {Currency}";
}
