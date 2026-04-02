# Lure

A tray-based automation tool for **Fishing Planet** lure fishing. Simulates mouse clicks and keyboard input through global hotkeys to assist with repetitive reeling actions.

## Features

- **Cycle Mode** — Automatically alternates between press and release with configurable timing
- **Hold Mode** — Continuously holds input without releasing
- **Stop** — Instantly stops all actions
- Three customizable global hotkeys (Cycle / Hold / Stop)
- Configurable hold and release durations (1–10,000 ms)
- Input modes: Mouse Left Click, Mouse Right Click, Keyboard Space
- Runs quietly in the system tray

## Requirements

- Windows 10/11
- .NET 9.0 Runtime (or use the self-contained build)

## Build

```bash
dotnet build
```

## Run

```bash
dotnet run --project Lure
```

## Publish (Self-Contained)

```bash
dotnet publish -c Release -r win-x86
```

The executable will be in `Lure/bin/Release/net9.0-windows/win-x86/publish/`.

## Usage

1. Launch the app — it appears as a tray icon
2. Right-click the tray icon to open settings
3. Configure your hotkeys and timing
4. In Fishing Planet, use the hotkeys to automate lure reeling

## License

MIT
