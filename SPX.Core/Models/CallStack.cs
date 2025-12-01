namespace SPX.Core.Models;

/// <summary>
/// Represents a complete call stack captured during profiling.
/// </summary>
public class CallStack
{
    /// <summary>
    /// Gets or sets the unique identifier for this call stack.
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Gets or sets the number of samples with this exact call stack.
    /// </summary>
    public long SampleCount { get; set; }

    /// <summary>
    /// Gets or sets the percentage of total samples this call stack represents.
    /// </summary>
    public double Percentage { get; set; }

    /// <summary>
    /// Gets or sets the frames in this call stack, ordered from top to bottom.
    /// </summary>
    public List<CallStackFrame> Frames { get; set; } = new();

    /// <summary>
    /// Gets or sets the thread ID(s) where this call stack was observed.
    /// </summary>
    public List<int> ThreadIds { get; set; } = new();
}
