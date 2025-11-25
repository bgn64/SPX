# SPX - ETL Viewer UI Design

## Application Overview
A desktop application for viewing CPU sample data from ETL files, displaying distribution across modules, functions, and assembly instructions.

---

## Screen 1: Welcome/Start Screen

```
╔════════════════════════════════════════════════════════════════════════╗
║  File  Help                                                            ║
╠════════════════════════════════════════════════════════════════════════╣
║                                                                        ║
║                           [SPX Logo/Title]                             ║
║                      ETL Performance Analyzer                          ║
║                                                                        ║
║                                                                        ║
║                    ┌─────────────────────────┐                        ║
║                    │   Browse for ETL File   │                        ║
║                    └─────────────────────────┘                        ║
║                                                                        ║
║                                                                        ║
║                         Recent Files:                                 ║
║                    ┌─────────────────────────┐                        ║
║                    │ 📄 trace_001.etl        │                        ║
║                    │    C:\Traces\...        │                        ║
║                    │    Opened: 2 hours ago  │                        ║
║                    ├─────────────────────────┤                        ║
║                    │ 📄 performance.etl      │                        ║
║                    │    D:\Data\...          │                        ║
║                    │    Opened: Yesterday    │                        ║
║                    ├─────────────────────────┤                        ║
║                    │ 📄 app_trace.etl        │                        ║
║                    │    C:\Work\...          │                        ║
║                    │    Opened: 3 days ago   │                        ║
║                    └─────────────────────────┘                        ║
║                                                                        ║
║                                                                        ║
╚════════════════════════════════════════════════════════════════════════╝
```

**Features:**
- Clean, centered welcome screen
- Prominent "Browse" button for opening files
- Recent files list with clickable items
- Shows file path and last opened time
- File menu in menu bar for opening files

---

## Screen 2: Process Selection Dialog

```
╔════════════════════════════════════════════════════════════════════════╗
║                         Select Process                            [X]  ║
╠════════════════════════════════════════════════════════════════════════╣
║                                                                        ║
║  File: C:\Traces\trace_001.etl                                        ║
║                                                                        ║
║  ┌────────────────────────────────────────────────────────────────┐  ║
║  │ 🔍 Search processes...                                         │  ║
║  └────────────────────────────────────────────────────────────────┘  ║
║                                                                        ║
║  ┌────────────────────────────────────────────────────────────────┐  ║
║  │ Process Name              PID      CPU Samples    Sample %     │  ║
║  ├────────────────────────────────────────────────────────────────┤  ║
║  │ ▶ myapp.exe              4532      125,430        45.2%        │◄─Selected
║  │   chrome.exe             2156       85,234        30.7%        │  ║
║  │   explorer.exe           1024       42,156        15.2%        │  ║
║  │   svchost.exe            892        15,234         5.5%        │  ║
║  │   System                 4           9,456         3.4%        │  ║
║  │   ...                                                           │  ║
║  │                                                                 │  ║
║  └────────────────────────────────────────────────────────────────┘  ║
║                                                                        ║
║                                                                        ║
║                            [Cancel]  [Open]                           ║
║                                                                        ║
╚════════════════════════════════════════════════════════════════════════╝
```

**Features:**
- Modal dialog appearing after ETL file selection
- Shows file path being analyzed
- Search box to filter processes
- Sortable table with:
  - Process name
  - Process ID (PID)
  - Total CPU samples
  - Percentage of total samples
- Sorted by sample count by default (most active first)
- Single selection with visual highlight
- Cancel or proceed with Open button

---

## Screen 3: Main Analysis View - Dockable Panels (Default Layout)

```
╔════════════════════════════════════════════════════════════════════════╗
║  File  View  Panels  Analysis  Help                                   ║
╠════════════════════════════════════════════════════════════════════════╣
║  📂 trace_001.etl  >  myapp.exe (PID: 4532)          [Open File ▼]   ║
╠═══════════════════════════════════════╦════════════════════════════════╣
║ ┌─────────────────────────────────────┐║┌──────────────────────────────┐║
║ │ Modules            [□][▼][×]        │║│ Functions      [□][▼][×]    │║
║ ├─────────────────────────────────────┤║├──────────────────────────────┤║
║ │ Module Name           Samples  %    │║│ 🔍 Filter functions...       │║
║ │ ─────────────────────────────────── │║│                              │║
║ │ ▼ myapp.exe          65,430  52.1%  │║│ Function Name     Samples  % │║
║ │   ▼ user32.dll       28,156  22.4%  │║│ ──────────────────────────── │║
║ │     ntdll.dll        18,234  14.5%  │║│ ProcessFrame      12,456  19%│║
║ │     kernel32.dll      8,920   7.1%  │║│ RenderScene        9,234  14%│║
║ │     msvcrt.dll        4,690   3.7%  │║│ UpdateGameLogic    8,120  12%│║
║ │     ...                             │║│ WindowProc         6,890  10%│║
║ │                                     │║│ ParseInput         5,234   8%│║
║ │                                     │║│ ...                          │║
║ │                                     │║│                              │║
║ │                                     │║│                              │║
║ │                                     │║│                              │║
║ │ [Expand All] [Collapse All]        │║│ [Show Call Tree]             │║
║ └─────────────────────────────────────┘║└──────────────────────────────┘║
║ ┌─────────────────────────────────────┐║┌──────────────────────────────┐║
║ │ Details            [□][▼][×]        │║│ Call Stack     [□][▼][×]    │║
║ ├─────────────────────────────────────┤║├──────────────────────────────┤║
║ │ Selected: myapp.exe                 │║│ ProcessFrame                 │║
║ │ Total Samples: 65,430               │║│  └─ RenderScene              │║
║ │ Exclusive: 15,234                   │║│      └─ DrawMesh             │║
║ │ Path: C:\Program Files\...          │║│          └─ glDrawElements   │║
║ │                                     │║│                              │║
║ │                                     │║│ Hot Path: 45.2% of samples   │║
║ └─────────────────────────────────────┘║└──────────────────────────────┘║
╠════════════════════════════════════════╩════════════════════════════════╣
║  Ready  │  125,430 total samples  │  Process: myapp.exe (PID: 4532)    ║
╚════════════════════════════════════════════════════════════════════════╝
```

**Features:**
- All views shown as resizable, dockable panels
- Each panel has its own title bar with controls: Minimize [□], Menu [▼], Close [×]
- Default layout: 2x2 grid (Modules, Functions, Details, Call Stack)
- Panels can be dragged, docked, or floated
- Dividers can be dragged to resize panels

---

## Screen 4: Instructions View Panel

```
╔════════════════════════════════════════════════════════════════════════╗
║  File  View  Panels  Analysis  Help                                   ║
╠════════════════════════════════════════════════════════════════════════╣
║  📂 trace_001.etl  >  myapp.exe (PID: 4532)          [Open File ▼]   ║
╠════════════════════════════════════════════════════════════════════════╣
║ ┌──────────────────────────────────────────────────────────────────┐ ║
║ │ Instructions                              [□][▼][×]              │ ║
║ ├──────────────────────────────────────────────────────────────────┤ ║
║ │ Function: ProcessFrame               Module: myapp.exe           │ ║
║ │ Total Samples: 12,456                                            │ ║
║ │                                                                   │ ║
║ │ Address      Instruction                    Samples    % Func    │ ║
║ │ ────────────────────────────────────────────────────────────────│ ║
║ │ 0x00401120   push rbp                          156      1.3%     │ ║
║ │ 0x00401121   mov rbp, rsp                       89      0.7%     │ ║
║ │ 0x00401124   sub rsp, 0x40                      34      0.3%     │ ║
║ │ 0x00401128   call UpdateGameLogic            3,456     27.7%  ██ │ ║
║ │ 0x0040112D   test eax, eax                      78      0.6%     │ ║
║ │ 0x0040112F   je 0x00401145                      23      0.2%     │ ║
║ │ 0x00401131   call RenderScene                5,234     42.0%  ██ │ ║
║ │ 0x00401136   mov rcx, [rbp+0x10]               234      1.9%     │ ║
║ │ 0x0040113A   call ProcessInput                 891      7.2%  █  │ ║
║ │ 0x0040113F   xor eax, eax                       45      0.4%     │ ║
║ │ ...                                                               │ ║
║ │                                                                   │ ║
║ │ [Copy] [Export] [Jump to Function]                               │ ║
║ └──────────────────────────────────────────────────────────────────┘ ║
║                                                                        ║
╠════════════════════════════════════════════════════════════════════════╣
║  Ready  │  125,430 total samples  │  Process: myapp.exe (PID: 4532)  ║
╚════════════════════════════════════════════════════════════════════════╝
```

**Note:** Instructions panel can be opened via Panels menu and positioned anywhere

---

## Screen 5: Custom Layout Example (All Panels Visible)

```
╔════════════════════════════════════════════════════════════════════════╗
║  File  View  Panels  Analysis  Help                                   ║
╠════════════════════════════════════════════════════════════════════════╣
║  📂 trace_001.etl  >  myapp.exe (PID: 4532)          [Open File ▼]   ║
╠══════════════════════════╦═════════════════════════════════════════════╣
║ ┌────────────────────────┐║┌───────────────────────────────────────┐ ║
║ │ Modules    [□][▼][×]  │║│ Functions          [□][▼][×]         │ ║
║ ├────────────────────────┤║├───────────────────────────────────────┤ ║
║ │ myapp.exe   65,430 52% │║│ 🔍 Filter...                          │ ║
║ │ user32.dll  28,156 22% │║│ ProcessFrame      12,456  19%         │ ║
║ │ ntdll.dll   18,234 14% │║│ RenderScene        9,234  14%         │ ║
║ │ kernel32    8,920   7% │║│ UpdateGameLogic    8,120  12%         │ ║
║ │ ...                    │║│ ...                                   │ ║
║ └────────────────────────┘║└───────────────────────────────────────┘ ║
║ ┌────────────────────────┐║┌───────────────────────────────────────┐ ║
║ │ Details    [□][▼][×]  │║│ Instructions       [□][▼][×]         │ ║
║ ├────────────────────────┤║├───────────────────────────────────────┤ ║
║ │ myapp.exe              │║│ Function: ProcessFrame                │ ║
║ │ Samples: 65,430        │║│ 0x401128  call UpdateGameLogic  3,456 │ ║
║ │ Exclusive: 15,234      │║│ 0x401131  call RenderScene      5,234 │ ║
║ └────────────────────────┘║│ ...                                   │ ║
║ ┌────────────────────────┐║│                                       │ ║
║ │ Call Stack [□][▼][×]  │║│                                       │ ║
║ ├────────────────────────┤║└───────────────────────────────────────┘ ║
║ │ ProcessFrame           │║                                          ║
║ │  └─ RenderScene        │║                                          ║
║ │      └─ DrawMesh       │║                                          ║
║ └────────────────────────┘║                                          ║
╠══════════════════════════╩═════════════════════════════════════════════╣
║  Ready  │  125,430 total samples  │  Process: myapp.exe (PID: 4532)  ║
╚════════════════════════════════════════════════════════════════════════╝
```

**Features:**
- User has arranged panels in custom layout
- Instructions panel takes larger area on right
- Multiple small panels stacked on left
- Each panel independently scrollable and resizable

---

## Screen 6: Panels Menu

```
╔════════════════════════════════════════════════════════════════════════╗
║  File  View  Panels  Analysis  Help                                   ║
║             ═══════                                                    ║
║             ☑ Modules                                                 ║
║             ☑ Functions                                               ║
║             ☑ Instructions                                            ║
║             ☑ Call Stack                                              ║
║             ☑ Details                                                 ║
║             ☐ Hot Paths                                               ║
║             ☐ Timeline                                                ║
║             ☐ Summary Statistics                                      ║
║             ─────────────────────────                                 ║
║             Reset Layout                                              ║
║             Save Layout...                                            ║
║             Load Layout...                                            ║
║                                                                        ║
╚════════════════════════════════════════════════════════════════════════╝
```

**Features:**
- Toggle panels on/off with checkboxes
- Add additional specialized panels as needed
- Save/load custom layouts
- Reset to default layout

---

## Screen 7: File Menu Actions

```
╔════════════════════════════════════════════════════════════════════════╗
║  File  View  Panels  Analysis  Help                                   ║
║  ════                                                                  ║
║  Open ETL File...        Ctrl+O                                       ║
║  ──────────────────────────────                                       ║
║  Recent Files                  ▶ ┌──────────────────────────────┐    ║
║  ──────────────────────────────   │ trace_001.etl               │    ║
║  Close File              Ctrl+W   │ performance.etl             │    ║
║  ──────────────────────────────   │ app_trace.etl               │    ║
║  Exit                    Alt+F4   │ ──────────────────────────  │    ║
║                                   │ Clear Recent Files          │    ║
║                                   └──────────────────────────────┘    ║
║                                                                        ║
╚════════════════════════════════════════════════════════════════════════╝
```

---

## Key UI/UX Features

### Navigation Flow (Current Implementation)
1. **Start** → LauncherView with Browse button and Recent files list (mock data)
2. **File Selected** → NavigateToProcessSelection(filePath) → ProcessSelectionView shows process list (mock data)
3. **Process Selected** → NavigateToAnalysis(filePath, process) → AnalysisView with placeholder panels
4. **Open Another File** → OpenFile command → Returns to LauncherView
5. **Navigation Service** → INavigationService coordinates view transitions via MainWindowViewModel.CurrentViewModel

### Visual Design Elements
- **Header Bar**: Always shows current file and process breadcrumb
- **Quick Switch**: Dropdown in header to quickly open another file
- **Dockable Panels**: All analysis views are independent, resizable panels
- **Panel Controls**: Each panel has minimize, menu, and close buttons
- **Drag & Drop**: Panels can be dragged to dock in different positions
- **Status Bar**: Shows summary statistics and current state
- **Color Coding**: 
  - Hot paths in red/warm colors
  - Cool paths in blue/cool colors
  - Percentage bars for visual representation

### Interactive Elements
- **Expandable Trees**: Modules and functions can expand/collapse
- **Sorting**: Click column headers to sort
- **Filtering**: Search boxes to narrow results
- **Double-click**: Navigate from module → functions → instructions
- **Right-click Context Menus**: Export, copy data, navigate to
- **Panel Docking**: Drag panels to dock left, right, top, bottom, or center
- **Panel Floating**: Drag panels outside to create floating windows
- **Panel Visibility**: Toggle panels via Panels menu

### Data Presentation
- **Hierarchical Views**: Show parent-child relationships
- **Percentage Bars**: Visual indication of sample distribution
- **Hot Path Highlighting**: Emphasize high-sample areas
- **Tooltips**: Hover for additional details

---

## Window States

### Loading State
```
┌────────────────────────────────┐
│  Loading ETL File...           │
│                                │
│  ████████████░░░░░░░  65%      │
│                                │
│  Parsing CPU samples...        │
│  125,430 samples processed     │
│                                │
│           [Cancel]             │
└────────────────────────────────┘
```

### Error State
```
┌────────────────────────────────┐
│  ⚠ Error Opening File          │
│                                │
│  Unable to parse ETL file:     │
│  trace_001.etl                 │
│                                │
│  The file may be corrupted     │
│  or in an unsupported format.  │
│                                │
│           [OK]                 │
└────────────────────────────────┘
```

---

## Implementation Notes

### Technology Stack (Current Implementation)
- **Framework**: WPF (.NET 10)
- **Architecture**: MVVM with Dependency Injection
- **MVVM Library**: CommunityToolkit.Mvvm (ObservableObject, RelayCommand attributes)
- **DI Container**: Microsoft.Extensions.DependencyInjection
- **Projects**:
  - `SPX` - Application entry point, DI configuration
  - `SPX.Core` - Business logic (future: ETL parsing)
  - `SPX.UI` - Framework-agnostic ViewModels and service interfaces
  - `SPX.UI.WPF` - WPF-specific Views, Services, and Converters

### WPF Controls (Current Implementation)
- **LauncherView**: StackPanel with Button, ItemsControl for recent files
- **ProcessSelectionView**: Border with DataGrid, TextBox (search), styled buttons
- **AnalysisView**: DockPanel with Menu, Grid with GridSplitters for resizable panels (placeholder content)
- **MainWindow**: ContentControl with DataTemplates for view switching
- **Panel System**: Currently basic Grid with GridSplitters (future: consider AvalonDock)
- **Future Panels**: TreeView (modules), DataGrid (functions/instructions)
- **Charts**: Future consideration - OxyPlot or LiveCharts
- **Status Bar**: Implemented in AnalysisView with DockPanel

### Recommended Docking Library
- **AvalonDock**: Popular WPF docking library (free, open-source)
  - Provides drag-and-drop docking
  - Floating windows
  - Auto-hide panels
  - Layout serialization
  - Similar to Visual Studio's docking system

### MVVM Structure (Current Implementation)
- **Views** (`SPX.UI.WPF/Views`): 
  - LauncherView (welcome/start screen)
  - ProcessSelectionView (process selection dialog)
  - AnalysisView (main analysis with panel placeholders)
  - LoadedFileView (legacy view)
  - MainWindow (shell with ContentControl for view switching)
- **ViewModels** (`SPX.UI/ViewModels`): Using CommunityToolkit.Mvvm
  - MainWindowViewModel (manages CurrentViewModel for navigation)
  - LauncherViewModel (browse files, recent files)
  - ProcessSelectionViewModel (process list, filtering)
  - AnalysisViewModel (main analysis state, breadcrumb)
  - LoadedFileViewModel (legacy)
- **Models** (`SPX.UI`): 
  - ProcessInfo (process data with name, PID, samples)
  - RecentFileInfo (recent file metadata)
  - Future: EtlFile, Module, Function, Instruction
- **Services**:
  - `SPX.UI/Services`: INavigationService, IFileDialogService (framework-agnostic interfaces)
  - `SPX.UI.WPF/Services`: FileDialogService (WPF implementation)
  - Future: EtlParser, RecentFilesService, LayoutService
- **Converters** (`SPX.UI.WPF/Converters`): NullToBooleanConverter, CountToVisibilityConverter

### Panel Communication (Future Implementation)
- **Current**: Basic navigation between top-level views via INavigationService
- **Future Options**:
  - **Event Aggregator**: Panels communicate via message bus/event aggregator
    - Example: Selecting a module in Modules panel updates Functions panel
    - Clicking a function updates Instructions panel
  - **Shared ViewModel**: Alternative approach with shared state in AnalysisViewModel
  - **Commands**: Navigation commands trigger updates across panels

