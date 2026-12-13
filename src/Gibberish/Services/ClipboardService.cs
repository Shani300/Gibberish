using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Gibberish.Models;
using Gibberish.Native;
using Gibberish.Services.Abstractions;

namespace Gibberish.Services
{
    /// <summary>
    /// Clipboard access through the plain Win32 API: every wait is short and bounded, and no
    /// COM / OLE retry loops are involved. Only the common formats are preserved (text, rich text,
    /// HTML, images, copied files) - private or delay-rendered formats are left out on purpose,
    /// because asking another program to render them can stall.
    /// </summary>
    internal sealed class ClipboardService : IClipboardService
    {
        private const int OpenAttempts = 20;
        private const int OpenDelayMs = 10;
        private const long MaxFormatBytes = 256L * 1024 * 1024;

        private static readonly byte[] ExcludeMarker = { 1, 0, 0, 0 };

        private readonly IntPtr _owner;
        private readonly HashSet<uint> _preservedFormats;
        private readonly uint _excludeFromMonitoringFormat;

        /// <param name="ownerWindow">Handle of a window on the UI thread that may own the clipboard.</param>
        public ClipboardService(IntPtr ownerWindow)
        {
            if (ownerWindow == IntPtr.Zero) throw new ArgumentException("A clipboard owner window is required.", nameof(ownerWindow));
            _owner = ownerWindow;

            _preservedFormats = new HashSet<uint>
            {
                ClipboardNative.CF_UNICODETEXT,   // the ANSI/OEM variants are generated from it by Windows
                ClipboardNative.CF_DIB,
                ClipboardNative.CF_DIBV5,
                ClipboardNative.CF_HDROP,
                ClipboardNative.RegisterClipboardFormat("HTML Format"),
                ClipboardNative.RegisterClipboardFormat("Rich Text Format"),
                ClipboardNative.RegisterClipboardFormat("PNG"),
                ClipboardNative.RegisterClipboardFormat("Preferred DropEffect")   // copy vs. cut for files
            };
            _excludeFromMonitoringFormat = ClipboardNative.RegisterClipboardFormat("ExcludeClipboardContentFromMonitorProcessing");
        }

        public ClipboardSnapshot Capture()
        {
            if (!TryOpen()) return new ClipboardSnapshot(ClipboardSnapshotState.Unavailable, null);
            try
            {
                var entries = new List<ClipboardEntry>();
                uint format = 0;
                while ((format = ClipboardNative.EnumClipboardFormats(format)) != 0)
                {
                    if (!_preservedFormats.Contains(format)) continue;
                    byte[] bytes = ReadFormat(format);
                    if (bytes != null) entries.Add(new ClipboardEntry(format, bytes));
                }

                return entries.Count == 0
                    ? new ClipboardSnapshot(ClipboardSnapshotState.Empty, null)
                    : new ClipboardSnapshot(ClipboardSnapshotState.Captured, entries);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Clipboard capture failed: " + ex.Message);
                return new ClipboardSnapshot(ClipboardSnapshotState.Unavailable, null);
            }
            finally
            {
                ClipboardNative.CloseClipboard();
            }
        }

        public void Restore(ClipboardSnapshot snapshot)
        {
            if (snapshot == null || snapshot.State == ClipboardSnapshotState.Unavailable) return;
            if (!TryOpen()) return;
            try
            {
                if (!ClipboardNative.EmptyClipboard()) return;
                if (snapshot.State != ClipboardSnapshotState.Captured) return;

                foreach (ClipboardEntry entry in snapshot.Entries)
                    SetData(entry.Format, entry.Data);

                // Putting the user's own data back must not create a duplicate in clipboard history.
                SetData(_excludeFromMonitoringFormat, ExcludeMarker);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Clipboard restore failed: " + ex.Message);
            }
            finally
            {
                ClipboardNative.CloseClipboard();
            }
        }

        public string ReadText()
        {
            if (!TryOpen()) throw new TimeoutException("The clipboard stayed locked by another program.");
            try
            {
                IntPtr handle = ClipboardNative.GetClipboardData(ClipboardNative.CF_UNICODETEXT);
                if (handle == IntPtr.Zero) return null;

                IntPtr pointer = ClipboardNative.GlobalLock(handle);
                if (pointer == IntPtr.Zero) return null;
                try
                {
                    return Marshal.PtrToStringUni(pointer);
                }
                finally
                {
                    ClipboardNative.GlobalUnlock(handle);
                }
            }
            finally
            {
                ClipboardNative.CloseClipboard();
            }
        }

        public void WriteTemporaryText(string text)
        {
            byte[] bytes = Encoding.Unicode.GetBytes(text + "\0");
            if (!TryOpen()) throw new TimeoutException("The clipboard stayed locked by another program.");
            try
            {
                if (!ClipboardNative.EmptyClipboard()) throw new InvalidOperationException("Could not take over the clipboard.");
                if (!SetData(ClipboardNative.CF_UNICODETEXT, bytes)) throw new InvalidOperationException("Could not write to the clipboard.");

                // Keep the temporary text out of Windows clipboard history / cloud clipboard.
                SetData(_excludeFromMonitoringFormat, ExcludeMarker);
            }
            finally
            {
                ClipboardNative.CloseClipboard();
            }
        }

        // ------------------------------------------------------------------ helpers

        /// <summary>Opens the clipboard, retrying for at most about 200 ms.</summary>
        private bool TryOpen()
        {
            for (int attempt = 0; attempt < OpenAttempts; attempt++)
            {
                if (ClipboardNative.OpenClipboard(_owner)) return true;
                Thread.Sleep(OpenDelayMs);
            }
            return false;
        }

        private static byte[] ReadFormat(uint format)
        {
            IntPtr handle = ClipboardNative.GetClipboardData(format);
            if (handle == IntPtr.Zero) return null;

            ulong size = ClipboardNative.GlobalSize(handle).ToUInt64();
            if (size == 0 || size > MaxFormatBytes) return null;   // 0 = not a memory block

            IntPtr pointer = ClipboardNative.GlobalLock(handle);
            if (pointer == IntPtr.Zero) return null;
            try
            {
                var bytes = new byte[(int)size];
                Marshal.Copy(pointer, bytes, 0, bytes.Length);
                return bytes;
            }
            finally
            {
                ClipboardNative.GlobalUnlock(handle);
            }
        }

        private static bool SetData(uint format, byte[] bytes)
        {
            IntPtr memory = ClipboardNative.GlobalAlloc(ClipboardNative.GMEM_MOVEABLE, new UIntPtr((uint)bytes.Length));
            if (memory == IntPtr.Zero) return false;

            IntPtr pointer = ClipboardNative.GlobalLock(memory);
            if (pointer == IntPtr.Zero)
            {
                ClipboardNative.GlobalFree(memory);
                return false;
            }
            Marshal.Copy(bytes, 0, pointer, bytes.Length);
            ClipboardNative.GlobalUnlock(memory);

            if (ClipboardNative.SetClipboardData(format, memory) == IntPtr.Zero)
            {
                ClipboardNative.GlobalFree(memory);   // on success the system owns the memory
                return false;
            }
            return true;
        }
    }
}
