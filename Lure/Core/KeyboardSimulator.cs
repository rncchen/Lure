using System.Runtime.InteropServices;

namespace Lure.Core;

internal static class KeyboardSimulator
{
    private static readonly int InputSize = Marshal.SizeOf<NativeMethods.INPUT>();

    // Space 掃描碼 = 0x39
    private static readonly ushort SpaceScanCode =
        (ushort)NativeMethods.MapVirtualKey(NativeMethods.VK_SPACE, NativeMethods.MAPVK_VK_TO_VSC);

    public static void KeyDown()
    {
        var input = new NativeMethods.INPUT
        {
            Type = NativeMethods.INPUT_KEYBOARD,
            Union = new NativeMethods.INPUTUNION
            {
                Keyboard = new NativeMethods.KEYBDINPUT
                {
                    Vk = 0, // 純掃描碼模式，遊戲相容性最好
                    Scan = SpaceScanCode,
                    Flags = NativeMethods.KEYEVENTF_SCANCODE
                }
            }
        };
        NativeMethods.SendInput(1, [input], InputSize);
    }

    public static void KeyUp()
    {
        var input = new NativeMethods.INPUT
        {
            Type = NativeMethods.INPUT_KEYBOARD,
            Union = new NativeMethods.INPUTUNION
            {
                Keyboard = new NativeMethods.KEYBDINPUT
                {
                    Vk = 0,
                    Scan = SpaceScanCode,
                    Flags = NativeMethods.KEYEVENTF_SCANCODE | NativeMethods.KEYEVENTF_KEYUP
                }
            }
        };
        NativeMethods.SendInput(1, [input], InputSize);
    }

    public static void MouseLeftDown() => SendMouse(NativeMethods.MOUSEEVENTF_LEFTDOWN);
    public static void MouseLeftUp() => SendMouse(NativeMethods.MOUSEEVENTF_LEFTUP);
    public static void MouseRightDown() => SendMouse(NativeMethods.MOUSEEVENTF_RIGHTDOWN);
    public static void MouseRightUp() => SendMouse(NativeMethods.MOUSEEVENTF_RIGHTUP);

    private static void SendMouse(uint flags)
    {
        var input = new NativeMethods.INPUT
        {
            Type = NativeMethods.INPUT_MOUSE,
            Union = new NativeMethods.INPUTUNION
            {
                Mouse = new NativeMethods.MOUSEINPUT { Flags = flags }
            }
        };
        NativeMethods.SendInput(1, [input], InputSize);
    }
}
