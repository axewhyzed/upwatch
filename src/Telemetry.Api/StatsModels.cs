namespace Telemetry.Api;

// Cached snapshot served by GET /api/stats
public sealed record StatsSnapshot(DateTimeOffset UpdatedAt, HostStats Host, List<TargetStatus> Targets);

// Rounded host percentages only (no hostnames, IPs, or kernel details)
public sealed record HostStats(double? CpuPercent, double? MemoryUsedPercent, double? DiskUsedPercent);

// Current status and 5-minute latency stats for a single target
public sealed record TargetStatus(string Name, bool IsUp, double? AvgMs, double? P95Ms);