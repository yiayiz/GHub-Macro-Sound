# GHub-Macro-Sound

[![release](https://img.shields.io/github/v/release/yiayiz/GHub-Macro-Sound?label=release&sort=semver)](https://github.com/yiayiz/GHub-Macro-Sound/releases) [![license](https://img.shields.io/github/license/yiayiz/GHub-Macro-Sound?label=license)](LICENSE) [![downloads](https://img.shields.io/github/downloads/yiayiz/GHub-Macro-Sound/total?label=downloads)](https://github.com/yiayiz/GHub-Macro-Sound/releases) ![platform](https://img.shields.io/badge/platform-Windows-blue) ![language](https://img.shields.io/badge/language-C%23%2087.1%25%20%7C%20Lua%2012.9%25-blue) [![code size](https://img.shields.io/github/languages/code-size/yiayiz/GHub-Macro-Sound?label=code%20size)](https://github.com/yiayiz/GHub-Macro-Sound) [![last commit](https://img.shields.io/github/last-commit/yiayiz/GHub-Macro-Sound?label=last%20commit)](https://github.com/yiayiz/GHub-Macro-Sound/commits/main)

**English** | [中文](README.zh-CN.md)

A lightweight Windows tray utility that plays a short **start / stop tone** when a Logitech G HUB Lua script toggles macro loops with mouse buttons.

It is designed for everyday desktop workflows where you want clear audible feedback for a toggled loop, without installing a keyboard-hook framework or running a background service.

## Features

- Two mouse buttons toggle two G HUB macro loops independently (`F2Loop` and `F3LOOP`).
- Only one loop runs at a time: pressing the other button stops the current loop silently and starts the new one with the start tone.
- Distinct tones: a higher **start** tone and a lower **stop** tone; both loops reuse the same pair of sounds.
- Tray menu with test tones, start-with-Windows toggle, and exit.
- Custom WAV sounds can be replaced without changing the code.
- No keyboard hooks, no DLL injection, no synthetic input, no network access.
- Small single-file executable; all state stays local.

## How it works

```text
F2 button (G11) ──> toggle F2Loop  ──> F13 (start) / F14 (stop)
F3 button (G10) ──> toggle F3LOOP ──> F13 (start) / F14 (stop)
```

F13 and F14 are **internal signal keys** between the G HUB Lua script and the tray utility. The tray utility registers them with the Windows `RegisterHotKey` API and consumes them, so they are not passed to other applications.

The actual loop key (for example `F2` or `F3`) is still produced by the G HUB macro. The tray utility only listens for the signal keys and plays audio.

## Repository layout

```text
GHub-Macro-Sound/
├─ lua/
│  └─ GHubMacroSound.lua      # Paste into the G HUB profile Lua editor
├─ src/
│  ├─ GHubMacroSound.csproj
│  ├─ Program.cs
│  ├─ app.manifest
│  ├─ GHubMacroSound.ico
│  └─ Sounds/
│     ├─ start.wav
│     └─ stop.wav
├─ LICENSE
├─ README.md              English README
└─ README.zh-CN.md        Chinese README
```

## Requirements

- Windows 10 or Windows 11
- Logitech G HUB
- .NET 8 Desktop Runtime to run the prebuilt executable, or .NET 8 SDK to build from source

## Quick start

### 1. Run the tray utility

Build it (see [Build](#build)) or use the published `GHubMacroSound.exe`.

Double-click `GHubMacroSound.exe`. A tray icon appears in the notification area. On Windows 11 it may be in the hidden-icons overflow (`^`) first; you can drag it onto the taskbar to keep it visible.

Right-click the tray icon and use:

- **Test: start tone** — plays the higher start tone.
- **Test: stop tone** — plays the lower stop tone.
- **Start with Windows** — adds/removes the current executable from the current user's startup entry.
- **Exit** — stops the utility.

### 2. Prepare the G HUB macros

In G HUB, create two macros named `F2Loop` and `F3LOOP`:

- Record the key you want to loop (`F2` for `F2Loop`, `F3` for `F3LOOP`).
- Set the repeat type to **Toggle** for both.
- **Do not bind these macros to any button.** The Lua script will start and stop them by name.

### 3. Add the Lua script

1. Open the G HUB profile you want to use.
2. Open the profile's Lua script editor and paste the contents of `lua/GHubMacroSound.lua`.
3. Save the script and make sure it is the active script for that profile.
4. Remove the original macro bindings from the mouse buttons you want to use, so the Lua script can handle those buttons.

### 4. Confirm the button numbers

The script defaults are for a Logitech G604:

- `TOGGLE_BUTTON_F2 = 11` — G11 (upper side button)
- `TOGGLE_BUTTON_F3 = 10` — G10 (lower side button)

Mouse button numbers can vary between devices.

1. Uncomment this line in the Lua script:

   ```lua
   OutputLogMessage("event=%s arg=%s\n", event, arg)
   ```

2. Save the script.
3. Open the script editor's **Output** panel.
4. Press each mouse button once and read its `arg=...` value.
5. Set `TOGGLE_BUTTON_F2` / `TOGGLE_BUTTON_F3` to those values, comment the log line again, and save.

### 5. Test

Press the F2 button once:

- The `F2Loop` loop should start and you should hear the start tone.
- Press the same button again: the loop should stop and you should hear the stop tone.

Press the F3 button once:

- The `F3LOOP` loop should start and you should hear the start tone.
- Press the same button again: the loop should stop and you should hear the stop tone.

If one loop is running and you press the other loop's button, the old loop stops silently and the new loop starts with the start tone.

## Configuration

### Lua script

| Setting | Default | Description |
|---|---|---|
| `TOGGLE_BUTTON_F2` | `11` | Mouse button id for the F2 loop |
| `MACRO_NAME_F2` | `F2Loop` | Name of the F2 G HUB macro to play/abort |
| `TOGGLE_BUTTON_F3` | `10` | Mouse button id for the F3 loop |
| `MACRO_NAME_F3` | `F3LOOP` | Name of the F3 G HUB macro to play/abort |
| `DEBOUNCE_MS` | `150` | Minimum interval between two toggles of the same button |
| `SWITCH_DELAY_MS` | `30` | Short delay after aborting the other loop before starting the new one |

### Signal keys

The default signal keys are `F13` (start) and `F14` (stop). If they conflict with another application, change them in both places:

- `lua/GHubMacroSound.lua`: `sendSignal("f13")` / `sendSignal("f14")`
- `src/Program.cs`: `VkF13` / `VkF14`

### Sounds

Replace `src/Sounds/start.wav` and `src/Sounds/stop.wav` with your own short WAV files, then rebuild. The executable looks for `start.wav` and `stop.wav` next to itself.

## Build

```powershell
cd src
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o publish
```

The output folder contains `GHubMacroSound.exe` and the two WAV files. Keep them together.

## Troubleshooting

### The tray icon is not visible

Windows 11 hides new tray icons in the overflow area by default. Click `^` near the clock, or open **Settings → Personalization → Taskbar → Other system tray icons** and enable **GHub Macro Sound**.

### No sound

1. Right-click the tray icon and test both tones.
2. Check the Windows volume and the default playback device.
3. Check `GHubMacroSound.log` next to the executable.
   - `WM_HOTKEY id=1` / `id=2` means the G HUB script successfully sent the signal.
   - `PlaySound ... ok=True` means Windows accepted the WAV playback request.
4. If the log has no `WM_HOTKEY` lines, make sure the updated Lua script is saved and active in G HUB.

### The macro only runs once

Check both G HUB macros:

- Repeat type must be **Toggle**.
- Neither macro may be bound to a button.
- Macro names must match `MACRO_NAME_F2` / `MACRO_NAME_F3` in the Lua script (`F2Loop` and `F3LOOP` by default).

### Hotkey registration failed

Another application may already be using `F13` or `F14`. Change the signal keys as described in [Signal keys](#signal-keys), rebuild, and update the Lua script.

## Privacy and safety

- No keyboard hooks.
- No DLL injection.
- No synthetic keyboard or mouse input.
- No network communication.
- The only Windows APIs used are `RegisterHotKey` (to receive the signal keys) and `PlaySound` / `Beep` (to play the tones).
- A small local log file, `GHubMacroSound.log`, is written next to the executable for troubleshooting.

## Version history

| Version | Notes | Download |
| --- | --- | --- |
| [v1.1.0](https://github.com/yiayiz/GHub-Macro-Sound/releases/tag/v1.1.0) (latest) | Dual-loop support: F2Loop (G11) and F3LOOP (G10) toggles, shared start/stop tones, automatic switch between loops | [GHubMacroSound.exe](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.1.0/GHubMacroSound.exe) · [start.wav](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.1.0/start.wav) · [stop.wav](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.1.0/stop.wav) |
| Legacy (pre-rename) | `G11Beep.exe`, the build before the rename to GHub-Macro-Sound; same features, window and tray text still says G11Beep | [G11Beep.exe](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.0.0/G11Beep.exe) |
| [v1.0.0](https://github.com/yiayiz/GHub-Macro-Sound/releases/tag/v1.0.0) | First public release: tray utility + G HUB Lua script, plays start/stop tones when a macro loop is toggled | [GHubMacroSound.exe](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.0.0/GHubMacroSound.exe) · [start.wav](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.0.0/start.wav) · [stop.wav](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.0.0/stop.wav) |

## License

MIT License. See [LICENSE](LICENSE).
