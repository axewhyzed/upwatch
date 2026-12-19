using System.Text.Json.Nodes;
using Microsoft.Extensions.Caching.Memory;

namespace Telemetry.Api;

public sealed class PrometheusPoller(ILogger<PrometheusPoller> logger, IHttpClientFactory httpClientFactory, IMemoryCache cache) : BackgroundService
{
    public const string CacheKey = "stats_snapshot";

    protected override async Task ExecuteAsync(CancellationToken cancelToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(15));

        // Fetch immediately on startup, then every 15 seconds
        do
        {
            await RefreshSnapshotAsync(cancelToken);
        }
        while (await timer.WaitForNextTickAsync(cancelToken));
    }

    private async Task RefreshSnapshotAsync(CancellationToken cancelToken)
    {
        try
        {
            var client = httpClientFactory.CreateClient("prometheus");
            var json = await client.GetStringAsync("/api/v1/query?query=probe_target_up", cancelToken);

            var results = JsonNode.Parse(json)?["data"]?["result"]?.AsArray();
            var targets = new List<TargetStatus>();

            if (results is not null)
            {
                foreach (var item in results)
                {
                    var name = item?["metric"]?["target"]?.GetValue<string>() ?? "unknown";
                    var value = item?["value"]?[1]?.GetValue<string>(); // Prometheus returns "1" or "0" as a string
                    targets.Add(new TargetStatus(name, value == "1"));
                }
            }

            cache.Set(CacheKey, new StatsSnapshot(DateTimeOffset.UtcNow, targets));
            logger.LogInformation("Refreshed stats cache with {Count} target(s)", targets.Count);
        }
        catch (Exception ex) when (!cancelToken.IsCancellationRequested)
        {
            // Keep the previous cached snapshot if Prometheus is briefly unreachable
            logger.LogWarning("Failed to refresh stats from Prometheus: {Error}", ex.Message);
        }
    }
}