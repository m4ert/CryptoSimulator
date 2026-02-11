namespace CryptoSimulator.Domain.ValueObjects;

/// <summary>
/// Represents a cryptocurrency trading symbol (e.g., BTC, ETH, SOL).
/// </summary>
public sealed record CryptoSymbol
{
    /// <summary>
    /// The normalized (uppercase) symbol value.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Creates a new CryptoSymbol with validation.
    /// </summary>
    /// <param name="symbol">The symbol string (e.g., "BTC", "ETH")</param>
    /// <exception cref="ArgumentException">Thrown if symbol is null or whitespace</exception>
    public CryptoSymbol(string symbol)
    {
        if (string.IsNullOrWhiteSpace(symbol))
        {
            throw new ArgumentException("Crypto symbol cannot be null or empty.", nameof(symbol));
        }

        // Normalize to uppercase for consistent comparison
        Value = symbol.ToUpperInvariant();
    }

    /// <summary>
    /// Implicit conversion from string for convenience.
    /// </summary>
    /// <remarks>
    /// Allows natural usage like: CryptoSymbol symbol = "BTC";
    /// while still enforcing validation through the constructor.
    /// </remarks>
    public static implicit operator CryptoSymbol(string symbol) => new(symbol);

    /// <summary>
    /// Implicit conversion to string for interoperability.
    /// </summary>
    public static implicit operator string(CryptoSymbol symbol) => symbol.Value;

    public override string ToString() => Value;
}
