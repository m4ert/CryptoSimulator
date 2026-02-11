using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;

namespace CryptoSimulator.Infrastructure.Resilience;

/// <summary>
/// Factory for creating resilience pipelines using Polly.
/// </summary>
public static class PollyPolicies
{
    /// <summary>
    /// Standard configuration for external API calls.
    /// </summary>
    public static class ApiCalls
    {
        public const int MaxRetries = 3;
        public static readonly TimeSpan InitialDelay = TimeSpan.FromMilliseconds(200);
        public const int BackoffExponent = 2;
        public const int CircuitBreakerThreshold = 5;
        public static readonly TimeSpan CircuitBreakerDuration = TimeSpan.FromSeconds(30);
    }

    /// <summary>
    /// Creates a resilience pipeline with retry and circuit breaker for external API calls.
    /// </summary>
    /// <param name="logger">Logger for recording resilience events</param>
    /// <returns>A configured resilience pipeline</returns>
    public static ResiliencePipeline CreateApiCallPipeline(ILogger? logger = null)
    {
        return new ResiliencePipelineBuilder()
            // Retry strategy - first line of defense
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = ApiCalls.MaxRetries,

                // Exponential backoff: 200ms, 400ms, 800ms
                // This prevents thundering herd when many requests fail
                DelayGenerator = args =>
                {
                    var delay = ApiCalls.InitialDelay * 
                                Math.Pow(ApiCalls.BackoffExponent, args.AttemptNumber);
                    return new ValueTask<TimeSpan?>(TimeSpan.FromMilliseconds(delay.TotalMilliseconds));
                },

                // Only retry on transient exceptions
                ShouldHandle = new PredicateBuilder()
                    .Handle<HttpRequestException>()
                    .Handle<TimeoutException>()
                    .Handle<TaskCanceledException>(),

                OnRetry = args =>
                {
                    logger?.LogWarning(
                        "Retry attempt {AttemptNumber} after {Delay}ms due to: {Exception}",
                        args.AttemptNumber,
                        args.RetryDelay.TotalMilliseconds,
                        args.Outcome.Exception?.Message ?? "Unknown");
                    return ValueTask.CompletedTask;
                }
            })

            // Circuit breaker - prevents cascade failures
            .AddCircuitBreaker(new CircuitBreakerStrategyOptions
            {
                // Open circuit after 5 consecutive failures
                FailureRatio = 0.5,
                MinimumThroughput = ApiCalls.CircuitBreakerThreshold,

                // Keep circuit open for 30 seconds before trying again
                BreakDuration = ApiCalls.CircuitBreakerDuration,

                // Same exception types as retry
                ShouldHandle = new PredicateBuilder()
                    .Handle<HttpRequestException>()
                    .Handle<TimeoutException>()
                    .Handle<TaskCanceledException>(),

                OnOpened = args =>
                {
                    logger?.LogError(
                        "Circuit OPENED for {Duration}s due to: {Exception}",
                        args.BreakDuration.TotalSeconds,
                        args.Outcome.Exception?.Message ?? "Unknown");
                    return ValueTask.CompletedTask;
                },

                OnClosed = args =>
                {
                    logger?.LogInformation("Circuit CLOSED, resuming normal operation");
                    return ValueTask.CompletedTask;
                },

                OnHalfOpened = args =>
                {
                    logger?.LogInformation("Circuit HALF-OPEN, testing with next request");
                    return ValueTask.CompletedTask;
                }
            })
            .Build();
    }

    /// <summary>
    /// Extension method to add Polly pipelines to DI container.
    /// </summary>
    public static IServiceCollection AddPollyPolicies(this IServiceCollection services)
    {
        // Register the API call pipeline as a singleton
        services.AddSingleton(sp =>
        {
            var logger = sp.GetRequiredService<ILogger<ResiliencePipeline>>();
            return CreateApiCallPipeline(logger);
        });

        return services;
    }
}