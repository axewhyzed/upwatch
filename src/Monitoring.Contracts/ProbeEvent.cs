namespace Monitoring.Contracts;

public static class ProbeEventTypes
{
    public const string ServiceDown = "monitoring.service.down";
    public const string ServiceRecovered = "monitoring.service.recovered";
}

// Published only when a target flips UP <-> DOWN
public sealed record ProbeEvent(string Type, string Target, DateTimeOffset OccurredAt, string? Detail);