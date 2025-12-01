using SPX.Core.Models;

namespace SPX.Core;

/// <summary>
/// Represents an ETL trace file and provides methods to load process data.
/// </summary>
public class EtlFile : IEtlFile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EtlFile"/> class.
    /// </summary>
    /// <param name="filePath">Path to the ETL trace file.</param>
    /// <exception cref="ArgumentException">Thrown when file path is null or empty.</exception>
    public EtlFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));

        FilePath = filePath;
    }

    /// <summary>
    /// Gets the path to the ETL trace file.
    /// </summary>
    public string FilePath { get; }

    /// <summary>
    /// Loads the list of processes found in the ETL trace file.
    /// </summary>
    /// <param name="progress">Optional progress reporting.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A fully-loaded <see cref="EtlProcesses"/> instance containing process data.</returns>
    public async Task<EtlProcesses> LoadProcessesAsync(
        IProgress<LoadProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var processes = new EtlProcesses(FilePath);
        await processes.LoadInternalAsync(progress, cancellationToken);
        return processes;
    }

    /// <summary>
    /// Loads detailed analysis data for a specific process from the ETL trace file.
    /// </summary>
    /// <param name="pid">Process ID to analyze.</param>
    /// <param name="progress">Optional progress reporting.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A fully-loaded <see cref="IEtlProcessAnalysis"/> instance containing process analysis data.</returns>
    public async Task<IEtlProcessAnalysis> LoadProcessAnalysisAsync(
        int pid,
        IProgress<LoadProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (pid <= 0)
            throw new ArgumentException("Process ID must be positive.", nameof(pid));

        var analysis = new EtlProcessAnalysis(FilePath, pid);
        await analysis.LoadInternalAsync(progress, cancellationToken);
        return analysis;
    }
}
