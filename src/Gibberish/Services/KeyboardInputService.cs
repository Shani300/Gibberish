using Gibberish.Native;
using Gibberish.Services.Abstractions;

namespace Gibberish.Services
{
    /// <summary>Keyboard state and shortcut injection through the Win32 API.</summary>
    internal sealed class KeyboardInputService : IKeyboardInput
    {
        public bool IsAnyModifierDown()
        {
            return NativeMethods.IsKeyDown(NativeMethods.VK_CONTROL)
                || NativeMethods.IsKeyDown(NativeMethods.VK_SHIFT)
                || NativeMethods.IsKeyDown(NativeMethods.VK_MENU)
                || NativeMethods.IsKeyDown(NativeMethods.VK_LWIN)
                || NativeMethods.IsKeyDown(NativeMethods.VK_RWIN);
        }

        public bool SendSelectAll()
        {
            return NativeMethods.SendCtrlCombo(NativeMethods.VK_A);
        }

        public bool SendCopy()
        {
            return NativeMethods.SendCtrlCombo(NativeMethods.VK_C);
        }

        public bool SendPaste()
        {
            return NativeMethods.SendCtrlCombo(NativeMethods.VK_V);
        }
    }
}
