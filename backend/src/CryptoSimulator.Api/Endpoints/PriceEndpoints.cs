using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using CryptoSimulator.Application.DTOs;
using CryptoSimulator.Application.Queries;

namespace CryptoSimulator.Api.Endpoints;

/// <summary>
/// Defines all price-related HTTP endpoints.
/// </summary>
public static class PriceEndpoints
{
    /// <summary>
    /// Maps all price-related endpoints to the application.
    /// </summary>
    /// <remarks>
    /// WHY EXTENSION METHOD: Clean separation of endpoint configuration.
    /// Program.cs just calls `app.MapPriceEndpoints()`.
    /// </remarks>
    public static IEndpointRouteBuilder MapPriceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/prices")
            .WithTags("Prices")
            .WithOpenApi();

        // GET /api/prices - Get all current prices
        group.MapGet("/", GetAllPricesAsync)
            .WithName("GetAllPrices")
            .WithSummary("Get all current cryptocurrency prices")
            .WithDescription("Returns the latest price for all tracked cryptocurrencies.");

        // GET /api/prices/{symbol} - Get price by symbol
        group.MapGet("/{symbol}", GetPriceBySymbolAsync)
            .WithName("GetPriceBySymbol")
            .WithSummary("Get price for a specific cryptocurrency")
            .WithDescription("Returns the latest price for the specified cryptocurrency symbol.");

        return app;
    }

    /// <summary>
    /// Gets all current cryptocurrency prices.
    /// </summary>
    private static async Task<Ok<IReadOnlyList<CryptoPriceDto>>> GetAllPricesAsync(
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var query = new GetCurrentPricesQuery();
        var prices = await mediator.Send(query, cancellationToken);

        return TypedResults.Ok(prices);
    }

    /// <summary>
    /// Gets the price for a specific cryptocurrency.
    /// </summary>
    private static async Task<Results<Ok<CryptoPriceDto>, NotFound<string>>> GetPriceBySymbolAsync(
        string symbol,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var query = new GetPriceBySymbolQuery { Symbol = symbol };
        var price = await mediator.Send(query, cancellationToken);

        if (price is null)
        {
            return TypedResults.NotFound($"Cryptocurrency '{symbol}' not found.");
        }

        return TypedResults.Ok(price);
    }
}
