using SPX.Core;
using SPX.Core.Models;

namespace SPX.UI.Services;

/// <summary>
/// Mock factory implementation for creating mock ETL file instances during development.
/// </summary>
public class MockEtlFileFactory : IEtlFileFactory
{
    /// <summary>
    /// Creates a mock IEtlFile instance for the specified ETL file path.
    /// </summary>
    /// <param name="filePath">Path to the ETL file.</param>
    /// <returns>A new mock IEtlFile instance with sample data.</returns>
    public IEtlFile Create(string filePath)
    {
        return new MockEtlFile(filePath);
    }
}

/// <summary>
/// Mock implementation of IEtlFile that provides sample data for UI development.
/// </summary>
internal class MockEtlFile : IEtlFile
{
    public string FilePath { get; }

    public MockEtlFile(string filePath)
    {
        FilePath = filePath;
    }

    public async Task<EtlProcesses> LoadProcessesAsync(
        IProgress<LoadProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        // Simulate loading progress
        progress?.Report(new LoadProgress
        {
            CurrentPhase = "Loading processes",
            PercentComplete = 50
        });

        // Simulate async work
        await Task.Delay(200, cancellationToken);

        // Create mock processes using reflection to access internal constructor
        var processesType = typeof(EtlProcesses);
        var constructor = processesType.GetConstructor(
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
            null, new[] { typeof(string) }, null);
        
        var processes = (EtlProcesses)constructor!.Invoke(new object[] { FilePath });

        // Use reflection to set internal _processes field
        var processesField = processesType.GetField("_processes",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var mockProcesses = new List<EtlProcess>
        {
            new EtlProcess
            {
                Pid = 1234,
                Name = "SampleApp.exe",
                SampleCount = 125000,
                PercentOfTotal = 72.5
            },
            new EtlProcess
            {
                Pid = 5678,
                Name = "explorer.exe",
                SampleCount = 45000,
                PercentOfTotal = 26.1
            },
            new EtlProcess
            {
                Pid = 9012,
                Name = "notepad.exe",
                SampleCount = 2500,
                PercentOfTotal = 1.4
            }
        };

        processesField!.SetValue(processes, mockProcesses);

        progress?.Report(new LoadProgress
        {
            CurrentPhase = "Complete",
            PercentComplete = 100
        });

        return processes;
    }

    public Task<IEtlProcessAnalysis> LoadProcessAnalysisAsync(
        int pid,
        IProgress<LoadProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        // Simulate loading progress
        progress?.Report(new LoadProgress
        {
            CurrentPhase = "Loading analysis data",
            PercentComplete = 25
        });

        progress?.Report(new LoadProgress
        {
            CurrentPhase = "Parsing modules and functions",
            PercentComplete = 60
        });

        progress?.Report(new LoadProgress
        {
            CurrentPhase = "Building call tree",
            PercentComplete = 90
        });

        // Return mock analysis
        IEtlProcessAnalysis analysis = new MockEtlProcessAnalysis(FilePath, pid);

        progress?.Report(new LoadProgress
        {
            CurrentPhase = "Complete",
            PercentComplete = 100
        });

        return Task.FromResult(analysis);
    }
}
