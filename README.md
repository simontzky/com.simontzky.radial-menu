# Unity Radial Menu

A customizable Unity Editor extension that provides quick access to commonly used windows through a radial menu interface.

![Unity Version](https://img.shields.io/badge/Unity-2019.4%2B-blue)
![License](https://img.shields.io/badge/License-MIT-green)

## Features

- Quick access to Unity Editor windows and custom methods with customizable hotkeys
- Uses reflection to call any static method - not limited to just opening windows
- Radial interface with visual feedback
- Hold-to-open or toggle modes
- Configurable colors and method selection

## Installation

### Via Unity Package Manager (Git URL)

1. Open Unity Package Manager (`Window > Package Manager`)
2. Click the `+` button and select `Add package from git URL...`
3. Enter: `https://github.com/YOUR_USERNAME/unity-radial-menu.git`

### Via Package Manager (Local)

1. Download this repository
2. In Package Manager, click `+` and select `Add package from disk...`
3. Select the `package.json` file

## Quick Start

1. Install the package
2. Right-click in Project window → `Create > Tools > Radial Menu Settings`
3. Configure your hotkey (default: `Ctrl + Q`)
4. Add menu items for Unity windows or your own static methods
5. Press the hotkey to use the menu

## Configuration

### Basic Setup

1. Create a `RadialMenuSettings` asset in your project
2. Configure:
   - **Trigger Key**: Main activation key
   - **Modifiers**: Ctrl, Alt, or Shift requirements
   - **Hold to Open**: Choose hold or toggle mode

### Adding Windows and Custom Methods

The package uses reflection to call any static method. Add Unity windows using their type paths, or call your own static methods:

**Unity Windows:**
```
UnityEditor.ConsoleWindow          - Console
UnityEditor.SceneHierarchyWindow   - Hierarchy
UnityEditor.ProjectBrowser         - Project
UnityEditor.InspectorWindow        - Inspector
UnityEditor.SceneView              - Scene View
UnityEditor.GameView               - Game View
```

**Custom Static Methods:**
```
MyNamespace.MyClass.MyStaticMethod - Your custom method
```

**Note:** Methods must be static and accessible. For custom methods, ensure your class and method are public and static.


## Usage

- **Default hotkey**: Ctrl + Q
- **Navigation**: Move mouse to select segments
- **Selection**: Click to execute method/open window (or release key in hold mode)
- **Close**: Press Escape or use hotkey again

## Requirements

- Unity 2019.4 or later

## License

MIT License - see [LICENSE](LICENSE) file for details.
