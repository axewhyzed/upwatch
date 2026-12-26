using Azure.Messaging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Monitoring.Contracts;

namespace Monitoring.Functions;

public sealed class IncidentWriter(ILogger<IncidentWriter> logger, IIncidentStore store)
{
    [Function("IncidentWriter")]
    public async Task Run([EventGridTrigger] CloudEvent cloudEvent, CancellationToken cancelToken)
    {
        var probeEvent = cloudEvent.Data?.ToObjectFromJson<ProbeEvent>();
        if (probeEvent is null)
        {
            logger.LogWarning("Skipping Event Grid event {Id}: empty or invalid ProbeEvent payload", cloudEvent.Id);
            return;
        }

        await store.AddAsync(probeEvent, cancelToken);
        logger.LogInformation("Recorded {Type} for {Target}", probeEvent.Type, probeEvent.Target);
    }
}