namespace Telemetry.Api;

// Cached snapshot served by GET /api/stats
public sealed record StatsSnapshot(DateTimeOffset UpdatedAt, List<TargetStatus> Targets);

// Current status for a single monitored target
public sealed record TargetStatus(string Name, bool IsUp);