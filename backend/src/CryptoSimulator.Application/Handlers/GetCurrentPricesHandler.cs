using CryptoSimulator.Application.DTOs;
using CryptoSimulator.Application.Queries;
using CryptoSimulator.Application.Services;
using MediatR;
using CryptoSimulator.Domain.Aggregates;

namespace CryptoSimulator.Application.Handlers;

/// <summary>
/// Handles queries for retrieving current cryptocurrency prices.
/// </summary>
public sealed class GetCurrentPricesHandler(IPriceStore priceStore)
    : IRequestHandler<GetCurrentPricesQuery, IReadOnlyList<CryptoPriceDto>>
{
    private readonly IPriceStore _priceStore = priceStore ?? throw new ArgumentNullException(nameof(priceStore));

    /// <summary>
    /// Handles the query by fetching all prices and mapping to DTOs.
    /// </summary>
    public Task<IReadOnlyList<CryptoPriceDto>> Handle(
        GetCurrentPricesQuery request,
        CancellationToken cancellationToken)
    {
        var prices = _priceStore.GetAll();

        // Filter by symbols if specified
        if (request.Symbols is { Count: > 0 })
        {
            var symbolSet = new HashSet<string>(
                request.Symbols, 
                StringComparer.OrdinalIgnoreCase);
            prices = prices.Where(p => symbolSet.Contains(p.Symbol.Value)).ToList();
        }

        // Map domain objects to DTOs
        IReadOnlyList<CryptoPriceDto> result = prices
            .Select(MapToDto)
            .OrderBy(p => p.Symbol)
            .ToList();

        return Task.FromResult(result);
    }

    private static CryptoPriceDto MapToDto(CryptoPrice crypto) => new()
    {
        Symbol = crypto.Symbol.Value,
        Name = crypto.Name,
        Price = crypto.CurrentPrice.Amount,
        Currency = crypto.CurrentPrice.Currency,
        Timestamp = crypto.CurrentPrice.Timestamp,
        ChangePercent = null, // No change info on simple read
        Direction = "unchanged"
    };
}

/// <summary>
/// Handles single symbol price queries.
/// </summary>
public sealed class GetPriceBySymbolHandler(IPriceStore priceStore)
    : IRequestHandler<GetPriceBySymbolQuery, CryptoPriceDto?>
{
    private readonly IPriceStore _priceStore = priceStore ?? throw new ArgumentNullException(nameof(priceStore));

    public Task<CryptoPriceDto?> Handle(
        GetPriceBySymbolQuery request,
        CancellationToken cancellationToken)
    {
        var crypto = _priceStore.GetBySymbol(request.Symbol);

        if (crypto is null)
        {
            return Task.FromResult<CryptoPriceDto?>(null);
        }

        var dto = new CryptoPriceDto
        {
            Symbol = crypto.Symbol.Value,
            Name = crypto.Name,
            Price = crypto.CurrentPrice.Amount,
            Currency = crypto.CurrentPrice.Currency,
            Timestamp = crypto.CurrentPrice.Timestamp,
            ChangePercent = null,
            Direction = "unchanged"
        };

        return Task.FromResult<CryptoPriceDto?>(dto);
    }
}
