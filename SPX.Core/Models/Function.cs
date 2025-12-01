namespace SPX.Core.Models;

/// <summary>
/// Represents a function within a module in the profiled process.
/// </summary>
public class Function
{
    /// <summary>
    /// Gets or sets the name of the function.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the module this function belongs to.
    /// </summary>
    public string ModuleName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the total number of CPU samples attributed to this function.
    /// </summary>
    public long SampleCount { get; set; }

    /// <summary>
    /// Gets or sets the percentage of total samples this function represents.
    /// </summary>
    public double Percentage { get; set; }

    /// <summary>
    /// Gets or sets the inclusive time spent in this function (milliseconds).
    /// Includes time spent in called functions.
    /// </summary>
    public double InclusiveTime { get; set; }

    /// <summary>
    /// Gets or sets the exclusive time spent in this function (milliseconds).
    /// Excludes time spent in called functions.
    /// </summary>
    public double ExclusiveTime { get; set; }

    /// <summary>
    /// Gets or sets the relative virtual address (RVA) of the function within its module.
    /// </summary>
    public ulong RelativeVirtualAddress { get; set; }

    /// <summary>
    /// Gets or sets the size of the function in bytes.
    /// </summary>
    public long Size { get; set; }

    /// <summary>
    /// Gets or sets the source file path if available.
    /// </summary>
    public string? SourceFile { get; set; }

    /// <summary>
    /// Gets or sets the starting line number in the source file if available.
    /// </summary>
    public int? SourceLineNumber { get; set; }
}
