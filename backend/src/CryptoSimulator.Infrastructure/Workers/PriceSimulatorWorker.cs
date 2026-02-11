using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using CryptoSimulator.Application.Services;
using CryptoSimulator.Domain.Aggregates;
using CryptoSimulator.Domain.ValueObjects;

namespace CryptoSimulator.Infrastructure.Workers;

/// <summary>
/// Background worker that simulates high-frequency cryptocurrency price updates.
/// Writes to the price channel, demonstrating producer/consumer patterns.
/// </summary>
public sealed class PriceSimulatorWorker : BackgroundService
{
    private readonly IPriceStore _priceStore;
    private readonly IPriceChannel _priceChannel;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<PriceSimulatorWorker> _logger;

    // Simulation configuration
    private static readonly TimeSpan UpdateInterval = TimeSpan.FromMilliseconds(100);
    private static readonly double MaxPriceChangePercent = 0.5; // Max % change per update

    // List of symbols to simulate
    private static readonly string[] Symbols = 
    {
        "BTC", "ETH", "SOL", "ADA", "DOT",
        "AVAX", "MATIC", "LINK", "UNI", "ATOM"
    };

    // Random number generator (thread-safe in .NET 6+)
    private readonly Random _random = Random.Shared;

    public PriceSimulatorWorker(
        IPriceStore priceStore,
        IPriceChannel priceChannel,
        TimeProvider timeProvider,
        ILogger<PriceSimulatorWorker> logger)
    {
        _priceStore = priceStore ?? throw new ArgumentNullException(nameof(priceStore));
        _priceChannel = priceChannel ?? throw new ArgumentNullException(nameof(priceChannel));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Main execution loop for the background service.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Price simulator starting. Update interval: {Interval}ms",
            UpdateInterval.TotalMilliseconds);

        using var timer = new PeriodicTimer(UpdateInterval);

        try
        {
            // WaitForNextTickAsync returns false when cancelled
            while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
            {
                await SimulatePriceUpdatesAsync(stoppingToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // Normal shutdown, don't log as error
            _logger.LogInformation("Price simulator stopping gracefully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Price simulator encountered an error");
            throw; // Re-throw to let the host handle it
        }
    }

    /// <summary>
    /// Simulates price updates for all tracked cryptocurrencies.
    /// </summary>
    private async ValueTask SimulatePriceUpdatesAsync(CancellationToken cancellationToken)
    {
        // Select 2-4 random symbols to update this tick (realistic behavior)
        var symbolsToUpdate = Symbols
            .OrderBy(_ => _random.Next())
            .Take(_random.Next(2, 5))
            .ToArray();

        foreach (var symbol in symbolsToUpdate)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            var existingPrice = _priceStore.GetBySymbol(symbol);
            if (existingPrice is null)
            {
                continue;
            }

            // Calculate new price with random walk
            var currentAmount = existingPrice.CurrentPrice.Amount;
            var changePercent = (_random.NextDouble() - 0.5) * 2 * MaxPriceChangePercent;
            var newAmount = currentAmount * (1 + (decimal)changePercent / 100);

            // Ensure price doesn't go negative
            newAmount = Math.Max(newAmount, 0.01m);

            // Update the aggregate
            var newPrice = Price.CreateAt(
                Math.Round(newAmount, 4),
                _timeProvider,
                existingPrice.CurrentPrice.Currency);

            existingPrice.UpdatePrice(newPrice);

            // Get the domain event and publish to channel
            var domainEvent = existingPrice.DomainEvents.LastOrDefault();
            if (domainEvent is not null)
            {
                // Write to channel - this is where backpressure happens
                // If channel is full, this await will wait until space available
                await _priceChannel.WriteAsync(domainEvent, cancellationToken).ConfigureAwait(false);

                existingPrice.ClearDomainEvents();
            }

            // Update the store with new state
            _priceStore.AddOrUpdate(existingPrice);
        }
    }
}
