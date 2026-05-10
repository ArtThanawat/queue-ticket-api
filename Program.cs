using Microsoft.EntityFrameworkCore;
using QueueTicketApi.Data;
using QueueTicketApi.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing.");

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    var allowedOrigins = builder.Configuration
        .GetSection("Cors:AllowedOrigins")
        .Get<string[]>() ?? [];

    options.AddPolicy("LocalWebApp", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<QueueTicketDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

var app = builder.Build();

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local"))
{
    app.MapOpenApi();
    await CreateDatabaseIfAvailableAsync(app);
}

app.UseCors("LocalWebApp");

var api = app.MapGroup("/api");

api.MapGet("/", () => Results.Ok(new
{
    name = "Queue Ticket API",
    status = "running"
}));

api.MapGet("/health", async (QueueTicketDbContext dbContext) =>
{
    try
    {
        var canConnect = await dbContext.Database.CanConnectAsync();

        return Results.Json(
            new
            {
                api = "ok",
                database = canConnect ? "connected" : "disconnected"
            },
            statusCode: canConnect
                ? StatusCodes.Status200OK
                : StatusCodes.Status503ServiceUnavailable);
    }
    catch (Exception ex)
    {
        return Results.Problem(
            title: "Database connection failed",
            detail: ex.Message,
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.Run();

static async Task CreateDatabaseIfAvailableAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
        .CreateLogger("DatabaseSetup");
    var dbContext = scope.ServiceProvider.GetRequiredService<QueueTicketDbContext>();

    try
    {
        await dbContext.Database.EnsureCreatedAsync();

        if (!await dbContext.QueueCounters.AnyAsync())
        {
            dbContext.QueueCounters.Add(new QueueCounter
            {
                Id = 1,
                CurrentIndex = 0,
                UpdatedAt = DateTimeOffset.UtcNow
            });

            await dbContext.SaveChangesAsync();
        }
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Database is not ready yet. Start SQL Server with docker compose, then run the API again.");
    }
}
