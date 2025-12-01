namespace SPX.Core.Models;

/// <summary>
/// Represents a call relationship between two functions.
/// </summary>
public class FunctionCall
{
    /// <summary>
    /// Gets or sets the calling function name.
    /// </summary>
    public string CallerFunction { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the calling function's module.
    /// </summary>
    public string CallerModule { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the called function name.
    /// </summary>
    public string CalleeFunction { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the called function's module.
    /// </summary>
    public string CalleeModule { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the number of times this call was observed.
    /// </summary>
    public long CallCount { get; set; }

    /// <summary>
    /// Gets or sets the number of samples with this call in the stack.
    /// </summary>
    public long SampleCount { get; set; }

    /// <summary>
    /// Gets or sets the percentage of samples with this call.
    /// </summary>
    public double Percentage { get; set; }

    /// <summary>
    /// Gets or sets the inclusive time for this call relationship (milliseconds).
    /// </summary>
    public double InclusiveTime { get; set; }
}
