using System.Threading.Channels;
using CryptoSimulator.Application.Services;
using CryptoSimulator.Domain.Events;

namespace CryptoSimulator.Infrastructure.Channels;

/// <summary>
/// Bounded channel implementation for price update events.
/// Acts as a buffer between the high-frequency price simulator
/// and the SignalR broadcasting mechanism.
/// </summary>
public sealed class PriceChannel : IPriceChannel
{
    // The underlying channel - this is the core primitive
    private readonly Channel<PriceUpdatedEvent> _channel;

    /// <summary>
    /// Creates a new bounded price channel.
    /// </summary>
    /// <param name="capacity">Maximum number of items the channel can hold</param>
    public PriceChannel(int capacity = 1000)
    {
        var options = new BoundedChannelOptions(capacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false,

            // Allow synchronous continuations for performance when possible
            AllowSynchronousContinuations = true
        };

        _channel = Channel.CreateBounded<PriceUpdatedEvent>(options);
    }

    /// <inheritdoc />
    public ValueTask WriteAsync(PriceUpdatedEvent @event, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(@event);

        // TryWrite returns immediately if there's space
        // This is the fast path - no async needed
        if (_channel.Writer.TryWrite(@event))
        {
            // Return completed ValueTask (no allocation!)
            return ValueTask.CompletedTask;
        }

        // Slow path: channel is full, need to wait asynchronously
        // This creates a Task, but only when backpressure is needed
        return WriteSlowPathAsync(@event, cancellationToken);
    }

    /// <summary>
    /// Slow path for when the channel is full and we need to wait.
    /// </summary>
    private async ValueTask WriteSlowPathAsync(
        PriceUpdatedEvent @event,
        CancellationToken cancellationToken)
    {
        await _channel.Writer
            .WriteAsync(@event, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public IAsyncEnumerable<PriceUpdatedEvent> ReadAllAsync(CancellationToken cancellationToken = default)
    {
        // ReadAllAsync yields items as they become available
        return _channel.Reader.ReadAllAsync(cancellationToken);
    }

    /// <inheritdoc />
    public int Count => _channel.Reader.Count;

    /// <inheritdoc />
    public bool CanWrite => _channel.Writer.TryWrite(null!) is false && 
                            _channel.Reader.Count < 1000; // Approximation
}
