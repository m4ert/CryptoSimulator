using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Polly;
using CryptoSimulator.Application.DTOs;
using Microsoft.AspNetCore.Http;

namespace CryptoSimulator.Infrastructure.SignalR;

/// <summary>
/// Strongly-typed SignalR hub interface for price updates.
/// Clients must implement these methods to receive updates.
/// </summary>
public interface ICryptoPriceClient
{
    /// <summary>
    /// Called when a single price is updated.
    /// </summary>
    Task ReceivePriceUpdate(CryptoPriceDto price);

    /// <summary>
    /// Called when multiple prices are updated at once (batch).
    /// </summary>
    Task ReceivePriceBatch(PriceBatchDto batch);

    /// <summary>
    /// Called when a client first connects to send current state.
    /// </summary>
    Task ReceiveInitialPrices(IReadOnlyList<CryptoPriceDto> prices);

    /// <summary>
    /// Called when the server sends a status message.
    /// </summary>
    Task ReceiveStatus(string message);
    
    /// <summary>
    /// Called when alert is triggered.
    /// </summary>
    /// <param name="alertData"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task AlertTriggered(object alertData, CancellationToken token = default);
}

/// <summary>
/// SignalR hub for cryptocurrency price real-time updates.
/// </summary>
public class CryptoPriceHub(ILogger<CryptoPriceHub> logger) : Hub<ICryptoPriceClient>
{
    private readonly ILogger<CryptoPriceHub> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    /// <summary>
    /// Called when a new client connects to the hub.
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        var connectionId = Context.ConnectionId;
        var httpContext = Context.GetHttpContext();
        var clientIp = httpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        _logger.LogInformation(
            "Client connected: {ConnectionId} from {ClientIp}",
            connectionId,
            clientIp);

        // Notify the client that connection is ready
        await Clients.Caller.ReceiveStatus($"Connected to price stream. Connection ID: {connectionId}");

        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Called when a client disconnects from the hub.
    /// </summary>
    public override Task OnDisconnectedAsync(Exception? exception)
    {
        var connectionId = Context.ConnectionId;

        if (exception is null)
        {
            _logger.LogInformation(
                "Client disconnected normally: {ConnectionId}",
                connectionId);
        }
        else
        {
            _logger.LogWarning(
                exception,
                "Client disconnected with error: {ConnectionId}",
                connectionId);
        }

        return base.OnDisconnectedAsync(exception);
    }
}
