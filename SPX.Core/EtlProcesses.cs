using Microsoft.Windows.EventTracing;
using Microsoft.Windows.EventTracing.Metadata;
using Microsoft.Windows.EventTracing.Processes;
using SPX.Core.Models;

namespace SPX.Core;

/// <summary>
/// Provides access to the list of processes found in an ETL trace file.
/// </summary>
public class EtlProcesses : IDisposable
{
    private DateTime _captureStart;
    private DateTime _captureEnd;
    private long _totalSamples;
    private List<EtlProcess> _processes = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="EtlProcesses"/> class.
    /// This constructor is internal and should only be called by <see cref="EtlFile"/>.
    /// </summary>
    /// <param name="filePath">Path to the ETL trace file.</param>
    internal EtlProcesses(string filePath)
    {
        FilePath = filePath;
    }

    /// <summary>
    /// Loads process summary information from the ETL file.
    /// This method is internal and should only be called by <see cref="EtlFile"/>.
    /// </summary>
    /// <param name="progress">Optional progress reporting.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    internal async Task LoadInternalAsync(
        IProgress<LoadProgress>? progress = null, 
        CancellationToken cancellationToken = default)
    {
        progress?.Report(new LoadProgress 
        { 
            CurrentPhase = "Opening ETL file", 
            PercentComplete = 10 
        });

        await Task.Run(() =>
        {
            using (ITraceProcessor trace = TraceProcessor.Create(FilePath))
            {
                cancellationToken.ThrowIfCancellationRequested();

                progress?.Report(new LoadProgress 
                { 
                    CurrentPhase = "Loading process data", 
                    PercentComplete = 30 
                });

                IPendingResult<IProcessDataSource> pendingProcessData = trace.UseProcesses();

                progress?.Report(new LoadProgress 
                { 
                    CurrentPhase = "Processing trace", 
                    PercentComplete = 50 
                });

                trace.Process();

                cancellationToken.ThrowIfCancellationRequested();

                progress?.Report(new LoadProgress 
                { 
                    CurrentPhase = "Aggregating process samples", 
                    PercentComplete = 70 
                });

                IProcessDataSource processData = pendingProcessData.Result;

                // Get trace time range from metadata
                ITraceMetadata metadata = trace.UseMetadata();
                _captureStart = metadata.StartTime.DateTime;
                _captureEnd = metadata.StopTime.DateTime;

                // TODO: Get actual CPU sample counts from the trace
                // For now, using process count as a placeholder for total samples
                _totalSamples = processData.Processes.Count;

                var processList = new List<EtlProcess>();

                foreach (IProcess process in processData.Processes)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    processList.Add(new EtlProcess
                    {
                        Pid = (int)process.Id,
                        Name = process.ImageName ?? $"Process {process.Id}",
                        SampleCount = 0, // TODO: Get actual sample count per process
                        PercentOfTotal = 0.0 // TODO: Calculate actual percentage
                    });
                }

                _processes = processList;

                progress?.Report(new LoadProgress 
                { 
                    CurrentPhase = "Complete", 
                    PercentComplete = 100 
                });
            }
        }, cancellationToken);
    }

    /// <summary>
    /// Gets the path to the loaded ETL file.
    /// </summary>
    public string FilePath { get; }

    /// <summary>
    /// Gets the start time of the trace capture.
    /// </summary>
    public DateTime CaptureStart => _captureStart;

    /// <summary>
    /// Gets the end time of the trace capture.
    /// </summary>
    public DateTime CaptureEnd => _captureEnd;

    /// <summary>
    /// Gets the duration of the trace capture.
    /// </summary>
    public TimeSpan Duration => CaptureEnd - CaptureStart;

    /// <summary>
    /// Gets the total number of CPU samples in the trace.
    /// </summary>
    public long TotalSamples => _totalSamples;

    /// <summary>
    /// Gets the list of processes found in the trace.
    /// </summary>
    public IReadOnlyList<EtlProcess> Processes => _processes;

    public void Dispose()
    {
        // TODO: Cleanup any native resources when ETL parsing is implemented
        _processes.Clear();
    }
}
