namespace Probe.Worker;

public sealed class ProbeOptions
{
    public const string SectionName = "Probes";

    public int IntervalSeconds { get; set; } = 15;
    public int TimeoutSeconds { get; set; } = 5;
    public List<ProbeTarget> Targets { get; set; } = [];
}

public sealed class ProbeTarget
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}