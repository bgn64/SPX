namespace SPX.Core.Models;

/// <summary>
/// Represents a single frame in a call stack.
/// </summary>
public class CallStackFrame
{
    /// <summary>
    /// Gets or sets the depth of this frame in the call stack (0 = top).
    /// </summary>
    public int Depth { get; set; }

    /// <summary>
    /// Gets or sets the function name at this frame.
    /// </summary>
    public string FunctionName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the module name at this frame.
    /// </summary>
    public string ModuleName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the instruction pointer address.
    /// </summary>
    public ulong InstructionPointer { get; set; }

    /// <summary>
    /// Gets or sets the source file path if available.
    /// </summary>
    public string? SourceFile { get; set; }

    /// <summary>
    /// Gets or sets the line number in the source file if available.
    /// </summary>
    public int? LineNumber { get; set; }
}
