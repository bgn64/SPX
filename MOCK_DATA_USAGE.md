# Using Mock Data for Development

The SPX.Core project now provides an interface-based design that allows easy mocking for UI development.

## Current Configuration ✅

**The application is now configured to use mock data by default in DEBUG mode!**

The dependency injection in `App.xaml.cs` is set up as follows:

```csharp
#if DEBUG
    services.AddSingleton<IEtlFileFactory, MockEtlFileFactory>();
#else
    services.AddSingleton<IEtlFileFactory, EtlFileFactory>();
#endif
```

This means:
- **DEBUG builds** (development) automatically use `MockEtlFileFactory` with sample data
- **RELEASE builds** (production) use `EtlFileFactory` with real ETL parsing

## Interface-Based Design

The core analysis functionality is exposed through `IEtlProcessAnalysis`, with two implementations:

- **`EtlProcessAnalysis`** - Real implementation (to be completed with actual ETL parsing)
- **`MockEtlProcessAnalysis`** - Mock implementation with sample data for UI development

## Mock Data Provided

### MockEtlFileFactory
Located in `SPX.UI/Services/MockEtlFileFactory.cs`, provides:

**Process List:**
- SampleApp.exe (PID 1234) - 125,000 samples (72.5%)
- explorer.exe (PID 5678) - 45,000 samples (26.1%)  
- notepad.exe (PID 9012) - 2,500 samples (1.4%)

**Process Analysis (MockEtlProcessAnalysis):**
- 5 modules (SampleApp.exe, ntdll.dll, kernel32.dll, user32.dll, gdi32.dll)
- 7+ functions with varying sample counts and timings
- 3 call stacks showing different execution paths
- 3 threads (main thread + 2 worker threads)
- 80+ timeline events showing thread activity
- Call tree hierarchy with parent-child relationships
- Function details with assembly instructions and basic blocks

## Using Mock Data

### Option 1: Default Usage (Current Setup) ✅

Simply run the application in DEBUG mode - it automatically uses mock data!

```bash
dotnet run --project SPX
```

### Option 2: Direct Mock Usage (Quick Testing)

```csharp
// In your ViewModel or test code
IEtlProcessAnalysis analysis = new MockEtlProcessAnalysis("sample.etl", 1234);

// Access all the mock data
var modules = analysis.Modules;
var functions = analysis.Functions;
var threads = analysis.Threads;
var callTree = analysis.GetCallTree();
```

### Option 3: Factory Pattern (Already Implemented)

The `MockEtlFileFactory` is already implemented in `SPX.UI/Services/MockEtlFileFactory.cs`:

```csharp
public class MockEtlFileFactory : IEtlFileFactory
{
    public IEtlFile Create(string filePath)
    {
        return new MockEtlFile(filePath);
    }
}

// Internal implementation that returns mock data
internal class MockEtlFile : IEtlFile
{
    public Task<EtlProcesses> LoadProcessesAsync(...)
    {
        // Returns 3 mock processes
    }
    
    public Task<IEtlProcessAnalysis> LoadProcessAnalysisAsync(int pid, ...)
    {
        // Returns MockEtlProcessAnalysis with full mock data
        IEtlProcessAnalysis analysis = new MockEtlProcessAnalysis(FilePath, pid);
        return Task.FromResult(analysis);
    }
}
```

## Switching Between Mock and Real Data

To switch to real ETL parsing:

1. **For development testing:** Change the build configuration to RELEASE
   ```bash
   dotnet run --project SPX --configuration Release
   ```

2. **Permanently:** Remove the `#if DEBUG` directive in `App.xaml.cs`:
   ```csharp
   // Always use real ETL parsing
   services.AddSingleton<IEtlFileFactory, EtlFileFactory>();
   ```

3. **Environment-based:** Add an app setting to control which factory to use

## Benefits

1. **Independent UI Development** - Build and test views without waiting for ETL parsing implementation
2. **Consistent Test Data** - Mock uses fixed random seed for reproducible results
3. **Easy Testing** - Unit test ViewModels with predictable mock data
4. **Flexible Switching** - Toggle between mock and real implementations via configuration

## Next Steps

Once ETL parsing is implemented in `EtlProcessAnalysis`, simply update your factory or DI configuration to use the real implementation. All ViewModels and UI code will work unchanged since they depend on the `IEtlProcessAnalysis` interface.
