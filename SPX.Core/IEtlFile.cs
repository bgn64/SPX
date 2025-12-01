using SPX.Core.Models;

namespace SPX.Core;

/// <summary>
/// Interface for ETL trace file operations.
/// </summary>
public interface IEtlFile
{
    /// <summary>
    /// Gets the path to the ETL trace file.
    /// </summary>
    string FilePath { get; }

    /// <summary>
    /// Loads the list of processes found in the ETL trace file.
    /// </summary>
    /// <param name="progress">Optional progress reporting.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A fully-loaded <see cref="EtlProcesses"/> instance containing process data.</returns>
    Task<EtlProcesses> LoadProcessesAsync(
        IProgress<LoadProgress>? progress = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads detailed analysis data for a specific process from the ETL trace file.
    /// </summary>
    /// <param name="pid">Process ID to analyze.</param>
    /// <param name="progress">Optional progress reporting.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A fully-loaded <see cref="IEtlProcessAnalysis"/> instance containing process analysis data.</returns>
    Task<IEtlProcessAnalysis> LoadProcessAnalysisAsync(
        int pid,
        IProgress<LoadProgress>? progress = null,
        CancellationToken cancellationToken = default);
}
