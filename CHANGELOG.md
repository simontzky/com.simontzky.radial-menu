# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.0.1] - 2025-08-20

### Added
- Initial release of Unity Radial Menu
- Radial menu interface for quick access to Unity Editor windows
- Customizable hotkey system with modifier key support
- Visual customization options (colors, radius, window size)
- Hold-to-open and toggle operation modes
- ScriptableObject-based configuration system
- Support for any Unity Editor window type
- Input monitoring system for global hotkey detection
- Visual feedback with hover effects and color-coded segments
- Comprehensive settings management

### Features
- **RadialMenuEditor**: Main radial menu window with circular interface
- **RadialMenuInputMonitor**: Global input detection and hotkey handling
- **RadialMenuSettings**: ScriptableObject for persistent configuration
- **RadialMenuItem**: Individual menu item configuration
- Assembly definition for proper package isolation
- Unity 2019.4+ compatibility

### Technical Details
- Editor-only assembly definition
- Proper Unity Package Manager structure
- Event-based input handling
- Reflection-based window type resolution
- Persistent settings with ScriptableObject
