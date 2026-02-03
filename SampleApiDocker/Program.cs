using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using SampleApiDocker;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

// ***** adding health checks middleware
var hc = builder.Services.AddHealthChecks();

// ***** if the application is running
hc.AddCheck(
    name: "self-live", 
    check: () => HealthCheckResult.Healthy("The application is running"),
    tags: ["live"]
);

// ***** if the application can serve requests
hc.AddCheck(
    name: "self-ready", 
    check: () => HealthCheckResult.Healthy("The application is ready to serve requests"),
    tags: ["ready"]
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseHttpsRedirection();
}

app.UseHealthChecks("/health", new HealthCheckOptions()
{
    AllowCachingResponses =  false,
    Predicate = r => r.Tags.Contains("live")
});

app.UseHealthChecks("/ready", new HealthCheckOptions()
{
    AllowCachingResponses =  false,
    Predicate = r => r.Tags.Contains("ready")
});

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast");

app.MapGet("/info", (IOptions<AppOptions> appOptions) =>
{
    return Results.Ok(new
    {
        ServiceName = appOptions?.Value.ServiceName,
        Environment = appOptions?.Value.EnvironmentLabel,
        Timestamp = DateTime.UtcNow
    });
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}