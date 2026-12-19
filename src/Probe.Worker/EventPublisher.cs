using Monitoring.Contracts;

namespace Probe.Worker;

// Swappable transport: InMemoryEventPublisher locally, EventGridPublisher in production
public interface IEventPublisher
{
    Task PublishAsync(ProbeEvent probeEvent, CancellationToken cancelToken);
}

public sealed class InMemoryEventPublisher(ILogger<InMemoryEventPublisher> logger) : IEventPublisher
{
    public Task PublishAsync(ProbeEvent probeEvent, CancellationToken cancelToken)
    {
        logger.LogInformation("[EVENT] {Type} target={Target} detail={Detail}", probeEvent.Type, probeEvent.Target, probeEvent.Detail);
        return Task.CompletedTask;
    }
}