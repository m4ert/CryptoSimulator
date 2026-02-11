using CryptoSimulator.Application.DTOs;
using MediatR;

namespace CryptoSimulator.Application.Queries;

/// <summary>
/// Query to retrieve all current cryptocurrency prices.
/// This is the "read" side of CQRS - it only retrieves, never mutates.
/// </summary>
public sealed record GetCurrentPricesQuery : IRequest<IReadOnlyList<CryptoPriceDto>>
{
    /// <summary>
    /// Optional filter to get only specific symbols
    /// </summary>
    public IReadOnlyList<string>? Symbols { get; init; }
}

/// <summary>
/// Query to retrieve a single cryptocurrency's current price.
/// </summary>
public sealed record GetPriceBySymbolQuery : IRequest<CryptoPriceDto?>
{
    /// <summary>
    /// The cryptocurrency symbol to look up
    /// </summary>
    public required string Symbol { get; init; }
}
