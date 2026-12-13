namespace Gibberish.Services.Abstractions
{
    /// <summary>Detects that some program has written to the clipboard.</summary>
    internal interface IClipboardChangeDetector
    {
        uint GetSequenceNumber();

        /// <summary>True if the clipboard changed (relative to <paramref name="previousSequence"/>) within the timeout.</summary>
        bool WaitForChange(uint previousSequence, int timeoutMs);
    }
}
