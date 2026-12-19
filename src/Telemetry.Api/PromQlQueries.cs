namespace Telemetry.Api;

public static class PromQlQueries
{
    // Target probe metrics (1 = UP, 0 = DOWN)
    public const string TargetUp = "probe_target_up";

    // 5m rolling average latency (ms)
    public const string TargetAvgMs = "rate(probe_duration_milliseconds_sum[5m]) / rate(probe_duration_milliseconds_count[5m])";

    // 5m 95th-percentile latency (ms)
    public const string TargetP95Ms = "histogram_quantile(0.95, sum by (target, le) (rate(probe_duration_milliseconds_bucket[5m])))";

    // 5m average CPU busy % across all cores
    public const string HostCpuPercent = "100 - (avg(rate(node_cpu_seconds_total{mode=\"idle\"}[5m])) * 100)";

    // Current RAM used %
    public const string HostMemoryPercent = "(1 - (node_memory_MemAvailable_bytes / node_memory_MemTotal_bytes)) * 100";

    // Root disk used %
    public const string HostDiskPercent = "(1 - (node_filesystem_avail_bytes{mountpoint=\"/\"} / node_filesystem_size_bytes{mountpoint=\"/\"})) * 100";
}