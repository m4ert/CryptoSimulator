using Microsoft.AspNetCore.Identity;

namespace CryptoSimulator.Domain.Aggregates;

/// <summary>
/// Application user extending ASP.NET Core Identity.
/// </summary>
public sealed class User : IdentityUser
{
    /// <summary>
    /// Display name shown in the UI.
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// When the user account was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Navigation property for the user's watchlist items.
    /// </summary>
    public ICollection<WatchlistItem> WatchlistItems { get; private set; } = new List<WatchlistItem>();

    /// <summary>
    /// Navigation property for refresh tokens.
    /// </summary>
    public ICollection<RefreshToken> RefreshTokens { get; private set; } = new List<RefreshToken>();
}
