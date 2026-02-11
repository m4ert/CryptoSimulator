using System.Net;
using Aspire.Hosting;                 
using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("redis")
    .WithLifetime(ContainerLifetime.Persistent); // Keep container running between restarts for faster dev iteration

var postgres = builder
    .AddPostgres("postgres");

var database = postgres.AddDatabase("CryptoSimulatordb");

var api = builder.AddProject<Projects.CryptoSimulator_Api>("api")
    .WithReference(redis) // Inject Redis connection info via service discovery
    .WaitFor(redis)       // Ensure Redis is healthy before starting API
    .WithReference(database) // Inject PostgreSQL connection
    .WaitFor(database)    // Ensure database is healthy before starting API#1#
    .WithExternalHttpEndpoints(); // Expose HTTP endpoints externally


var frontend = builder.AddExecutable("frontend", "bun", "../../frontend", "run", "start")
    .WithReference(api)  // Pass API URL to frontend for SignalR connection
    .WaitFor(api)        // Ensure API is ready before starting frontend
    #if DEBUG
    .WithHttpEndpoint(port: 4200, env: "PORT")
    #else
    .WithHttpEndpoint(env: "PORT") // Angular will read PORT from environment
    #endif
    .WithExternalHttpEndpoints();

builder.Build().Run();
