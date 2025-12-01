# Using Mock Data for Development

The SPX.Core project now provides an interface-based design that allows easy mocking for UI development.

## Interface-Based Design

The core analysis functionality is exposed through `IEtlProcessAnalysis`, with two implementations:

- **`EtlProcessAnalysis`** - Real implementation (to be completed with actual ETL parsing)
- **`MockEtlProcessAnalysis`** - Mock implementation with sample data for UI development

## Using Mock Data

### Option 1: Direct Mock Usage (Quick Testing)

```csharp
// In your ViewModel or test code
IEtlProcessAnalysis analysis = new MockEtlProcessAnalysis("sample.etl", 1234);

// Access all the mock data
var modules = analysis.Modules;
var functions = analysis.Functions;
var threads = analysis.Threads;
var callTree = analysis.GetCallTree();
```

### Option 2: Factory Pattern (Recommended)

Update your `IEtlFileFactory` to return mock implementations during development:

```csharp
public class MockEtlFileFactory : IEtlFileFactory
{
    public IEtlFile Create(string filePath)
    {
        return new MockEtlFile(filePath);
    }
}

public class MockEtlFile : IEtlFile
{
    public string FilePath { get; }
    
    public MockEtlFile(string filePath)
    {
        FilePath = filePath;
    }
    
    public Task<EtlProcesses> LoadProcessesAsync(...)
    {
        // Return mock processes
        var processes = new EtlProcesses(FilePath);
        // ... populate with mock data
        return Task.FromResult(processes);
    }
    
    public Task<IEtlProcessAnalysis> LoadProcessAnalysisAsync(int pid, ...)
    {
        IEtlProcessAnalysis analysis = new MockEtlProcessAnalysis(FilePath, pid);
        return Task.FromResult(analysis);
    }
}
```

### Option 3: Configuration-Based Switching

Use dependency injection to switch between mock and real implementations:

```csharp
// In your DI setup
#if DEBUG
services.AddSingleton<IEtlFileFactory, MockEtlFileFactory>();
#else
services.AddSingleton<IEtlFileFactory, EtlFileFactory>();
#endif
```

## Mock Data Available

The `MockEtlProcessAnalysis` provides realistic sample data including:

- **5 modules** (SampleApp.exe, ntdll.dll, kernel32.dll, user32.dll, gdi32.dll)
- **7 functions** with varying sample counts and timings
- **3 call stacks** showing different execution paths
- **3 threads** (main thread + 2 worker threads)
- **80+ timeline events** showing thread activity
- **Call tree hierarchy** with parent-child relationships
- **Function details** with assembly instructions and basic blocks

All data is generated with consistent relationships and realistic percentages.

## Benefits

1. **Independent UI Development** - Build and test views without waiting for ETL parsing implementation
2. **Consistent Test Data** - Mock uses fixed random seed for reproducible results
3. **Easy Testing** - Unit test ViewModels with predictable mock data
4. **Flexible Switching** - Toggle between mock and real implementations via configuration

## Next Steps

Once ETL parsing is implemented in `EtlProcessAnalysis`, simply update your factory or DI configuration to use the real implementation. All ViewModels and UI code will work unchanged since they depend on the `IEtlProcessAnalysis` interface.
