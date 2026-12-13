using System;
using System.Runtime.InteropServices;

namespace Gibberish.Native
{
    /// <summary>
    /// Thin wrappers over user32. Keystrokes are injected with SendInput using virtual-key codes,
    /// so Ctrl+C / Ctrl+V / Ctrl+A work no matter which keyboard layout (Hebrew/English) is active.
    /// </summary>
    internal static class NativeMethods
    {
        internal const ushort VK_SHIFT = 0x10;
        internal const ushort VK_CONTROL = 0x11;
        internal const ushort VK_MENU = 0x12;   // Alt
        internal const ushort VK_LWIN = 0x5B;
        internal const ushort VK_RWIN = 0x5C;
        internal const ushort VK_A = 0x41;
        internal const ushort VK_C = 0x43;
        internal const ushort VK_V = 0x56;

        private const uint INPUT_KEYBOARD = 1;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const uint MAPVK_VK_TO_VSC = 0;

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public UIntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public UIntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        // The union must contain the largest member (MOUSEINPUT) or the struct size is wrong
        // and SendInput silently fails on 64-bit Windows.
        [StructLayout(LayoutKind.Explicit)]
        private struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public InputUnion u;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        private static extern uint MapVirtualKey(uint uCode, uint uMapType);

        /// <summary>Increases every time the clipboard content changes (system-wide).</summary>
        [DllImport("user32.dll")]
        internal static extern uint GetClipboardSequenceNumber();

        /// <summary>
        /// Physical key state. Unlike Control.ModifierKeys / GetKeyState this is correct on any thread,
        /// not only on a thread that owns a message queue.
        /// </summary>
        internal static bool IsKeyDown(int virtualKey)
        {
            return (GetAsyncKeyState(virtualKey) & 0x8000) != 0;
        }

        /// <summary>Sends Ctrl+<paramref name="key"/> as one atomic batch.</summary>
        internal static bool SendCtrlCombo(ushort key)
        {
            INPUT[] inputs =
            {
                CreateKey(VK_CONTROL, false),
                CreateKey(key, false),
                CreateKey(key, true),
                CreateKey(VK_CONTROL, true)
            };
            return SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT))) == inputs.Length;
        }

        private static INPUT CreateKey(ushort virtualKey, bool keyUp)
        {
            var input = new INPUT { type = INPUT_KEYBOARD };
            input.u.ki = new KEYBDINPUT
            {
                wVk = virtualKey,
                wScan = (ushort)MapVirtualKey(virtualKey, MAPVK_VK_TO_VSC),
                dwFlags = keyUp ? KEYEVENTF_KEYUP : 0
            };
            return input;
        }
    }
}
