namespace SPX.Core.Models;

/// <summary>
/// Represents a basic block in a function's control flow graph.
/// A basic block is a sequence of instructions with a single entry point and single exit point.
/// </summary>
public class BasicBlock
{
    /// <summary>
    /// Gets or sets the unique identifier for this basic block.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the starting address of this basic block.
    /// </summary>
    public ulong StartAddress { get; set; }

    /// <summary>
    /// Gets or sets the ending address of this basic block.
    /// </summary>
    public ulong EndAddress { get; set; }

    /// <summary>
    /// Gets or sets the instructions in this basic block.
    /// </summary>
    public List<Instruction> Instructions { get; set; } = new();

    /// <summary>
    /// Gets or sets the total number of samples in this basic block.
    /// </summary>
    public long SampleCount { get; set; }

    /// <summary>
    /// Gets or sets the percentage of function samples in this basic block.
    /// </summary>
    public double Percentage { get; set; }

    /// <summary>
    /// Gets or sets the total time spent in this basic block (milliseconds).
    /// </summary>
    public double Time { get; set; }

    /// <summary>
    /// Gets or sets the IDs of successor basic blocks (blocks that can execute after this one).
    /// </summary>
    public List<string> Successors { get; set; } = new();

    /// <summary>
    /// Gets or sets the IDs of predecessor basic blocks (blocks that can execute before this one).
    /// </summary>
    public List<string> Predecessors { get; set; } = new();

    /// <summary>
    /// Gets or sets whether this block is part of the hot path.
    /// </summary>
    public bool IsHotPath { get; set; }
}
