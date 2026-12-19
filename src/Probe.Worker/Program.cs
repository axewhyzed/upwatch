using Probe.Worker;
using OpenTelemetry.Metrics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<ProbeOptions>(builder.Configuration.GetSection(ProbeOptions.SectionName));

builder.Services.AddHttpClient("probe");
builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<IEventPublisher, InMemoryEventPublisher>();

// Collect our custom probe metrics and expose them in Prometheus format
builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics => metrics.AddMeter("Probe.Worker").AddPrometheusExporter());

var app = builder.Build();
app.MapPrometheusScrapingEndpoint(); // serves GET /metrics
app.Run();
