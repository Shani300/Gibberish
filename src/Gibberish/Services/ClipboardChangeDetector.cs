using System.Diagnostics;
using System.Threading;
using Gibberish.Native;
using Gibberish.Services.Abstractions;

namespace Gibberish.Services
{
    /// <summary>Uses the system clipboard sequence number, which changes on every clipboard write.</summary>
    internal sealed class ClipboardChangeDetector : IClipboardChangeDetector
    {
        public uint GetSequenceNumber()
        {
            return NativeMethods.GetClipboardSequenceNumber();
        }

        public bool WaitForChange(uint previousSequence, int timeoutMs)
        {
            var timer = Stopwatch.StartNew();
            while (timer.ElapsedMilliseconds < timeoutMs)
            {
                if (GetSequenceNumber() != previousSequence)
                {
                    Thread.Sleep(20);   // let the source program finish writing all formats
                    return true;
                }
                Thread.Sleep(10);
            }
            return false;
        }
    }
}
