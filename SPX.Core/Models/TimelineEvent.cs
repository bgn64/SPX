namespace SPX.Core.Models;

/// <summary>
/// Represents a timeline event showing thread activity over time.
/// </summary>
public class TimelineEvent
{
    /// <summary>
    /// Gets or sets the thread ID for this event.
    /// </summary>
    public int ThreadId { get; set; }

    /// <summary>
    /// Gets or sets the start time of the event relative to trace start (milliseconds).
    /// </summary>
    public double StartTime { get; set; }

    /// <summary>
    /// Gets or sets the duration of the event (milliseconds).
    /// </summary>
    public double Duration { get; set; }

    /// <summary>
    /// Gets or sets the type of event (e.g., "Running", "Waiting", "Ready").
    /// </summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CPU core this event executed on, if applicable.
    /// </summary>
    public int? CpuCore { get; set; }
}
