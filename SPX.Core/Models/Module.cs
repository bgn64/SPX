namespace SPX.Core.Models;

/// <summary>
/// Represents a module (DLL/EXE) loaded in the profiled process.
/// </summary>
public class Module
{
    /// <summary>
    /// Gets or sets the name of the module (e.g., "dwmcore.dll", "ntdll.dll").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the full path to the module file.
    /// </summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the total number of CPU samples attributed to this module.
    /// </summary>
    public long SampleCount { get; set; }

    /// <summary>
    /// Gets or sets the percentage of total samples this module represents.
    /// </summary>
    public double Percentage { get; set; }

    /// <summary>
    /// Gets or sets the total inclusive time spent in this module (milliseconds).
    /// </summary>
    public double InclusiveTime { get; set; }

    /// <summary>
    /// Gets or sets the total exclusive time spent in this module (milliseconds).
    /// </summary>
    public double ExclusiveTime { get; set; }

    /// <summary>
    /// Gets or sets the base address where the module is loaded in memory.
    /// </summary>
    public ulong BaseAddress { get; set; }

    /// <summary>
    /// Gets or sets the size of the module in bytes.
    /// </summary>
    public long Size { get; set; }
}
