namespace Telemetry.Api;

// Cached snapshot served by GET /api/stats
public sealed record StatsSnapshot(DateTimeOffset UpdatedAt, List<TargetStatus> Targets);

// Current status and 5-minute latency stats for a single target
public sealed record TargetStatus(string Name, bool IsUp, double? AvgMs, double? P95Ms);