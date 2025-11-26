namespace SPX.Core.Models;

public class EtlProcess
{
    public int Pid { get; init; }
    public string Name { get; init; } = string.Empty;
    public long SampleCount { get; init; }
    public double PercentOfTotal { get; init; }
}
