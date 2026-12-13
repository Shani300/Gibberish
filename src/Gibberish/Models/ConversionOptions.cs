namespace Gibberish.Models
{
    /// <summary>Timing knobs for a conversion. The defaults suit most programs; slow ones may need larger values.</summary>
    internal sealed class ConversionOptions
    {
        /// <summary>How long to wait for the user to let go of Ctrl/Shift/Alt/Win before giving up.</summary>
        public int ModifierReleaseTimeoutMs { get; set; } = 2000;

        /// <summary>Pause after Ctrl+A so the target program can update its selection.</summary>
        public int SelectAllSettleMs { get; set; } = 60;

        /// <summary>
        /// How long to wait for Ctrl+C to put something on the clipboard. Programs that are busy
        /// (for example the Windows search box right after its text changed) can take a couple of
        /// seconds; the wait ends as soon as the copy arrives, so a generous value costs nothing.
        /// </summary>
        public int CopyTimeoutMs { get; set; } = 2500;

        /// <summary>Pause after Ctrl+V; the target reads the clipboard asynchronously.</summary>
        public int PasteSettleMs { get; set; } = 350;
    }
}
