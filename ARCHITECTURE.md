# SPX Application Architecture

## Overview

SPX is a desktop application built using the **MVVM (Model-View-ViewModel)** architectural pattern. The solution is organized into multiple projects to promote separation of concerns, reusability, and maintainability.

## Project Structure

### SPX (Entry Point)
- **Purpose**: Application driver/host project
- **Technology**: WPF Application
- **Responsibilities**: 
  - Initialize and launch the main window
  - Bootstrap the application
  - Contains minimal logic (initialization only)

### SPX.Core (Model Layer)
- **Purpose**: Domain models, business logic, and data access
- **Technology**: .NET Class Library
- **Responsibilities**:
  - Define domain models (data structures)
  - Implement business logic and validation
  - **Services**: Handle external API interactions and data sources
  - **Repositories**: Manage data access and caching logic
- **Reusability**: Framework-agnostic; can be reused with different UI frameworks
- **Structure**: Organized with `/Services` and `/Repositories` folders

### SPX.UI (ViewModel Layer)
- **Purpose**: View models, presentation logic, and framework-agnostic services
- **Technology**: .NET Class Library
- **Responsibilities**:
  - Expose application data for UI consumption
  - Handle UI state management
  - Provide commands for user interactions
  - Transform model data for presentation
  - **Services**: Define service interfaces (INavigationService, IFileDialogService)
- **Reusability**: Framework-agnostic; can be reused with different UI frameworks
- **Structure**: Organized with `/ViewModels` and `/Services` folders

### SPX.UI.WPF (View Layer)
- **Purpose**: User interface components and WPF-specific services
- **Technology**: WPF Class Library
- **Responsibilities**:
  - Define XAML views and controls (including MainWindow)
  - Implement WPF-specific UI logic
  - Handle user input and gestures
  - Data binding to view models
  - **Services**: Implement WPF-specific service interfaces (FileDialogService)
  - **Converters**: Value converters for data binding (NullToBooleanConverter, CountToVisibilityConverter)
- **Structure**: Organized with `/Views`, `/Services`, `/Converters`, and `/ViewModels` folders

## MVVM Pattern

```
┌─────────────┐
│   SPX       │  (Driver)
└──────┬──────┘
       │
       ▼
┌─────────────┐
│ SPX.UI.WPF  │  (Views)
└──────┬──────┘
       │
       ▼
┌─────────────┐
│   SPX.UI    │  (ViewModels)
└──────┬──────┘
       │
       ▼
┌─────────────┐
│  SPX.Core   │  (Models)
└─────────────┘
```

### Separation of Concerns

- **Models** (`SPX.Core`): Represent the data and business logic
- **ViewModels** (`SPX.UI`): Act as intermediaries between models and views
- **Views** (`SPX.UI.WPF`): Display data and handle user interactions

## Current Implementation Details

### Dependency Injection
- **Container**: Microsoft.Extensions.DependencyInjection configured in `SPX/App.xaml.cs`
- **Lifetime Management**:
  - Singleton: MainWindowViewModel, NavigationService, FileDialogService, MainWindow
  - Transient: All other ViewModels (LauncherViewModel, ProcessSelectionViewModel, AnalysisViewModel)
- **Service Provider**: Created in App constructor, disposed on application exit

### Navigation System
- **INavigationService**: Framework-agnostic interface in `SPX.UI/Services`
  - `NavigateTo<TViewModel>()`: Generic navigation
  - `NavigateToProcessSelection(string filePath)`: Navigate with file path initialization
  - `NavigateToAnalysis(string filePath, ProcessInfo process)`: Navigate with context
- **NavigationService**: Implementation coordinates with MainWindowViewModel.CurrentViewModel
- **View Resolution**: Automatic via WPF DataTemplates in MainWindow.xaml

### MVVM Implementation
- **Library**: CommunityToolkit.Mvvm
  - `[ObservableProperty]`: Auto-generates property change notifications
  - `[RelayCommand]`: Auto-generates ICommand implementations
- **Data Binding**: One-way and two-way bindings with explicit mode specifications where needed
- **Value Converters**: Custom converters in `SPX.UI.WPF/Converters` for UI-specific transformations

### Current Views
1. **LauncherView**: Browse for files, display recent files (mock data)
2. **ProcessSelectionView**: Display process list with search/filter (mock data)
3. **AnalysisView**: Main analysis shell with placeholder panels (Modules, Functions, Details, Call Stack)

### Data Flow
```
User Action → Command (ViewModel) → Service → ViewModel Update → View Update (Data Binding)
```

### File Organization
- **SPX.UI**:
  - `/ViewModels`: All ViewModel classes
  - `/Services`: Service interfaces (INavigationService, IFileDialogService)
- **SPX.UI.WPF**:
  - `/Views`: All XAML view files and code-behind
  - `/Services`: WPF-specific service implementations
  - `/Converters`: Value converters for XAML binding

## Benefits

1. **Framework Flexibility**: `SPX.Core` and `SPX.UI` are UI framework-agnostic, allowing potential migration to other UI technologies (e.g., Avalonia, MAUI, Uno Platform) without rewriting business logic
2. **Testability**: Each layer can be tested independently; ViewModels are testable without UI
3. **Maintainability**: Clear separation of concerns makes the codebase easier to understand and modify
4. **Reusability**: Core logic can be shared across different UI implementations
5. **Organized Data Access**: Services provide structured abstraction for platform-specific functionality
6. **Modern MVVM**: CommunityToolkit.Mvvm reduces boilerplate code with source generators
