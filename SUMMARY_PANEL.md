# Summary Panel Implementation

## Overview
The Summary panel provides a comprehensive view of profiling data similar to the Profile Explorer application. It displays both modules and functions with their associated profiling metrics in a split-view layout.

## Features

### Module View (Top Panel)
- **Module Name**: Name of the loaded DLL/EXE
- **Samples**: Total number of CPU samples attributed to this module
- **Percentage**: Percentage of total samples
- **Inclusive Time**: Total time spent in this module (including called functions)
- **Exclusive Time**: Time spent directly in this module (excluding called functions)

Features:
- Search/filter modules by name
- Click on a module to filter functions to only that module
- Clear button to remove module filter

### Function View (Bottom Panel)
- **Function Name**: Name of the function
- **Module**: The module containing this function
- **Samples**: Total number of CPU samples for this function
- **Percentage**: Percentage of total samples
- **Inclusive Time**: Time spent in this function including callees
- **Exclusive Time**: Time spent directly in this function

Features:
- Search/filter functions by name or module
- Automatically filters by selected module from top panel
- Shows all functions when no module is selected

## Architecture

### Components Created

1. **SummaryPanelViewModel.cs** (`SPX.UI/ViewModels/Panels/`)
   - Main view model for the Summary panel
   - Contains `ModuleItemViewModel` and `FunctionItemViewModel` wrapper classes
   - Implements filtering logic for both modules and functions
   - Loads data from `IEtlProcessAnalysis`

2. **SummaryPanelView.xaml** (`SPX.UI.WPF/Views/Panels/`)
   - WPF UserControl with split-panel layout
   - Uses DataGrid for displaying module and function data
   - Implements search boxes with placeholder text
   - Professional styling matching Profile Explorer

3. **SummaryPanelView.xaml.cs** (`SPX.UI.WPF/Views/Panels/`)
   - Code-behind file (minimal, just initialization)

4. **NullToVisibilityConverter.cs** (`SPX.UI.WPF/Converters/`)
   - Converter for showing/hiding UI elements based on null values
   - Used for the "clear selection" button visibility

### Integration Points

The Summary panel is integrated into the main analysis view:

1. **AnalysisViewModel.cs** - Added `SummaryPanel` property and constructor parameter
2. **AnalysisView.xaml** - Added Summary panel to AvalonDock layout as the primary panel
3. **AnalysisView.xaml.cs** - Added `ShowSummaryPanel()` method
4. **App.xaml** - Added converters and column header button style

## Usage

### With Mock Data

The Summary panel automatically loads when you analyze a process. With the mock data implementation:

```csharp
var mockAnalysis = new MockEtlProcessAnalysis("sample.etl", 1234);
summaryPanel.LoadAnalysis(mockAnalysis);
```

The mock data includes:
- 5 modules (SampleApp.exe, ntdll.dll, kernel32.dll, user32.dll, gdi32.dll)
- Multiple functions with realistic profiling data
- Sample counts, percentages, and timing information

### Features to Test

1. **Module Filtering**
   - Type in the module search box to filter modules
   - Click on a module to see only its functions in the bottom panel
   - Click the X button (when visible) to clear the module selection

2. **Function Filtering**
   - Type in the function search box to filter functions
   - Works in combination with module selection
   - Searches both function name and module name

3. **Resizable Panels**
   - Drag the splitter between modules and functions to resize
   - Both panels scroll independently

## Styling

The panel uses:
- Consolas font for data display (monospaced for alignment)
- Professional color scheme matching Profile Explorer
- Hover effects on DataGrid rows
- Selected item highlighting in light blue (#CCE8FF)
- Gray borders and section headers

## Future Enhancements

Potential improvements:
- [ ] Add sorting by clicking column headers
- [ ] Add context menu for copying data
- [ ] Add percentage bars for visual representation
- [ ] Add double-click to drill into function details
- [ ] Add keyboard shortcuts for navigation
- [ ] Add export functionality for filtered data
- [ ] Add column resize/reorder support
- [ ] Add multi-column sorting
