namespace Lure.Core;

internal sealed class GlobalHotkeyManager : NativeWindow, IDisposable
{
    private int _nextId = 1;
    private readonly Dictionary<int, Action> _handlers = new();

    public GlobalHotkeyManager()
    {
        CreateHandle(new CreateParams());
    }

    public int Register(Keys key, Keys modifiers, Action callback)
    {
        int id = _nextId++;
        uint mod = ConvertModifiers(modifiers);
        if (!NativeMethods.RegisterHotKey(Handle, id, mod, (uint)key))
        {
            throw new InvalidOperationException($"Failed to register hotkey {FormatHotkey(modifiers, key)}. It may be in use by another program.");
        }
        _handlers[id] = callback;
        return id;
    }

    public void Unregister(int id)
    {
        if (_handlers.Remove(id))
        {
            NativeMethods.UnregisterHotKey(Handle, id);
        }
    }

    public void UnregisterAll()
    {
        foreach (var id in _handlers.Keys)
        {
            NativeMethods.UnregisterHotKey(Handle, id);
        }
        _handlers.Clear();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == NativeMethods.WM_HOTKEY && _handlers.TryGetValue((int)m.WParam, out var callback))
        {
            callback.Invoke();
        }
        base.WndProc(ref m);
    }

    private static uint ConvertModifiers(Keys modifiers)
    {
        uint mod = NativeMethods.MOD_NONE;
        if (modifiers.HasFlag(Keys.Alt)) mod |= NativeMethods.MOD_ALT;
        if (modifiers.HasFlag(Keys.Control)) mod |= NativeMethods.MOD_CONTROL;
        if (modifiers.HasFlag(Keys.Shift)) mod |= NativeMethods.MOD_SHIFT;
        return mod;
    }

    private static string FormatHotkey(Keys modifiers, Keys key)
    {
        var parts = new List<string>();
        if (modifiers.HasFlag(Keys.Control)) parts.Add("Ctrl");
        if (modifiers.HasFlag(Keys.Alt)) parts.Add("Alt");
        if (modifiers.HasFlag(Keys.Shift)) parts.Add("Shift");
        parts.Add(key.ToString());
        return string.Join("+", parts);
    }

    public void Dispose()
    {
        UnregisterAll();
        DestroyHandle();
    }
}
