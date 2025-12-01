namespace SPX.Core.Models;

/// <summary>
/// Represents detailed analysis of a specific function, including its instructions and control flow.
/// </summary>
public class FunctionDetails
{
    /// <summary>
    /// Gets or sets the function this detail belongs to.
    /// </summary>
    public Function Function { get; set; } = new();

    /// <summary>
    /// Gets or sets all instructions in the function.
    /// </summary>
    public List<Instruction> Instructions { get; set; } = new();

    /// <summary>
    /// Gets or sets the basic blocks in the function's control flow graph.
    /// </summary>
    public List<BasicBlock> BasicBlocks { get; set; } = new();

    /// <summary>
    /// Gets or sets functions called by this function.
    /// </summary>
    public List<FunctionCall> Callees { get; set; } = new();

    /// <summary>
    /// Gets or sets functions that call this function.
    /// </summary>
    public List<FunctionCall> Callers { get; set; } = new();

    /// <summary>
    /// Gets or sets the source file content if available.
    /// </summary>
    public string? SourceFileContent { get; set; }

    /// <summary>
    /// Gets or sets line number to sample count mapping for source lines.
    /// </summary>
    public Dictionary<int, long> SourceLineSamples { get; set; } = new();
}
