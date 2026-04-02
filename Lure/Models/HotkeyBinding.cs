using System.Text.Json.Serialization;

namespace Lure.Models;

internal sealed class HotkeyBinding
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Keys Key { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Keys Modifiers { get; set; }

    public HotkeyBinding() { }

    public HotkeyBinding(Keys key, Keys modifiers)
    {
        Key = key;
        Modifiers = modifiers;
    }

    public override string ToString()
    {
        var parts = new List<string>();
        if (Modifiers.HasFlag(Keys.Control)) parts.Add("Ctrl");
        if (Modifiers.HasFlag(Keys.Alt)) parts.Add("Alt");
        if (Modifiers.HasFlag(Keys.Shift)) parts.Add("Shift");
        parts.Add(Key.ToString());
        return string.Join("+", parts);
    }
}
