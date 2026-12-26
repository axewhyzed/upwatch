using System.Net.Http.Json;
using Monitoring.Contracts;

namespace Probe.Worker;

public sealed class EventGridPublisher(ILogger<EventGridPublisher> logger, IHttpClientFactory httpClientFactory, string endpoint, string sasKey) : IEventPublisher
{
    public async Task PublishAsync(ProbeEvent probeEvent, CancellationToken cancelToken)
    {
        var cloudEvent = new
        {
            specversion = "1.0",
            id = Guid.NewGuid().ToString(),
            source = "upwatch/probe-worker",
            type = probeEvent.Type,
            subject = $"services/{probeEvent.Target}",
            time = probeEvent.OccurredAt,
            data = probeEvent
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Add("aeg-sas-key", sasKey);
        request.Content = JsonContent.Create(cloudEvent, mediaType: new("application/cloudevents+json"));

        try
        {
            var client = httpClientFactory.CreateClient("eventgrid");
            using var response = await client.SendAsync(request, cancelToken);
            response.EnsureSuccessStatusCode();
            logger.LogInformation("[EVENT GRID] Published {Type} for {Target}", probeEvent.Type, probeEvent.Target);
        }
        catch (Exception ex) when (!cancelToken.IsCancellationRequested)
        {
            // Best-effort publish so an Azure outage never blocks the VPS probe loop
            logger.LogWarning("Failed to publish event to Event Grid: {Error}", ex.Message);
        }
    }
}