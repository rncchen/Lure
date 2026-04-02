namespace Lure.Models;

internal sealed class AppSettings
{
    public HotkeyBinding CycleHotkey { get; set; } = new(Keys.F1, Keys.None);
    public HotkeyBinding HoldHotkey { get; set; } = new(Keys.F2, Keys.None);
    public HotkeyBinding StopHotkey { get; set; } = new(Keys.F3, Keys.None);
    public int HoldDurationMs { get; set; } = 1500;
    public int ReleaseDurationMs { get; set; } = 500;
    public bool HoldRightClick { get; set; }
    public InputMode Mode { get; set; } = InputMode.MouseLeft;
}

internal enum InputMode
{
    MouseLeft,
    KeyboardSpace
}
