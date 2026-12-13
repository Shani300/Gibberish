using Gibberish.Models;

namespace Gibberish.Services.Abstractions
{
    /// <summary>Clipboard access. Fast, bounded waits; safe to call from any thread.</summary>
    internal interface IClipboardService
    {
        /// <summary>Saves what is on the clipboard so it can be restored. Never blocks for long and never throws.</summary>
        ClipboardSnapshot Capture();

        /// <summary>Puts a snapshot back. Does nothing for an unavailable snapshot (that would wipe the clipboard).</summary>
        void Restore(ClipboardSnapshot snapshot);

        /// <summary>The clipboard text, or null when it holds no text. Throws <see cref="System.TimeoutException"/> if the clipboard stays locked.</summary>
        string ReadText();

        /// <summary>Puts text on the clipboard in a form that is kept out of clipboard history.</summary>
        void WriteTemporaryText(string text);
    }
}
