namespace SPX.Core.Models;

/// <summary>
/// Represents a single assembly instruction within a function.
/// </summary>
public class Instruction
{
    /// <summary>
    /// Gets or sets the address of the instruction.
    /// </summary>
    public ulong Address { get; set; }

    /// <summary>
    /// Gets or sets the offset from the function start.
    /// </summary>
    public long Offset { get; set; }

    /// <summary>
    /// Gets or sets the assembly mnemonic (e.g., "mov", "call", "jle").
    /// </summary>
    public string Mnemonic { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the operands for the instruction (e.g., "eax, [rbx + 0x18]").
    /// </summary>
    public string Operands { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the raw bytes of the instruction.
    /// </summary>
    public byte[]? Bytes { get; set; }

    /// <summary>
    /// Gets or sets the number of samples captured at this instruction.
    /// </summary>
    public long SampleCount { get; set; }

    /// <summary>
    /// Gets or sets the percentage of function samples at this instruction.
    /// </summary>
    public double Percentage { get; set; }

    /// <summary>
    /// Gets or sets the estimated time spent at this instruction (milliseconds).
    /// </summary>
    public double Time { get; set; }

    /// <summary>
    /// Gets or sets the source file line if available.
    /// </summary>
    public int? SourceLine { get; set; }

    /// <summary>
    /// Gets or sets the source code text if available.
    /// </summary>
    public string? SourceCode { get; set; }
}
