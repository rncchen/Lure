using Lure.Core;
using Lure.Models;
using Lure.Services;

namespace Lure.UI;

internal sealed class TrayApplicationContext : ApplicationContext
{
    private readonly NotifyIcon _trayIcon;
    private readonly GlobalHotkeyManager _hotkeyManager;
    private readonly ActionEngine _engine;
    private readonly SettingsService _settingsService;
    private AppSettings _settings;
    private SettingsForm? _settingsForm;

    public TrayApplicationContext()
    {
        _settingsService = new SettingsService();
        _settings = _settingsService.Load();
        _engine = new ActionEngine();
        _hotkeyManager = new GlobalHotkeyManager();

        var contextMenu = BuildContextMenu();

        _trayIcon = new NotifyIcon
        {
            Icon = CreateIcon(Color.Gray),
            Text = "Lure - Idle",
            Visible = true
        };

        _trayIcon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Right)
            {
                // 先搶前景，防止右鍵穿透到底下視窗
                NativeMethods.SetForegroundWindow(_hotkeyManager.Handle);
                contextMenu.Show(Cursor.Position);
            }
        };

        _engine.HoldRightClick = _settings.HoldRightClick;
        _engine.Mode = _settings.Mode;
        _engine.StateChanged += OnStateChanged;

        AppDomain.CurrentDomain.ProcessExit += (_, _) => _engine.Stop();

        RegisterAllHotkeys();
    }

    private ContextMenuStrip BuildContextMenu()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Settings", null, (_, _) => ShowSettings());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => ExitThread());
        return menu;
    }

    private void OnStateChanged(ActionEngine.EngineState state)
    {
        var (color, tooltip) = state switch
        {
            ActionEngine.EngineState.Cycling => (Color.LimeGreen, "Lure - Cycling"),
            ActionEngine.EngineState.Holding => (Color.DodgerBlue, "Lure - Holding"),
            _ => (Color.Gray, "Lure - Idle")
        };

        if (_trayIcon.Icon != null)
        {
            var oldIcon = _trayIcon.Icon;
            _trayIcon.Icon = CreateIcon(color);
            oldIcon.Dispose();
        }
        _trayIcon.Text = tooltip;
    }

    private void RegisterAllHotkeys()
    {
        _hotkeyManager.UnregisterAll();

        var errors = new List<string>();

        TryRegister(_settings.CycleHotkey, "Cycle",
            () => _engine.StartCycle(_settings.HoldDurationMs, _settings.ReleaseDurationMs), errors);
        TryRegister(_settings.HoldHotkey, "Hold",
            () => _engine.StartHold(), errors);
        TryRegister(_settings.StopHotkey, "Stop",
            () => _engine.Stop(), errors);

        if (errors.Count > 0)
        {
            MessageBox.Show(
                $"Failed to register hotkeys:\n{string.Join("\n", errors)}\n\nPlease change them in Settings.",
                "Lure", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void TryRegister(HotkeyBinding binding, string name, Action callback, List<string> errors)
    {
        try
        {
            _hotkeyManager.Register(binding.Key, binding.Modifiers, callback);
        }
        catch (InvalidOperationException)
        {
            errors.Add($"  {name} ({binding})");
        }
    }

    private void ShowSettings()
    {
        if (_settingsForm != null && !_settingsForm.IsDisposed)
        {
            _settingsForm.Activate();
            return;
        }

        _engine.Stop();
        _hotkeyManager.UnregisterAll();

        _settingsForm = new SettingsForm(_settings);
        if (_settingsForm.ShowDialog() == DialogResult.OK && _settingsForm.Result != null)
        {
            _settings = _settingsForm.Result;
            _engine.HoldRightClick = _settings.HoldRightClick;
            _engine.Mode = _settings.Mode;
            _settingsService.Save(_settings);
        }

        RegisterAllHotkeys();
        _settingsForm.Dispose();
        _settingsForm = null;
    }

    private static Icon CreateIcon(Color color)
    {
        var bitmap = new Bitmap(16, 16);
        using var g = Graphics.FromImage(bitmap);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var brush = new SolidBrush(color);
        g.FillEllipse(brush, 1, 1, 14, 14);
        using var pen = new Pen(Color.White, 1);
        g.DrawEllipse(pen, 1, 1, 14, 14);
        return Icon.FromHandle(bitmap.GetHicon());
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _engine.Stop();
            _hotkeyManager.Dispose();
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
        }
        base.Dispose(disposing);
    }
}
