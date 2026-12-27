using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace GHubMacroSound;

internal static class Program
{
    private const string MutexName = "GHubMacroSound_SingleInstance";

    internal static void Log(string message)
    {
        try
        {
            File.AppendAllText(
                Path.Combine(AppContext.BaseDirectory, "GHubMacroSound.log"),
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {message}{Environment.NewLine}");
        }
        catch
        {
            // Logging must never break the tray application.
        }
    }

    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Length > 0 && (args[0] == "--test-start" || args[0] == "--test-stop"))
        {
            if (args[0] == "--test-start")
            {
                TonePlayer.Play("start", 1000, 260);
            }
            else
            {
                TonePlayer.Play("stop", 500, 220);
            }

            return;
        }

        using var mutex = new Mutex(true, MutexName, out bool createdNew);
        if (!createdNew)
        {
            MessageBox.Show(
                "GHub Macro Sound is already running.",
                "GHub Macro Sound",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var trayIcon = new NotifyIcon
        {
            Icon = LoadTrayIcon(),
            Text = "GHub Macro Sound",
            Visible = true
        };

        var form = new TrayForm();
        form.AttachTrayIcon(trayIcon);
        Application.Run(form);
    }

    private static Icon LoadTrayIcon()
    {
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream("GHubMacroSound.icon.ico");
        return stream != null ? new Icon(stream) : SystemIcons.Application;
    }
}

internal static class TonePlayer
{
    private const uint SndAsync = 0x0001;
    private const uint SndNoDefault = 0x0002;
    private const uint SndFilename = 0x00020000;

    [DllImport("winmm.dll", SetLastError = true)]
    private static extern bool PlaySound(string pszSound, IntPtr hmod, uint fdwSound);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool Beep(uint dwFreq, uint dwDuration);

    public static void Play(string name, int fallbackFrequency, int fallbackDuration)
    {
        var path = Path.Combine(AppContext.BaseDirectory, name + ".wav");
        if (!File.Exists(path))
        {
            path = Path.Combine(AppContext.BaseDirectory, "Sounds", name + ".wav");
        }

        var played = false;

        if (File.Exists(path))
        {
            played = PlaySound(path, IntPtr.Zero, SndFilename | SndAsync | SndNoDefault);
            Program.Log($"PlaySound {path} ok={played} err={Marshal.GetLastWin32Error()}");
        }
        else
        {
            Program.Log("Missing wav: " + path);
        }

        if (!played)
        {
            var beeped = Beep((uint)fallbackFrequency, (uint)fallbackDuration);
            Program.Log($"Beep ok={beeped} err={Marshal.GetLastWin32Error()}");
        }
    }
}

internal sealed class TrayForm : Form
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunValueName = "GHubMacroSound";

    private NotifyIcon? _trayIcon;
    private HotkeyWindow? _hotkeyWindow;
    private readonly ToolStripMenuItem _startupItem;
    private readonly ContextMenuStrip _menu;
    private readonly string _exePath = Application.ExecutablePath;

    public TrayForm()
    {
        ShowInTaskbar = false;
        WindowState = FormWindowState.Minimized;
        FormBorderStyle = FormBorderStyle.None;
        Opacity = 0;
        Size = new Size(1, 1);
        StartPosition = FormStartPosition.Manual;
        Location = new Point(-32000, -32000);
        Text = "GHub Macro Sound";

        _menu = new ContextMenuStrip();

        var testStart = new ToolStripMenuItem("Test: start tone");
        testStart.Click += (_, _) => PlayStart();

        var testStop = new ToolStripMenuItem("Test: stop tone");
        testStop.Click += (_, _) => PlayStop();

        _startupItem = new ToolStripMenuItem("Start with Windows");
        _startupItem.Click += (_, _) => ToggleStartup();

        var exitItem = new ToolStripMenuItem("Exit");
        exitItem.Click += (_, _) => Close();

        _menu.Items.Add(testStart);
        _menu.Items.Add(testStop);
        _menu.Items.Add(new ToolStripSeparator());
        _menu.Items.Add(_startupItem);
        _menu.Items.Add(new ToolStripSeparator());
        _menu.Items.Add(exitItem);

        UpdateStartupChecked();

        Shown += OnShown;
    }

    public void AttachTrayIcon(NotifyIcon trayIcon)
    {
        _trayIcon = trayIcon;
        _trayIcon.ContextMenuStrip = _menu;
        _trayIcon.DoubleClick += (_, _) => PlayStart();
    }

    private void OnShown(object? sender, EventArgs e)
    {
        _hotkeyWindow = new HotkeyWindow(PlayStart, PlayStop);
        var registered = _hotkeyWindow.Register();
        Program.Log("Hotkeys registered=" + registered);

        if (registered)
        {
            _trayIcon?.ShowBalloonTip(
                2500,
                "GHub Macro Sound",
                "Running: F13 = start tone / F14 = stop tone",
                ToolTipIcon.Info);
        }
        else
        {
            _trayIcon?.ShowBalloonTip(
                4000,
                "GHub Macro Sound",
                "Hotkey registration failed: F13/F14 may be in use by another application.",
                ToolTipIcon.Warning);
        }
    }

    private void PlayStart()
    {
        TonePlayer.Play("start", 1000, 260);
    }

    private void PlayStop()
    {
        TonePlayer.Play("stop", 500, 220);
    }

    private bool IsStartupEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false);
        var value = key?.GetValue(RunValueName) as string;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return string.Equals(value.Trim().Trim('"'), _exePath, StringComparison.OrdinalIgnoreCase);
    }

    private void ToggleStartup()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true)
                ?? Registry.CurrentUser.CreateSubKey(RunKeyPath);

            if (IsStartupEnabled())
            {
                key.DeleteValue(RunValueName, false);
            }
            else
            {
                key.SetValue(RunValueName, $"\"{_exePath}\"");
            }

            UpdateStartupChecked();
        }
        catch (Exception ex)
        {
            _trayIcon?.ShowBalloonTip(
                3000,
                "GHub Macro Sound",
                "Could not update startup setting: " + ex.Message,
                ToolTipIcon.Error);
        }
    }

    private void UpdateStartupChecked()
    {
        _startupItem.Checked = IsStartupEnabled();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _hotkeyWindow?.Dispose();
        if (_trayIcon != null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
        }

        base.OnFormClosing(e);
    }
}

internal sealed class HotkeyWindow : NativeWindow, IDisposable
{
    private const int WmHotkey = 0x0312;
    private const uint ModNoRepeat = 0x4000;
    private const uint VkF13 = 0x7C;
    private const uint VkF14 = 0x7D;
    private const int StartId = 1;
    private const int StopId = 2;

    private readonly Action _onStart;
    private readonly Action _onStop;
    private bool _startRegistered;
    private bool _stopRegistered;
    private bool _disposed;

    public HotkeyWindow(Action onStart, Action onStop)
    {
        _onStart = onStart;
        _onStop = onStop;
        CreateHandle(new CreateParams());
    }

    public bool Register()
    {
        _startRegistered = RegisterHotKey(Handle, StartId, ModNoRepeat, VkF13);
        _stopRegistered = RegisterHotKey(Handle, StopId, ModNoRepeat, VkF14);
        return _startRegistered && _stopRegistered;
    }

    public bool IsRegistered => _startRegistered && _stopRegistered;

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmHotkey)
        {
            var id = m.WParam.ToInt32();
            Program.Log("WM_HOTKEY id=" + id);
            if (id == StartId)
            {
                _onStart();
            }
            else if (id == StopId)
            {
                _onStop();
            }

            return;
        }

        base.WndProc(ref m);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_startRegistered)
        {
            UnregisterHotKey(Handle, StartId);
            _startRegistered = false;
        }

        if (_stopRegistered)
        {
            UnregisterHotKey(Handle, StopId);
            _stopRegistered = false;
        }

        DestroyHandle();
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
