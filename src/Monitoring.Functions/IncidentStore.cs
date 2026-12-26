using System.Collections.Concurrent;
using Monitoring.Contracts;

namespace Monitoring.Functions;

// Swappable store: InMemoryIncidentStore locally, CosmosIncidentStore in Azure
public interface IIncidentStore
{
    Task AddAsync(ProbeEvent probeEvent, CancellationToken cancelToken);
    Task<IReadOnlyList<ProbeEvent>> GetRecentAsync(int limit, CancellationToken cancelToken);
}

public sealed class InMemoryIncidentStore : IIncidentStore
{
    private readonly ConcurrentQueue<ProbeEvent> _events = [];

    public Task AddAsync(ProbeEvent probeEvent, CancellationToken cancelToken)
    {
        _events.Enqueue(probeEvent);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<ProbeEvent>> GetRecentAsync(int limit, CancellationToken cancelToken)
    {
        var recent = _events.Reverse().Take(limit).ToList();
        return Task.FromResult<IReadOnlyList<ProbeEvent>>(recent);
    }
}