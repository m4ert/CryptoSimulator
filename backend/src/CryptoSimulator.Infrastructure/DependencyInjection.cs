using Microsoft.Extensions.DependencyInjection;
using CryptoSimulator.Application.Services;
using CryptoSimulator.Infrastructure.Resilience;
using Microsoft.AspNetCore.Identity;
using CryptoSimulator.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Aspire.Npgsql.EntityFrameworkCore.PostgreSQL;
using CryptoSimulator.Infrastructure.Caching;
using CryptoSimulator.Infrastructure.Channels;
using CryptoSimulator.Infrastructure.Persistence;
using CryptoSimulator.Infrastructure.State;
using CryptoSimulator.Infrastructure.Workers;
using Microsoft.Extensions.Hosting;

namespace CryptoSimulator.Infrastructure;

/// <summary>
/// Extension methods for registering infrastructure services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds all infrastructure services to the DI container.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IHostApplicationBuilder builder, string connectionName)
    {
        var services = builder.Services;
        // Register the bounded channel as singleton (shared buffer)
        services.AddSingleton<IPriceChannel>(sp =>
        {
            // Capacity of 1000 provides
            return new PriceChannel(capacity: 1000);
        });

        // Register the in-memory price store as singleton (shared state)
        services.AddSingleton<IPriceStore, InMemoryPriceStore>();

        // Register background workers
        services.AddHostedService<PriceSimulatorWorker>();
        services.AddHostedService<ChannelConsumerWorker>();

        // Register Redis Cache Service
        services.AddSingleton<IAlertCacheService, RedisAlertCacheService>();

        // Register EF Core DbContext with Aspire PostgreSQL
        builder.AddNpgsqlDbContext<ApplicationDbContext>(connectionName, settings =>
        {
            settings.DisableRetry = true; // Retry handled by Resiliency
        });
        

        // Register Identity
        services.AddIdentityCore<User>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>();

        // Add Polly resilience policies
        services.AddPollyPolicies();

        return services;
    }
}
