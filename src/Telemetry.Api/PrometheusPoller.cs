using System.Globalization;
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

            var upByTarget = await QueryByTargetAsync(client, PromQlQueries.TargetUp, cancelToken);
            var avgMsByTarget = await QueryByTargetAsync(client, PromQlQueries.TargetAvgMs, cancelToken);
            var p95MsByTarget = await QueryByTargetAsync(client, PromQlQueries.TargetP95Ms, cancelToken);

            var targets = upByTarget
                .Select(entry => new TargetStatus(
                    entry.Key,
                    entry.Value == 1,
                    avgMsByTarget.TryGetValue(entry.Key, out var avg) ? Math.Round(avg, 1) : null,
                    p95MsByTarget.TryGetValue(entry.Key, out var p95) ? Math.Round(p95, 1) : null))
                .ToList();

            var host = new HostStats(
                await QuerySingleAsync(client, PromQlQueries.HostCpuPercent, cancelToken),
                await QuerySingleAsync(client, PromQlQueries.HostMemoryPercent, cancelToken),
                await QuerySingleAsync(client, PromQlQueries.HostDiskPercent, cancelToken));

            cache.Set(CacheKey, new StatsSnapshot(DateTimeOffset.UtcNow, host, targets));
            logger.LogInformation("Refreshed stats cache with {Count} target(s)", targets.Count);
        }
        catch (Exception ex) when (!cancelToken.IsCancellationRequested)
        {
            // Keep the previous cached snapshot if Prometheus is briefly unreachable
            logger.LogWarning("Failed to refresh stats from Prometheus: {Error}", ex.Message);
        }
    }

    private static async Task<Dictionary<string, double>> QueryByTargetAsync(HttpClient client, string promQl, CancellationToken cancelToken)
    {
        var url = $"/api/v1/query?query={Uri.EscapeDataString(promQl)}";
        var json = await client.GetStringAsync(url, cancelToken);
        var results = JsonNode.Parse(json)?["data"]?["result"]?.AsArray();

        var map = new Dictionary<string, double>();
        if (results is null) return map;

        foreach (var item in results)
        {
            var name = item?["metric"]?["target"]?.GetValue<string>();
            var raw = item?["value"]?[1]?.GetValue<string>();

            // Ignore NaN/Inf so JSON serialization never throws on cold start
            if (name is not null && double.TryParse(raw, CultureInfo.InvariantCulture, out var val) && double.IsFinite(val))
                map[name] = val;
        }

        return map;
    }

    private static async Task<double?> QuerySingleAsync(HttpClient client, string promQl, CancellationToken cancelToken)
    {
        var url = $"/api/v1/query?query={Uri.EscapeDataString(promQl)}";
        var json = await client.GetStringAsync(url, cancelToken);
        var results = JsonNode.Parse(json)?["data"]?["result"]?.AsArray();
        var raw = results is { Count: > 0 } ? results[0]?["value"]?[1]?.GetValue<string>() : null;

        if (double.TryParse(raw, CultureInfo.InvariantCulture, out var val) && double.IsFinite(val))
            return Math.Round(val, 1);

        return null;
    }
}