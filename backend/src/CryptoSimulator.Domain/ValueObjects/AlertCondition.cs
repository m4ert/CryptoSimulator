namespace CryptoSimulator.Domain.ValueObjects;

/// <summary>
/// Defines when a price alert should trigger relative to the target price.
/// </summary>
public enum AlertCondition
{
    /// <summary>
    /// Alert triggers when price goes ABOVE the target price.
    /// </summary>
    Above = 1,

    /// <summary>
    /// Alert triggers when price goes BELOW the target price.
    /// </summary>
    Below = 2
}
