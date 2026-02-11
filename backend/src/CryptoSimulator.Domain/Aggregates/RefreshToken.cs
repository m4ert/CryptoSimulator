namespace CryptoSimulator.Domain.Aggregates;

/// <summary>
/// Represents a refresh token for JWT authentication.
/// </summary>
public sealed class RefreshToken
{
    /// <summary>
    /// Unique identifier for this token.
    /// </summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>
    /// Foreign key to the owning user.
    /// </summary>
    public string UserId { get; private set; } = null!;

    /// <summary>
    /// Navigation property to the user.
    /// </summary>
    public User? User { get; private set; }

    /// <summary>
    /// The hashed refresh token value.
    /// </summary>
    /// <remarks>
    /// We store a hash, not the raw token, for security.
    /// The raw token is only known by the client.
    /// </remarks>
    public string TokenHash { get; private set; } = null!;

    /// <summary>
    /// When this token expires.
    /// </summary>
    public DateTimeOffset ExpiresAt { get; private set; }

    /// <summary>
    /// When this token was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// When this token was revoked (null if still valid).
    /// </summary>
    public DateTimeOffset? RevokedAt { get; private set; }

    /// <summary>
    /// Reason for revocation (optional).
    /// </summary>
    public string? RevokedReason { get; private set; }

    /// <summary>
    /// The token that replaced this one (for rotation tracking).
    /// </summary>
    public Guid? ReplacedByTokenId { get; private set; }

    /// <summary>
    /// Whether this token is currently valid.
    /// </summary>
    public bool IsValid => RevokedAt is null && ExpiresAt > DateTimeOffset.UtcNow;

    /// <summary>
    /// Whether this token has expired.
    /// </summary>
    public bool IsExpired => ExpiresAt <= DateTimeOffset.UtcNow;

    /// <summary>
    /// Whether this token has been revoked.
    /// </summary>
    public bool IsRevoked => RevokedAt is not null;

    // Private constructor for EF Core
    private RefreshToken() { }

    /// <summary>
    /// Creates a new refresh token.
    /// </summary>
    public static RefreshToken Create(
        string userId,
        string tokenHash,
        TimeSpan lifetime)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("UserId is required.", nameof(userId));
        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException("TokenHash is required.", nameof(tokenHash));

        return new RefreshToken
        {
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAt = DateTimeOffset.UtcNow.Add(lifetime)
        };
    }

    /// <summary>
    /// Revokes this token.
    /// </summary>
    public void Revoke(string? reason = null, Guid? replacedByTokenId = null)
    {
        RevokedAt = DateTimeOffset.UtcNow;
        RevokedReason = reason;
        ReplacedByTokenId = replacedByTokenId;
    }
}
