namespace Lure.UI;

internal sealed class HotkeyTextBox : TextBox
{
    public Keys HotkeyKey { get; private set; } = Keys.None;
    public Keys HotkeyModifiers { get; private set; } = Keys.None;

    public HotkeyTextBox()
    {
        ReadOnly = true;
        BackColor = SystemColors.Window;
        TextAlign = HorizontalAlignment.Center;
    }

    public void SetHotkey(Keys key, Keys modifiers)
    {
        HotkeyKey = key;
        HotkeyModifiers = modifiers;
        Text = FormatHotkey(modifiers, key);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        e.SuppressKeyPress = true;

        // 不單獨接受修飾鍵
        if (e.KeyCode is Keys.ControlKey or Keys.ShiftKey or Keys.Menu)
            return;

        // Escape 清除
        if (e.KeyCode == Keys.Escape)
        {
            HotkeyKey = Keys.None;
            HotkeyModifiers = Keys.None;
            Text = "";
            return;
        }

        HotkeyKey = e.KeyCode;
        HotkeyModifiers = e.Modifiers;
        Text = FormatHotkey(e.Modifiers, e.KeyCode);
    }

    private static string FormatHotkey(Keys modifiers, Keys key)
    {
        if (key == Keys.None) return "";
        var parts = new List<string>();
        if (modifiers.HasFlag(Keys.Control)) parts.Add("Ctrl");
        if (modifiers.HasFlag(Keys.Alt)) parts.Add("Alt");
        if (modifiers.HasFlag(Keys.Shift)) parts.Add("Shift");
        parts.Add(key.ToString());
        return string.Join("+", parts);
    }
}
