namespace CryptoSimulator.Application.DTOs;

// Data Transfer Objects for watchlist operations.

public record WatchlistItemDto(
    Guid Id,
    string CoinId,
    decimal TargetPrice,
    string Condition,
    bool IsActive,
    DateTimeOffset CreatedAt
);

public record CreateWatchlistItemRequest(
    string CoinId,
    decimal TargetPrice,
    string Condition // "Above" or "Below"
); 
