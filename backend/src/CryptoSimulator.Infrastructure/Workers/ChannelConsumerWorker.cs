using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using CryptoSimulator.Application.DTOs;
using CryptoSimulator.Application.Services;
using CryptoSimulator.Domain.Events;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Channels;
using CryptoSimulator.Infrastructure.Caching;
using CryptoSimulator.Infrastructure.Persistence;
using CryptoSimulator.Infrastructure.SignalR;

namespace CryptoSimulator.Infrastructure.Workers;

/// <summary>
/// Background worker that consumes price updates from the channel
/// and broadcasts them to connected SignalR clients.
/// </summary>
public sealed class ChannelConsumerWorker : BackgroundService
{
    private readonly IPriceChannel _priceChannel;
    private readonly IHubContext<CryptoPriceHub, ICryptoPriceClient> _hubContext;
    private readonly TimeProvider _timeProvider;
    private readonly IAlertCacheService _alertCache;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<ChannelConsumerWorker> _logger;

    // Batching for persistence
    private readonly Channel<PriceHistoryEntity> _persistenceChannel;
    private const int BatchSize = 100;
    private static readonly TimeSpan BatchTimeout = TimeSpan.FromSeconds(5);

    // Metrics for monitoring
    private long _messagesProcessed;
    private long _messagesBroadcast;
    private long _alertsTriggered;

    public ChannelConsumerWorker(
        IPriceChannel priceChannel,
        IHubContext<CryptoPriceHub, ICryptoPriceClient> hubContext,
        TimeProvider timeProvider,
        IAlertCacheService alertCache,
        IServiceScopeFactory serviceScopeFactory,
        ILogger<ChannelConsumerWorker> logger)
    {
        _priceChannel = priceChannel ?? throw new ArgumentNullException(nameof(priceChannel));
        _hubContext = hubContext ?? throw new ArgumentNullException(nameof(hubContext));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _alertCache = alertCache ?? throw new ArgumentNullException(nameof(alertCache));
        _serviceScopeFactory = serviceScopeFactory ?? throw new ArgumentNullException(nameof(serviceScopeFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        
        // Create an unbounded channel for the persistence worker
        // This decouples the fast alert checking from the slower DB writes
        _persistenceChannel = Channel.CreateUnbounded<PriceHistoryEntity>();
    }

    /// <summary>
    /// Main consumption loop - reads from channel and broadcasts to SignalR.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Channel consumer starting, waiting for price updates...");

        // Start the persistence loop in the background
        _ = ProcessPersistenceQueueAsync(stoppingToken);

        try
        {
            await foreach (var priceEvent in _priceChannel.ReadAllAsync(stoppingToken).ConfigureAwait(false))
            {
                Interlocked.Increment(ref _messagesProcessed);

                try
                {
                    // Map to DTO
                    var dto = MapToDto(priceEvent);
                    
                    // Queue for persistence (fire and forget)
                    var entity = PriceHistoryEntity.Create(
                        priceEvent.Symbol.Value, 
                        priceEvent.CurrentPrice.Amount, 
                        priceEvent.CurrentPrice.Timestamp);
                    
                    _persistenceChannel.Writer.TryWrite(entity);

                    // Check for alerts (Critical path - must be fast)
                    await CheckAlertsAsync(priceEvent, stoppingToken).ConfigureAwait(false);

                    // Broadcast to ALL connected clients
                    await _hubContext.Clients.All
                        .ReceivePriceUpdate(dto)
                        .ConfigureAwait(false);

                    Interlocked.Increment(ref _messagesBroadcast);

                    // Log periodically for monitoring (not every message)
                    if (_messagesBroadcast % 100 == 0)
                    {
                        _logger.LogDebug(
                            "Broadcast progress: {Broadcast} messages sent, channel depth: {ChannelDepth}",
                            _messagesBroadcast,
                            _priceChannel.Count);
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // Log but don't stop - one broadcast failure shouldn't kill the consumer
                    _logger.LogWarning(
                        ex,
                        "Failed to broadcast price update for {Symbol}",
                        priceEvent.Symbol.Value);
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation(
                "Channel consumer stopping. Processed: {Processed}, Broadcast: {Broadcast}",
                _messagesProcessed,
                _messagesBroadcast);
        }
    }

    private async Task CheckAlertsAsync(PriceUpdatedEvent priceEvent, CancellationToken cancellationToken)
    {
        try
        {
            var coinId = priceEvent.Symbol.Value;
            var currentPrice = priceEvent.CurrentPrice.Amount;

            // Fast O(1) lookup from Redis
            var alerts = await _alertCache.GetAlertsForCoinAsync(coinId, cancellationToken);
            
            if (alerts.Count == 0) return;

            foreach (var alert in alerts)
            {
                bool isTriggered = alert.Condition switch
                {
                    Domain.ValueObjects.AlertCondition.Above => currentPrice >= alert.TargetPrice,
                    Domain.ValueObjects.AlertCondition.Below => currentPrice <= alert.TargetPrice,
                    _ => false
                };

                if (isTriggered)
                {
                    // Trigger SignalR notification to specific user
                    await _hubContext.Clients.User(alert.UserId)
                        .AlertTriggered(new 
                        {
                            alert.CoinId,
                            alert.TargetPrice,
                            CurrentPrice = currentPrice,
                            Condition = alert.Condition.ToString(),
                            TriggeredAt = DateTimeOffset.UtcNow
                        }, cancellationToken);

                    // Invalidate in cache/db if needed (handled by separate command usually)
                    // For now, we just notify. The client should refresh/ack.
                    Interlocked.Increment(ref _alertsTriggered);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking alerts for {Symbol}", priceEvent.Symbol.Value);
        }
    }

    private async Task ProcessPersistenceQueueAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Persistence worker loop started");
        
        var batch = new List<PriceHistoryEntity>(BatchSize);
        
        try
        {
            while (await _persistenceChannel.Reader.WaitToReadAsync(stoppingToken))
            {
                // Read until batch is full or channel is empty
                while (batch.Count < BatchSize && _persistenceChannel.Reader.TryRead(out var entity))
                {
                    batch.Add(entity);
                }

                if (batch.Count > 0)
                {
                    await PersistBatchAsync(batch, stoppingToken);
                    batch.Clear();
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Graceful shutdown
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Persistence worker crashed!");
        }
    }

    private async Task PersistBatchAsync(List<PriceHistoryEntity> batch, CancellationToken cancellationToken)
    {
        try
        {
            // Create a scope for the DbContext
            using var scope = _serviceScopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            
            await dbContext.PriceHistory.AddRangeAsync(batch, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist batch of {Count} price records", batch.Count);
        }
    }

    /// <summary>
    /// Maps a domain event to a DTO for transmission.
    /// </summary>
    private static CryptoPriceDto MapToDto(PriceUpdatedEvent @event) => new()
    {
        Symbol = @event.Symbol.Value,
        Name = GetCryptoName(@event.Symbol.Value),
        Price = @event.CurrentPrice.Amount,
        Currency = @event.CurrentPrice.Currency,
        Timestamp = @event.CurrentPrice.Timestamp,
        ChangePercent = @event.ChangePercentage,
        Direction = @event.Direction switch
        {
            PriceDirection.Up => "up",
            PriceDirection.Down => "down",
            _ => "unchanged"
        }
    };

    private static string GetCryptoName(string symbol) => symbol.ToUpperInvariant() switch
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
