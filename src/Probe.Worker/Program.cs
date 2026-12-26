using Probe.Worker;
using OpenTelemetry.Metrics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<ProbeOptions>(builder.Configuration.GetSection(ProbeOptions.SectionName));

builder.Services.AddHttpClient("probe");
builder.Services.AddHostedService<Worker>();
// conditionally select the event publisher implementation based on configuration
var egEndpoint = builder.Configuration["EventGrid:Endpoint"];
var egSasKey = builder.Configuration["EventGrid:SasKey"];

if (!string.IsNullOrWhiteSpace(egEndpoint) && !string.IsNullOrWhiteSpace(egSasKey))
{
    builder.Services.AddHttpClient("eventgrid");
    builder.Services.AddSingleton<IEventPublisher>(sp => new EventGridPublisher(
        sp.GetRequiredService<ILogger<EventGridPublisher>>(),
        sp.GetRequiredService<IHttpClientFactory>(),
        egEndpoint,
        egSasKey));
}
else
{
    builder.Services.AddSingleton<IEventPublisher, InMemoryEventPublisher>();
}

// Collect our custom probe metrics and expose them in Prometheus format
builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics => metrics.AddMeter("Probe.Worker").AddPrometheusExporter());

var app = builder.Build();
app.MapPrometheusScrapingEndpoint(); // serves GET /metrics
app.Run();
