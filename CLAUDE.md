# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Lure is an automation assistant for Fishing Planet lure fishing. It simulates mouse clicks and keyboard input via global hotkeys to automate repetitive reeling actions. Supports Cycle (alternating press/release) and Hold (continuous press) modes.

- **Language/Framework:** C# / .NET 9.0 Windows Forms
- **Platform:** Windows Desktop (net9.0-windows)
- **No external NuGet dependencies** — uses only built-in .NET libraries and P/Invoke (user32.dll)

## Build & Run

```bash
dotnet build                          # Build
dotnet run --project Lure             # Run
dotnet publish -c Release -r win-x86  # Publish (self-contained executable)
```

No test framework or linter configured.

## Architecture

**Entry point:** `Program.cs` — ensures single instance via Mutex, launches `TrayApplicationContext`.

**Core flow:** Load settings -> Register global hotkeys -> Execute actions -> Update tray icon

Key modules:

- **Core/** — Hotkey and input simulation logic
  - `ActionEngine` — State machine handling Cycle (alternating press/release) and Hold (continuous press) modes
  - `GlobalHotkeyManager` — Wraps Windows `RegisterHotKey` API
  - `KeyboardSimulator` + `NativeMethods` — Input simulation via `SendInput` P/Invoke
- **Models/** — `AppSettings` (configuration), `HotkeyBinding` (key+modifier pair)
- **Services/** — `SettingsService` serializes/deserializes settings as JSON (stored in `settings.json`)
- **UI/** — `TrayApplicationContext` (tray icon & main logic), `SettingsForm` (settings dialog), `HotkeyTextBox` (custom hotkey capture control)

## Key Design Notes

- Three global hotkeys: Cycle, Hold, Stop — all customizable in SettingsForm
- Input modes: Mouse Left Click, Mouse Right Click (optional), Keyboard Space
- Hold/Release durations configurable (1–10,000 ms)
- Settings file path: `{AppContext.BaseDirectory}/settings.json`
