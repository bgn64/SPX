namespace SPX.Core.Models;

/// <summary>
/// Represents information about a thread in the profiled process.
/// </summary>
public class ThreadInfo
{
    /// <summary>
    /// Gets or sets the thread ID.
    /// </summary>
    public int ThreadId { get; set; }

    /// <summary>
    /// Gets or sets the thread name if available.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the total number of CPU samples for this thread.
    /// </summary>
    public long SampleCount { get; set; }

    /// <summary>
    /// Gets or sets the percentage of CPU utilization for this thread.
    /// </summary>
    public double CpuPercentage { get; set; }

    /// <summary>
    /// Gets or sets the total time this thread was active (milliseconds).
    /// </summary>
    public double ActiveTime { get; set; }

    /// <summary>
    /// Gets or sets the start time of the thread relative to trace start (milliseconds).
    /// </summary>
    public double StartTime { get; set; }

    /// <summary>
    /// Gets or sets the end time of the thread relative to trace start (milliseconds).
    /// </summary>
    public double EndTime { get; set; }
}
