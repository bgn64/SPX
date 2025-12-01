namespace SPX.Core.Models;

/// <summary>
/// Represents a node in the call tree hierarchy, used for flame graph and tree visualizations.
/// </summary>
public class CallTreeNode
{
    /// <summary>
    /// Gets or sets the function name for this node.
    /// </summary>
    public string FunctionName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the module name for this node.
    /// </summary>
    public string ModuleName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the number of samples at this node (exclusive).
    /// </summary>
    public long ExclusiveSamples { get; set; }

    /// <summary>
    /// Gets or sets the number of samples at this node and all children (inclusive).
    /// </summary>
    public long InclusiveSamples { get; set; }

    /// <summary>
    /// Gets or sets the percentage of total samples (inclusive).
    /// </summary>
    public double InclusivePercentage { get; set; }

    /// <summary>
    /// Gets or sets the percentage of total samples (exclusive).
    /// </summary>
    public double ExclusivePercentage { get; set; }

    /// <summary>
    /// Gets or sets the inclusive time in milliseconds.
    /// </summary>
    public double InclusiveTime { get; set; }

    /// <summary>
    /// Gets or sets the exclusive time in milliseconds.
    /// </summary>
    public double ExclusiveTime { get; set; }

    /// <summary>
    /// Gets or sets the child nodes (functions called by this function).
    /// </summary>
    public List<CallTreeNode> Children { get; set; } = new();

    /// <summary>
    /// Gets or sets the parent node (function that called this function).
    /// Null for root nodes.
    /// </summary>
    public CallTreeNode? Parent { get; set; }

    /// <summary>
    /// Gets the depth of this node in the tree (0 for root nodes).
    /// </summary>
    public int Depth
    {
        get
        {
            int depth = 0;
            var current = Parent;
            while (current != null)
            {
                depth++;
                current = current.Parent;
            }
            return depth;
        }
    }
}
