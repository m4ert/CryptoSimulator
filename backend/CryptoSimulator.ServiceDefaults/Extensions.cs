using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace Microsoft.Extensions.Hosting;

/// <summary>
/// Extension methods for configuring default services in an Aspire application.
/// These defaults provide production-ready observability out of the box.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Adds standard Aspire service defaults including:
    /// - OpenTelemetry for distributed tracing and metrics
    /// - Default health checks
    /// - Service discovery configuration
    /// </summary>
    public static IHostApplicationBuilder AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        // Configure OpenTelemetry for the Aspire dashboard
        builder.ConfigureOpenTelemetry();

        // Add default health check endpoints
        builder.AddDefaultHealthChecks();

        // Configure service discovery for inter-service communication
        builder.Services.AddServiceDiscovery();

        // Configure HTTP client defaults with resilience
        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            // Add resilience handlers (retry, circuit breaker) to all HTTP clients
            http.AddStandardResilienceHandler();

            // Enable service discovery for HTTP clients
            http.AddServiceDiscovery();
        });

        return builder;
    }

    /// <summary>
    /// Configures OpenTelemetry for distributed tracing, metrics, and logging.
    /// This data is displayed in the Aspire dashboard during development
    /// and can be exported to production APM systems.
    /// </summary>
    public static IHostApplicationBuilder ConfigureOpenTelemetry(this IHostApplicationBuilder builder)
    {
        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });

        builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics =>
            {
                metrics.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation();
            })
            .WithTracing(tracing =>
            {
                tracing.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation();
            });

        builder.AddOpenTelemetryExporters();

        return builder;
    }

    /// <summary>
    /// Configures OTLP exporters for sending telemetry data.
    /// In development, this sends data to the Aspire dashboard.
    /// In production, configure this to send to your APM system.
    /// </summary>
    private static IHostApplicationBuilder AddOpenTelemetryExporters(this IHostApplicationBuilder builder)
    {
        var useOtlpExporter = !string.IsNullOrWhiteSpace(
            builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]);

        if (useOtlpExporter)
        {
            builder.Services.AddOpenTelemetry().UseOtlpExporter();
        }

        return builder;
    }

    /// <summary>
    /// Adds default health check configuration.
    /// </summary>
    public static IHostApplicationBuilder AddDefaultHealthChecks(this IHostApplicationBuilder builder)
    {
        builder.Services.AddHealthChecks()
            // Add a default liveness check to ensure the app is running
            .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

        return builder;
    }

    /// <summary>
    /// Maps the standard health check endpoints.
    /// - /health: Full health status (used by load balancers for readiness)
    /// - /alive: Simple liveness check (used by orchestrators for restarts)
    /// </summary>
    public static WebApplication MapDefaultEndpoints(this WebApplication app)
    {
        // All health checks (readiness probe)
        app.MapHealthChecks("/health");

        // Liveness probe - only checks if the app is running
        // Used by Kubernetes to restart crashed containers
        app.MapHealthChecks("/alive", new HealthCheckOptions
        {
            Predicate = r => r.Tags.Contains("live")
        });

        return app;
    }
}
