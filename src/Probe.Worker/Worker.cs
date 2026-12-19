using System.Diagnostics;
using Microsoft.Extensions.Options;

namespace Probe.Worker;

public sealed class Worker(ILogger<Worker> logger, IHttpClientFactory httpClientFactory, IOptions<ProbeOptions> options) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken cancelToken)
    {
        var config = options.Value;
        var interval = TimeSpan.FromSeconds(config.IntervalSeconds);
        var timeout = TimeSpan.FromSeconds(config.TimeoutSeconds);

        using var timer = new PeriodicTimer(interval);

        // Run immediately on startup, then every IntervalSeconds
        do
        {
            await CheckAllTargetsAsync(config.Targets, timeout, cancelToken);
        }
        while (await timer.WaitForNextTickAsync(cancelToken));
    }

    private async Task CheckAllTargetsAsync(List<ProbeTarget> targets, TimeSpan timeout, CancellationToken cancelToken)
    {
        var client = httpClientFactory.CreateClient("probe");

        foreach (var target in targets)
        {
            var sw = Stopwatch.StartNew();
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancelToken);
            timeoutCts.CancelAfter(timeout);

            try
            {
                using var response = await client.GetAsync(target.Url, timeoutCts.Token);
                sw.Stop();

                var status = response.IsSuccessStatusCode ? "UP" : "DOWN";
                logger.LogInformation(
                    "[{Status}] {Name} ({Url}) -> {StatusCode} in {ElapsedMs}ms",
                    status, target.Name, target.Url, (int)response.StatusCode, sw.ElapsedMilliseconds);
            }
            catch (Exception ex) when (!cancelToken.IsCancellationRequested)
            {
                sw.Stop();
                logger.LogWarning(
                    "[DOWN] {Name} ({Url}) failed in {ElapsedMs}ms: {Error}",
                    target.Name, target.Url, sw.ElapsedMilliseconds, ex.Message);
            }
        }
    }
}