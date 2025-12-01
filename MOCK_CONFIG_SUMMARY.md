# Mock Data Configuration - Summary

## ✅ Configuration Complete!

Your SPX application is now properly configured to use mock data for development.

## What Was Configured

### 1. MockEtlFileFactory Created
**File:** `SPX.UI/Services/MockEtlFileFactory.cs`

This factory creates mock ETL file instances that return sample data instead of parsing real ETL files:
- Mock process list (3 processes)
- Mock process analysis with full profiling data
- Simulates loading progress for realistic UI behavior

### 2. Dependency Injection Updated  
**File:** `SPX/App.xaml.cs`

Added conditional compilation to automatically use mock data in DEBUG mode:

```csharp
#if DEBUG
    services.AddSingleton<IEtlFileFactory, MockEtlFileFactory>();
#else
    services.AddSingleton<IEtlFileFactory, EtlFileFactory>();
#endif
```

### 3. SummaryPanelViewModel Added
The `SummaryPanelViewModel` was also registered in the DI container to support the new Summary panel.

## How It Works

### In DEBUG Mode (Development)
When you run the application in debug mode:
```bash
dotnet run --project SPX
# or just F5 in Visual Studio/VS Code
```

The app automatically:
1. Uses `MockEtlFileFactory`
2. Returns mock processes and analysis data
3. Loads the Summary panel with realistic sample data
4. Shows 5 modules and multiple functions with profiling metrics

### In RELEASE Mode (Production)
When you build for release:
```bash
dotnet run --project SPX --configuration Release
```

The app automatically:
1. Uses `EtlFileFactory`
2. Attempts to parse real ETL files
3. Uses actual ETL trace data

## Mock Data Available

When using mock mode, you get:

**Process Selection:**
- SampleApp.exe (PID 1234) - 125,000 samples
- explorer.exe (PID 5678) - 45,000 samples
- notepad.exe (PID 9012) - 2,500 samples

**Process Analysis (e.g., SampleApp.exe):**
- 5 modules (SampleApp.exe, ntdll.dll, kernel32.dll, user32.dll, gdi32.dll)
- 7+ functions (ProcessMainLoop, RenderFrame, UpdatePhysics, etc.)
- Sample counts, percentages, inclusive/exclusive times
- 3 threads with activity
- Call stacks and timeline events

## Testing the Summary Panel

To see the Summary panel in action:

1. Run the application: `dotnet run --project SPX`
2. The launcher should appear
3. "Open" any ETL file (the mock doesn't actually read files, so any path works)
4. Select "SampleApp.exe" from the process list
5. The Summary panel will load with:
   - Top section showing 5 modules
   - Bottom section showing functions
   - Search/filter functionality working
   - Click a module to filter functions

## Benefits

✅ **No ETL files needed** - Develop UI without real trace files  
✅ **Consistent data** - Same mock data every time for predictable testing  
✅ **Fast iteration** - No parsing overhead, instant loading  
✅ **Easy switching** - Change build configuration to test real ETL parsing  
✅ **Realistic behavior** - Progress reporting and async operations simulated  

## Next Steps

As you implement real ETL parsing in `EtlProcessAnalysis` and `EtlFile`, the application will automatically work with real data in RELEASE builds. All your UI code, ViewModels, and views will work unchanged because they depend on the `IEtlProcessAnalysis` interface, not the concrete implementation.

## Files Modified/Created

- ✅ Created: `SPX.UI/Services/MockEtlFileFactory.cs`
- ✅ Modified: `SPX/App.xaml.cs` (added conditional DI registration)
- ✅ Modified: `MOCK_DATA_USAGE.md` (updated documentation)
- ✅ Already exists: `SPX.Core/MockEtlProcessAnalysis.cs` (mock data provider)

Everything is ready to go! 🚀
