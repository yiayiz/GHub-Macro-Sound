# GHub-Macro-Sound

[![release](https://img.shields.io/github/v/release/yiayiz/GHub-Macro-Sound?label=release&sort=semver)](https://github.com/yiayiz/GHub-Macro-Sound/releases) [![license](https://img.shields.io/github/license/yiayiz/GHub-Macro-Sound?label=license)](LICENSE) [![downloads](https://img.shields.io/github/downloads/yiayiz/GHub-Macro-Sound/total?label=downloads)](https://github.com/yiayiz/GHub-Macro-Sound/releases) ![platform](https://img.shields.io/badge/platform-Windows-blue) ![language](https://img.shields.io/badge/language-C%23%2087.1%25%20%7C%20Lua%2012.9%25-blue) [![code size](https://img.shields.io/github/languages/code-size/yiayiz/GHub-Macro-Sound?label=code%20size)](https://github.com/yiayiz/GHub-Macro-Sound) [![last commit](https://img.shields.io/github/last-commit/yiayiz/GHub-Macro-Sound?label=last%20commit)](https://github.com/yiayiz/GHub-Macro-Sound/commits/main)

**中文** | [English](README.md)

这是一个 Windows 托盘小工具，配合 Logitech G HUB 的 Lua 脚本使用：用鼠标按键切换宏循环时，播放“滴/哒”提示音，方便确认当前是开启还是停止状态。

它面向日常桌面使用场景：只需要在切换循环时得到清晰的声音反馈，不需要安装键盘钩子框架，也不需要常驻后台服务。

## 功能

- 两个鼠标按键分别切换两个 G HUB 宏循环（`F2Loop` 和 `F3LOOP`）；
- 同一时间只运行一个循环：按另一个循环的按键时，会静默停止当前循环，并用“滴”声启动新循环；
- 开始时播放高音“滴”，停止时播放低音“哒”；两个循环共用同一套声音；
- 托盘菜单支持测试声音、开机启动、退出；
- 可以替换 `start.wav` / `stop.wav` 自定义提示音；
- 不安装键盘钩子、不注入 DLL、不模拟输入、不联网；
- 单文件小程序，所有状态都保存在本地。

## 工作原理

```text
F2 按键（G11）──> 切换 F2Loop  ──> F13（开始）/ F14（停止）
F3 按键（G10）──> 切换 F3LOOP ──> F13（开始）/ F14（停止）
```

`F13` / `F14` 只是脚本和托盘程序之间的**内部信号键**。托盘程序用 Windows 的 `RegisterHotKey` 注册并拦截它们，不会传给其他程序；实际循环按键（例如 `F2`、`F3`）仍由 G HUB 宏完成，托盘程序只负责监听信号键并播放声音。

## 仓库结构

```text
GHub-Macro-Sound/
├─ lua/
│  └─ GHubMacroSound.lua      # 粘贴到 G HUB 配置文件的 Lua 编辑器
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
└─ README.zh-CN.md        中文说明
```

## 环境要求

- Windows 10 或 Windows 11
- Logitech G HUB
- 运行预编译 exe 需要 .NET 8 Desktop Runtime；从源码构建需要 .NET 8 SDK

## 快速开始

### 1. 运行托盘程序

编译（见[构建](#构建)）或直接使用发布好的 `GHubMacroSound.exe`。

双击 `GHubMacroSound.exe`，通知区域会出现托盘图标。Windows 11 默认把它收在隐藏图标区（`^`）里，可以拖到任务栏上让它一直显示。

右键托盘图标可以使用：

- **Test: start tone** — 播放高音“滴”；
- **Test: stop tone** — 播放低音“哒”；
- **Start with Windows** — 为当前用户添加 / 移除开机启动；
- **Exit** — 退出程序。

### 2. 准备 G HUB 宏

在 G HUB 里创建两个宏：`F2Loop` 和 `F3LOOP`。

- 分别录制要循环的按键（`F2Loop` 录 `F2`，`F3LOOP` 录 `F3`）；
- 两个宏的重复类型都选 **Toggle（切换）**；
- **不要把这些宏绑定到任何按键**，Lua 脚本会按名字启动和停止它们。

### 3. 添加 Lua 脚本

1. 打开要使用的 G HUB 配置文件；
2. 打开该配置文件的 Lua 脚本编辑器，粘贴 `lua/GHubMacroSound.lua` 的内容；
3. 保存脚本，并确认它是该配置文件当前激活的脚本；
4. 移除这两个鼠标按键上原来的宏绑定，让 Lua 脚本接管它们。

### 4. 确认按键编号

脚本默认按 G604 配置：

- `TOGGLE_BUTTON_F2 = 11` —— G11（侧面上方按键）
- `TOGGLE_BUTTON_F3 = 10` —— G10（侧面下方按键）

不同设备的鼠标按键编号可能不同。

1. 取消脚本里这一行的注释：

   ```lua
   OutputLogMessage("event=%s arg=%s\n", event, arg)
   ```

2. 保存脚本；
3. 打开脚本编辑器的 **Output** 面板；
4. 分别按一下两个鼠标按键，读取各自的 `arg=...` 值；
5. 把 `TOGGLE_BUTTON_F2` / `TOGGLE_BUTTON_F3` 改成对应值，重新注释掉日志行并保存。

### 5. 测试

按一下 F2 按键：

- `F2Loop` 循环开始，应该听到“滴”；
- 再按一下：循环停止，应该听到“哒”。

按一下 F3 按键：

- `F3LOOP` 循环开始，应该听到“滴”；
- 再按一下：循环停止，应该听到“哒”。

如果一个循环正在运行，按另一个循环的按键：旧循环会静默停止，新循环用“滴”声启动。

## 配置

### Lua 脚本

| 设置 | 默认值 | 说明 |
|---|---|---|
| `TOGGLE_BUTTON_F2` | `11` | F2 循环的鼠标按键编号 |
| `MACRO_NAME_F2` | `F2Loop` | F2 循环对应的 G HUB 宏名称 |
| `TOGGLE_BUTTON_F3` | `10` | F3 循环的鼠标按键编号 |
| `MACRO_NAME_F3` | `F3LOOP` | F3 循环对应的 G HUB 宏名称 |
| `DEBOUNCE_MS` | `150` | 同一个按键两次切换之间的最小间隔（毫秒） |
| `SWITCH_DELAY_MS` | `30` | 中止另一个循环后、启动新循环前的短暂延迟（毫秒） |

### 信号键

默认信号键是 `F13`（开始）和 `F14`（停止）。如果和其他程序冲突，需要同时修改两处：

- `lua/GHubMacroSound.lua`：`sendSignal("f13")` / `sendSignal("f14")`
- `src/Program.cs`：`VkF13` / `VkF14`

### 声音

把 `src/Sounds/start.wav` 和 `src/Sounds/stop.wav` 换成自己的短 WAV 文件后重新编译。程序会在自身所在目录查找 `start.wav` 和 `stop.wav`。

## 构建

```powershell
cd src
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o publish
```

输出目录里有 `GHubMacroSound.exe` 和两个 WAV 文件，需要放在一起。

## 常见问题

### 托盘图标看不到

Windows 11 默认把新托盘图标收在隐藏区。点击时钟旁边的 `^`，或打开 **设置 → 个性化 → 任务栏 → 其他系统托盘图标**，启用 **GHub Macro Sound**。

### 没有声音

1. 右键托盘图标，测试两个提示音；
2. 检查 Windows 音量和默认播放设备；
3. 查看 exe 旁边的 `GHubMacroSound.log`：
   - `WM_HOTKEY id=1` / `id=2` 表示 G HUB 脚本成功发出了信号；
   - `PlaySound ... ok=True` 表示 Windows 接受了 WAV 播放请求；
4. 如果日志里没有 `WM_HOTKEY`，确认更新后的 Lua 脚本已在 G HUB 中保存并激活。

### 宏只执行一次

检查两个 G HUB 宏：

- 重复类型都必须是 **Toggle（切换）**；
- 两个宏都不能绑定到任何按键；
- 宏名称必须和 Lua 脚本里的 `MACRO_NAME_F2` / `MACRO_NAME_F3` 一致（默认 `F2Loop` 和 `F3LOOP`）。

### 热键注册失败

可能有其他程序占用了 `F13` 或 `F14`。按[信号键](#信号键)修改后重新编译，并同步更新 Lua 脚本。

## 隐私与安全

- 不安装键盘钩子；
- 不注入 DLL；
- 不模拟键盘或鼠标输入；
- 不进行任何网络通信；
- 只使用 `RegisterHotKey`（接收信号键）和 `PlaySound` / `Beep`（播放提示音）两个 Windows API；
- 会在 exe 旁边写一个小的本地日志 `GHubMacroSound.log`，用于排查问题。

## 版本历史

| 版本 | 说明 | 下载 |
| --- | --- | --- |
| [v1.1.0](https://github.com/yiayiz/GHub-Macro-Sound/releases/tag/v1.1.0)（最新） | 双循环支持：F2Loop（G11）和 F3LOOP（G10）切换，共用“滴/哒”提示音，两个循环可自动切换 | [GHubMacroSound.exe](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.1.0/GHubMacroSound.exe) · [start.wav](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.1.0/start.wav) · [stop.wav](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.1.0/stop.wav) |
| 旧版（改名前） | 改名为 GHub-Macro-Sound 之前的 `G11Beep.exe`，功能相同，界面文字仍为 G11Beep | [G11Beep.exe](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.0.0/G11Beep.exe) |
| [v1.0.0](https://github.com/yiayiz/GHub-Macro-Sound/releases/tag/v1.0.0) | 首个公开版本：托盘程序 + G HUB Lua 脚本，单键切换宏循环时播放“滴/哒”提示音 | [GHubMacroSound.exe](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.0.0/GHubMacroSound.exe) · [start.wav](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.0.0/start.wav) · [stop.wav](https://github.com/yiayiz/GHub-Macro-Sound/releases/download/v1.0.0/stop.wav) |

## 许可证

MIT License，详见 [LICENSE](LICENSE)。
