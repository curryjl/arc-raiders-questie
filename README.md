# QuestTracker - Quest Overlay Application

A WPF overlay application for game quest tracking with modularized architecture.

## Project Structure

The project has been modularized for better maintainability and code organization:

```
QuestTracker/
├── Models/
│   └── Quest.cs                 # Quest data model and QuestType enum
├── Services/
│   └── QuestService.cs          # Quest data management and search logic
├── Constants.cs                 # Application constants (Windows API, hotkeys)
├── NativeMethods.cs             # Windows API P/Invoke declarations
├── MainWindow.xaml              # Main window UI definition
├── MainWindow.xaml.cs           # Main window code-behind (UI logic)
├── App.xaml                     # Application definition
└── App.xaml.cs                  # Application code-behind
```

## Module Descriptions

### Constants.cs
Contains all application constants organized into static nested classes:
- **WindowStyles**: Windows API constants for window styling (transparency, layering, activation)
- **WindowMessages**: Windows message constants (WM_HOTKEY)
- **KeyModifiers**: Keyboard modifier constants (ALT, CTRL)
- **HotkeyIds**: Unique identifiers for registered hotkeys

### NativeMethods.cs
Windows API interop layer containing P/Invoke declarations:
- `GetWindowLong`: Retrieves window attributes
- `SetWindowLong`: Sets window attributes
- `RegisterHotKey`: Registers global hotkeys
- `UnregisterHotKey`: Unregisters global hotkeys

### Models/Quest.cs
Data model representing a quest:
- **Quest class**: Contains Name, Description, and Type properties
- **QuestType enum**: Defines quest categories (Main, Side, Daily, Weekly, Challenge, Tutorial)

### Services/QuestService.cs
Service layer for quest data management:
- `GetAllQuests()`: Returns all available quests
- `SearchQuests(string)`: Searches quests by name
- `GetQuestByName(string)`: Retrieves a specific quest
- `GetQuestDescription(string)`: Gets quest description by name
- Contains the quest database initialization

### MainWindow.xaml.cs
Main application window focusing on UI logic:
- Window lifecycle management (Loaded, Closed events)
- Hotkey handling via WndProc
- UI panel toggling (search panel, quest details panel)
- Click-through mode management
- Integration with QuestService for data operations

## Features

### Global Hotkeys
- **Alt+S**: Toggle search panel
- **Ctrl+Alt+C**: Toggle click-through mode
- **Ctrl+Alt+X**: Close overlay

### Search Functionality
- Real-time quest search
- Keyboard navigation (Enter to select, ESC to close)
- Filtered results display

### Overlay Modes
- **Normal mode**: Window can receive clicks and input
- **Click-through mode**: Clicks pass through to applications below

## Benefits of Modularization

1. **Separation of Concerns**: Each module has a single, well-defined responsibility
2. **Maintainability**: Easier to locate and modify specific functionality
3. **Testability**: Services and models can be unit tested independently
4. **Reusability**: Constants and NativeMethods can be reused in other Windows applications
5. **Readability**: Code is organized logically with clear naming conventions
6. **Extensibility**: Easy to add new quest sources (JSON files, APIs, databases) by modifying QuestService

## Future Enhancements

- Load quests from external JSON file (quests.json)
- Add quest filtering by QuestType
- Implement quest completion tracking
- Add quest rewards and prerequisites
- Database integration for persistent storage
- Configuration file for customizable hotkeys

## Technologies

- .NET 8.0
- WPF (Windows Presentation Foundation)
- Windows API (User32.dll)
- C# 12

## Building

```bash
dotnet build QuestTracker.csproj
```

## Running

```bash
dotnet run --project QuestTracker.csproj
```
