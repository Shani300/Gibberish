using System;
using System.Windows.Forms;

namespace Gibberish.Native
{
    /// <summary>
    /// An invisible message-only window that owns the clipboard while we write to it.
    /// (SetClipboardData fails when the clipboard has no owner window.)
    /// It must be created on the UI thread, which keeps pumping its messages.
    /// </summary>
    internal sealed class ClipboardOwnerWindow : NativeWindow, IDisposable
    {
        private const int HWND_MESSAGE = -3;

        public ClipboardOwnerWindow()
        {
            CreateHandle(new CreateParams { Parent = new IntPtr(HWND_MESSAGE) });
        }

        public void Dispose()
        {
            if (Handle != IntPtr.Zero) DestroyHandle();
        }
    }
}
