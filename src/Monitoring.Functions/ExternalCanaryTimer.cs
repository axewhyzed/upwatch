using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Monitoring.Contracts;

namespace Monitoring.Functions;

public sealed class ExternalCanaryTimer(ILogger<ExternalCanaryTimer> logger, IHttpClientFactory httpClientFactory, IConfiguration config, IIncidentStore store)
{
    // Runs every 5 minutes (6-field NCRONTAB) — also keeps the Function App host warm
    [Function("ExternalCanaryTimer")]
    public async Task Run([TimerTrigger("0 */5 * * * *")] TimerInfo timerInfo, CancellationToken cancelToken)
    {
        var url = config["Canary:Url"];
        if (string.IsNullOrWhiteSpace(url))
        {
            logger.LogWarning("Canary:Url is not configured; skipping external check");
            return;
        }

        try
        {
            var client = httpClientFactory.CreateClient("canary");
            using var response = await client.GetAsync(url, cancelToken);

            if (response.IsSuccessStatusCode)
            {
                logger.LogInformation("[CANARY UP] {Url} -> {StatusCode}", url, (int)response.StatusCode);
                return;
            }

            logger.LogWarning("[CANARY DOWN] {Url} -> {StatusCode}", url, (int)response.StatusCode);
            await store.AddAsync(new ProbeEvent(ProbeEventTypes.ServiceDown, "canary", DateTimeOffset.UtcNow, $"HTTP {(int)response.StatusCode}"), cancelToken);
        }
        catch (Exception ex) when (!cancelToken.IsCancellationRequested)
        {
            logger.LogWarning("[CANARY DOWN] {Url} failed: {Error}", url, ex.Message);
            await store.AddAsync(new ProbeEvent(ProbeEventTypes.ServiceDown, "canary", DateTimeOffset.UtcNow, ex.Message), cancelToken);
        }
    }
}