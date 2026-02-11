using CryptoSimulator.Application.Commands;
using CryptoSimulator.Application.DTOs;
using CryptoSimulator.Application.Services;
using MediatR;
using CryptoSimulator.Domain.Aggregates;
using CryptoSimulator.Domain.Events;
using CryptoSimulator.Domain.ValueObjects;

namespace CryptoSimulator.Application.Handlers;

/// <summary>
/// Handles processing of individual price update commands.
/// </summary>
public sealed class ProcessPriceUpdateHandler : IRequestHandler<ProcessPriceUpdateCommand, CryptoPriceDto>
{
    private readonly IPriceStore _priceStore;
    private readonly IPriceChannel _priceChannel;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    /// Creates a new handler with required dependencies.
    /// </summary>
    public ProcessPriceUpdateHandler(
        IPriceStore priceStore,
        IPriceChannel priceChannel,
        TimeProvider timeProvider)
    {
        _priceStore = priceStore ?? throw new ArgumentNullException(nameof(priceStore));
        _priceChannel = priceChannel ?? throw new ArgumentNullException(nameof(priceChannel));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    /// <summary>
    /// Handles the price update command.
    /// </summary>
    public async Task<CryptoPriceDto> Handle(
        ProcessPriceUpdateCommand request,
        CancellationToken cancellationToken)
    {
        // Get or create the crypto aggregate
        var crypto = _priceStore.GetBySymbol(request.Symbol);
        var isNew = crypto is null;

        if (isNew)
        {
            // Create new aggregate for unknown symbols
            crypto = CryptoPrice.Create(
                request.Symbol,
                GetDefaultName(request.Symbol),
                request.Price,
                _timeProvider);
        }
        else
        {
            // Update existing aggregate with new price
            var newPrice = Price.CreateAt(request.Price, _timeProvider, request.Currency);
            crypto!.UpdatePrice(newPrice);
        }

        // Persist the updated aggregate (thread-safe operation)
        _priceStore.AddOrUpdate(crypto);

        // Get the domain event for publishing  
        var domainEvent = crypto.DomainEvents.LastOrDefault();
        if (domainEvent is not null)
        {
            // Publish to channel for SignalR broadcasting
            // Using ConfigureAwait(false) since this is library code
            // that doesn't need to resume on the original context
            await _priceChannel.WriteAsync(domainEvent, cancellationToken).ConfigureAwait(false);

            // Clear events after publishing to prevent duplicate dispatch
            crypto.ClearDomainEvents();
        }

        // Map to DTO and return
        return MapToDto(crypto, domainEvent);
    }

    /// <summary>
    /// Maps domain aggregate to DTO.
    /// </summary>
    private static CryptoPriceDto MapToDto(CryptoPrice crypto, PriceUpdatedEvent? @event)
    {
        return new CryptoPriceDto
        {
            Symbol = crypto.Symbol.Value,
            Name = crypto.Name,
            Price = crypto.CurrentPrice.Amount,
            Currency = crypto.CurrentPrice.Currency,
            Timestamp = crypto.CurrentPrice.Timestamp,
            ChangePercent = @event?.ChangePercentage,
            Direction = @event?.Direction switch
            {
                PriceDirection.Up => "up",
                PriceDirection.Down => "down",
                _ => "unchanged"
            }
        };
    }

    /// <summary>
    /// Gets a default display name for common crypto symbols.
    /// </summary>
    /// <remarks>
    /// In a real system, this would fetch from a reference data service.
    /// </remarks>
    private static string GetDefaultName(string symbol) => symbol.ToUpperInvariant() switch
    {
        "BTC" => "Bitcoin",
        "ETH" => "Ethereum",
        "SOL" => "Solana",
        "ADA" => "Cardano",
        "DOT" => "Polkadot",
        "AVAX" => "Avalanche",
        "MATIC" => "Polygon",
        "LINK" => "Chainlink",
        "UNI" => "Uniswap",
        "ATOM" => "Cosmos",
        _ => symbol
    };
}

/// <summary>
/// Handles batch price update commands.
/// </summary>
public sealed class ProcessPriceBatchHandler(IMediator mediator, TimeProvider timeProvider)
    : IRequestHandler<ProcessPriceBatchCommand, PriceBatchDto>
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    private readonly TimeProvider _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));

    /// <summary>
    /// Handles batch processing using parallel execution where possible.
    /// </summary>
    public async Task<PriceBatchDto> Handle(
        ProcessPriceBatchCommand request,
        CancellationToken cancellationToken)
    {
        // Execute all updates in parallel using Task.WhenAll
        // This is safe because each update is independent and the store is thread-safe
        var tasks = request.Updates.Select(update =>
            _mediator.Send(update, cancellationToken));

        var results = await Task.WhenAll(tasks)
            .ConfigureAwait(false);

        return new PriceBatchDto
        {
            Prices = results.ToList(),
            ServerTime = _timeProvider.GetUtcNow()
        };
    }
}
