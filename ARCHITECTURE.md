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
- **Purpose**: View models and presentation logic
- **Technology**: .NET Class Library
- **Responsibilities**:
  - Expose application data for UI consumption
  - Handle UI state management
  - Provide commands for user interactions
  - Transform model data for presentation
- **Reusability**: Framework-agnostic; can be reused with different UI frameworks

### SPX.UI.WPF (View Layer)
- **Purpose**: User interface components
- **Technology**: WPF Class Library
- **Responsibilities**:
  - Define XAML views and controls (including MainWindow)
  - Implement WPF-specific UI logic
  - Handle user input and gestures
  - Data binding to view models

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

## Benefits

1. **Framework Flexibility**: `SPX.Core` and `SPX.UI` are UI framework-agnostic, allowing potential migration to other UI technologies (e.g., Avalonia, MAUI, Uno Platform) without rewriting business logic
2. **Testability**: Each layer can be tested independently
3. **Maintainability**: Clear separation of concerns makes the codebase easier to understand and modify
4. **Reusability**: Core logic can be shared across different UI implementations
5. **Organized Data Access**: Services and repositories within `SPX.Core` provide structured data management
