var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Hello from .NET 10 CI/CD Pipeline! Version 2.0");

app.Run();
