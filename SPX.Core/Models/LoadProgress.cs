namespace SPX.Core.Models;

public class LoadProgress
{
    public string CurrentPhase { get; init; } = string.Empty;
    public int PercentComplete { get; init; }
    public long ItemsProcessed { get; init; }
    public long? TotalItems { get; init; }
}
