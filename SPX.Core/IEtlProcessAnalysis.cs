using SPX.Core.Models;

namespace SPX.Core;

/// <summary>
/// Provides detailed analysis of a specific process from an ETL trace file.
/// </summary>
public interface IEtlProcessAnalysis : IDisposable
{
    /// <summary>
    /// Gets the path to the loaded ETL file.
    /// </summary>
    string FilePath { get; }

    /// <summary>
    /// Gets the process ID being analyzed.
    /// </summary>
    int ProcessId { get; }

    /// <summary>
    /// Gets the name of the process being analyzed.
    /// </summary>
    string ProcessName { get; }

    /// <summary>
    /// Gets the total number of CPU samples for this process.
    /// </summary>
    long TotalSamples { get; }

    /// <summary>
    /// Gets the duration of the trace in milliseconds.
    /// </summary>
    double TraceDuration { get; }

    /// <summary>
    /// Gets the start time of the trace.
    /// </summary>
    DateTime TraceStartTime { get; }

    /// <summary>
    /// Gets all modules loaded in the process, ordered by sample count descending.
    /// </summary>
    IReadOnlyList<Module> Modules { get; }

    /// <summary>
    /// Gets all functions executed in the process, ordered by sample count descending.
    /// </summary>
    IReadOnlyList<Function> Functions { get; }

    /// <summary>
    /// Gets all unique call stacks captured during profiling, ordered by sample count descending.
    /// </summary>
    IReadOnlyList<CallStack> CallStacks { get; }

    /// <summary>
    /// Gets information about all threads in the process.
    /// </summary>
    IReadOnlyList<ThreadInfo> Threads { get; }

    /// <summary>
    /// Gets timeline events showing thread activity over time.
    /// </summary>
    IReadOnlyList<TimelineEvent> TimelineEvents { get; }

    /// <summary>
    /// Gets detailed analysis for a specific function, including instructions and control flow.
    /// </summary>
    /// <param name="function">The function to get details for.</param>
    /// <returns>Detailed function analysis, or null if details are not available.</returns>
    FunctionDetails? GetFunctionDetails(Function function);

    /// <summary>
    /// Gets the call tree for the entire process, showing hierarchical call relationships.
    /// </summary>
    /// <returns>Root nodes of the call tree.</returns>
    IReadOnlyList<CallTreeNode> GetCallTree();

    /// <summary>
    /// Gets functions filtered by a specific module.
    /// </summary>
    /// <param name="moduleName">The module name to filter by.</param>
    /// <returns>Functions in the specified module.</returns>
    IEnumerable<Function> GetFunctionsByModule(string moduleName);

    /// <summary>
    /// Gets call stacks filtered by a specific thread.
    /// </summary>
    /// <param name="threadId">The thread ID to filter by.</param>
    /// <returns>Call stacks for the specified thread.</returns>
    IEnumerable<CallStack> GetCallStacksByThread(int threadId);

    /// <summary>
    /// Gets timeline events filtered by a specific thread.
    /// </summary>
    /// <param name="threadId">The thread ID to filter by.</param>
    /// <returns>Timeline events for the specified thread.</returns>
    IEnumerable<TimelineEvent> GetTimelineEventsByThread(int threadId);
}
