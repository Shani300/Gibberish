namespace Gibberish.Models
{
    /// <summary>How a conversion request ended.</summary>
    internal enum ConversionResult
    {
        /// <summary>The text was converted and pasted.</summary>
        Converted,

        /// <summary>Text was copied but there was nothing to change (no letters, or no text on the clipboard).</summary>
        NothingToConvert,

        /// <summary>Ctrl+C produced no clipboard change in time (nothing selected, or the program was too slow).</summary>
        NoTextCopied,

        /// <summary>The user kept Ctrl/Shift/Alt/Win pressed, so keystrokes could not be injected safely.</summary>
        ModifiersHeld,

        /// <summary>An unexpected error (for example the clipboard stayed locked by another program).</summary>
        Failed
    }
}
