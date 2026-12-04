using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        "logs/app-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        shared: true)
    .CreateLogger();

builder.Host.UseSerilog();

var app = builder.Build();

app.MapGet("/", (ILogger<Program> logger) =>
{
    logger.LogInformation("Home page requested.");

    return "Hello from .NET 10 CI/CD Pipeline! Version 2.0";
});

app.MapGet("/test-error", (ILogger<Program> logger) =>
{
    logger.LogError("Test error endpoint was called.");

    return Results.Problem("This is a test application error.");
});

app.Run();