using Microsoft.Extensions.Caching.Memory;
using Telemetry.Api;

var builder = WebApplication.CreateBuilder(args);

// Configurable allowed origins (defaults to local Vite dev server)
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? ["http://localhost:5173"];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.WithOrigins(allowedOrigins).WithMethods("GET")));

var prometheusUrl = builder.Configuration["Prometheus:BaseUrl"] ?? "http://localhost:9090";

builder.Services.AddMemoryCache();
builder.Services.AddHttpClient("prometheus", client => client.BaseAddress = new Uri(prometheusUrl));
builder.Services.AddHostedService<PrometheusPoller>();

var app = builder.Build();

app.UseCors();
// Public read-only endpoint served strictly from RAM
app.MapGet("/api/stats", (IMemoryCache cache) =>
{
    var snapshot = cache.Get<StatsSnapshot>(PrometheusPoller.CacheKey);
    return snapshot is null ? Results.StatusCode(503) : Results.Ok(snapshot);
});

app.Run();