namespace Gibberish.Models
{
    internal enum ClipboardSnapshotState
    {
        /// <summary>The clipboard could not be read; it must never be "restored" (that would wipe it).</summary>
        Unavailable,

        /// <summary>Nothing worth restoring was on the clipboard.</summary>
        Empty,

        /// <summary>The clipboard content was copied into <see cref="ClipboardSnapshot.Entries"/>.</summary>
        Captured
    }
}
