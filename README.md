# GHub-Macro-Sound

**Language / 语言：** [English](#english) · [中文](#中文说明)

## English

A lightweight Windows tray utility that plays a short **start / stop tone** when a Logitech G HUB Lua script toggles a macro loop with a single mouse button.

It is designed for everyday desktop workflows where you want clear audible feedback for a toggled loop, without installing a keyboard-hook framework or running a background service.

## Features

- One mouse button toggles a G HUB macro loop on and off.
- Distinct tones: a higher **start** tone and a lower **stop** tone.
- Tray menu with test tones, start-with-Windows toggle, and exit.
- Custom WAV sounds can be replaced without changing the code.
- No keyboard hooks, no DLL injection, no synthetic input, no network access.
- Small single-file executable; all state stays local.

## How it works

```text
Mouse button pressed
  └─ G HUB Lua script toggles its running state
       ├─ Start: PlayMacro("F2Loop") + send F13
       │         └─ GHubMacroSound.exe receives F13 → plays start.wav
       └─ Stop:  AbortMacro()        + send F14
                 └─ GHubMacroSound.exe receives F14 → plays stop.wav
```

F13 and F14 are **internal signal keys** between the G HUB Lua script and the tray utility. The tray utility registers them with the Windows `RegisterHotKey` API and consumes them, so they are not passed to other applications.

The actual loop key (for example `F2`) is still produced by the G HUB macro. The tray utility only listens for the signal keys and plays audio.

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
└─ README.md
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

### 2. Prepare the G HUB macro

In G HUB, create a macro named `F2Loop`:

- Record the key you want to loop (for example `F2`).
- Set the repeat type to **Toggle**.
- **Do not bind this macro to any button.** The Lua script will start and stop it by name.

### 3. Add the Lua script

1. Open the G HUB profile you want to use.
2. Open the profile's Lua script editor and paste the contents of `lua/GHubMacroSound.lua`.
3. Save the script and make sure it is the active script for that profile.
4. Remove the original macro binding from the mouse button you want to use, so the Lua script can handle that button.

### 4. Confirm the button number

The script uses `TOGGLE_BUTTON = 11` by default. Mouse button numbers can vary between devices.

1. Uncomment this line in the Lua script:

   ```lua
   OutputLogMessage("event=%s arg=%s\n", event, arg)
   ```

2. Save the script.
3. Open the script editor's **Output** panel.
4. Press the mouse button once and read the `arg=...` value.
5. Set `TOGGLE_BUTTON` to that value, comment the log line again, and save.

### 5. Test

Press the mouse button once:

- The macro loop should start and you should hear the start tone.
- Press the same button again: the loop should stop and you should hear the stop tone.

## Configuration

### Lua script

| Setting | Default | Description |
|---|---|---|
| `TOGGLE_BUTTON` | `11` | Mouse button id reported by G HUB Lua |
| `MACRO_NAME` | `F2Loop` | Name of the G HUB macro to play/abort |
| `DEBOUNCE_MS` | `150` | Minimum interval between two toggles |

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

Check the G HUB macro:

- Repeat type must be **Toggle**.
- The macro must not be bound to a button.
- The macro name must match `MACRO_NAME` in the Lua script.

### Hotkey registration failed

Another application may already be using `F13` or `F14`. Change the signal keys as described in [Signal keys](#signal-keys), rebuild, and update the Lua script.

## Privacy and safety

- No keyboard hooks.
- No DLL injection.
- No synthetic keyboard or mouse input.
- No network communication.
- The only Windows APIs used are `RegisterHotKey` (to receive the signal keys) and `PlaySound` / `Beep` (to play the tones).
- A small local log file, `GHubMacroSound.log`, is written next to the executable for troubleshooting.

## License

MIT License. See [LICENSE](LICENSE).

---

## 中文说明

[↑ English](#english)

这是一个 Windows 托盘小工具，配合 Logitech G HUB 的 Lua 脚本使用：用同一个鼠标按键切换宏循环时，播放“滴/哒”提示音，方便确认当前是开启还是停止状态。

### 功能

- 单键切换 G HUB 宏循环；
- 开始时播放高音“滴”，停止时播放低音“哒”；
- 托盘菜单支持测试声音、开机启动、退出；
- 可以替换 `start.wav` / `stop.wav` 自定义提示音；
- 不安装键盘钩子、不注入 DLL、不模拟输入、不联网。

### 工作原理

G HUB Lua 脚本负责维护开关状态，并通过 `F13` / `F14` 两个内部信号键通知托盘程序：

- 开始循环 → 发送 `F13` → 托盘播放 `start.wav`；
- 停止循环 → 发送 `F14` → 托盘播放 `stop.wav`。

`F13` / `F14` 只是脚本和托盘程序之间的“暗号”，托盘程序会拦截它们，不会传给其他程序；实际循环按键仍由 G HUB 宏完成。

### 使用步骤

1. 运行 `GHubMacroSound.exe`，托盘出现图标；右键可以测试“滴/哒”。
2. 在 G HUB 里创建宏 `F2Loop`：录制要循环的按键，重复类型选“切换 / Toggle”，**不要绑定到任何按键**。
3. 在 G HUB 配置文件的 Lua 脚本编辑器里粘贴 `lua/GHubMacroSound.lua`，保存并激活。
4. 把鼠标按键原来的宏绑定移除，让 Lua 脚本接管。
5. 如果按键编号不是 11，取消脚本里 `OutputLogMessage` 的注释，按一下按键，在输出窗口确认 `arg` 值，再修改 `TOGGLE_BUTTON`。
6. 按一下按键：开始循环并听到“滴”；再按一下：停止循环并听到“哒”。

### 常见问题

- 托盘图标看不到：Windows 11 默认收在右下角 `^` 隐藏区，点开即可；也可以到“设置 → 个性化 → 任务栏 → 其他系统托盘图标”里打开。
- 没有声音：先右键托盘测试；再检查系统音量和默认输出设备；然后看 exe 旁边的 `GHubMacroSound.log`。
- 宏只执行一次：检查 `F2Loop` 的重复类型是不是“切换”，以及是否没有绑定到按键。
- 热键注册失败：`F13` / `F14` 被其他程序占用了，按 README 里的“Signal keys”修改后重新编译。

### 构建

```powershell
cd src
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o publish
```

输出目录里的 `GHubMacroSound.exe` 和两个 WAV 文件要放在一起。

### 许可证

MIT License，详见 [LICENSE](LICENSE)。
